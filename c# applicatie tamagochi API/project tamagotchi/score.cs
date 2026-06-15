using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace project_tamagotchi
{
    public class ScoreApiService
    {
        public string id { get; set; }
        public string user_id { get; set; }
        public string value { get; set; }
        public string date { get; set; }
        public string username { get; set; }

        private readonly HttpClient client;

        public ScoreApiService()
        {
            client = new HttpClient();
        }

        // SCORE OPSLAAN
        public void SendScoreToApi(int score)
        {
            if (Sessie.current == null)
            {
                System.Windows.Forms.MessageBox.Show("Niet ingelogd!");
                return;
            }

            using (HttpClient client = new HttpClient())
            {
                // VOEG DE HEADER TOE (Cruciaal voor je PHP)
                client.DefaultRequestHeaders.Add("Session-Key", Sessie.current.sessionKey);

                var content = new FormUrlEncodedContent(new[] {
            new KeyValuePair<string, string>("score", score.ToString())
        });

                string url = "http://localhost/API/Eindproject%20API%20Gijs%20Timmer/Eindproject%20API/API/scoreOphalen.php";
                var response = client.PostAsync(url, content).Result;

            }
        }

        // TOP 10 OPHALEN
        public static List<ScoreApiService> GetTop10()
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("Session-Key", Sessie.current.sessionKey);
                var response = client.GetStringAsync(
                    "http://localhost/API/Eindproject%20API%20Gijs%20Timmer/Eindproject%20API/API/getTop10.php"
                ).Result;

                return JsonConvert.DeserializeObject<List<ScoreApiService>>(response);
            }
        }
    }
}