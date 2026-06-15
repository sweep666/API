using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http;

namespace project_tamagotchi
{
    public class Sessie
    {
        [JsonProperty("sessionKey")]
        public string sessionKey { get; set; }

        [JsonProperty("sessionUserId")]
        public int userId { get; set; }

        public static Sessie current { get; set; }

        private static string baseUrl = "http://localhost/API/Eindproject%20API%20Gijs%20Timmer/Eindproject%20API/API/";

        public bool Login(string username, string password)
        {
            using (HttpClient client = new HttpClient())
            {
                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("username", username),
                    new KeyValuePair<string, string>("password", password)
                });

                // Let op: spaties in de URL moeten %20 zijn of gebruik UriBuilder
                var response = client.PostAsync(baseUrl + "login.php", content).Result;

                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result;

                    // Zet de JSON om naar dit object
                    Sessie result = JsonConvert.DeserializeObject<Sessie>(json);

                    if (result != null && !string.IsNullOrEmpty(result.sessionKey))
                    {
                        // DIT IS DE BELANGRIJKSTE STAP:
                        current = result;
                        return true;
                    }
                }
                return false;
            }
        }
    }
}