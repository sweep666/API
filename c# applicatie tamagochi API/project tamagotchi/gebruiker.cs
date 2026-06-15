using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Windows.Forms;
using Newtonsoft.Json;

public class User
{
    private string baseUrl = "http://localhost/API/Eindproject%20API%20Gijs%20Timmer/Eindproject%20API/API/";

    public string userFirstname { get; set; }
    public string userLastname { get; set; }
    public string userEmail { get; set; }
    public string userUsername { get; set; }
    public string userPassword { get; set; }
    public static User currentUser;

    public void register()
    {
        using (HttpClient client = new HttpClient())
        {
            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("user_firstname", userFirstname),
                new KeyValuePair<string, string>("user_lastname", userLastname),
                new KeyValuePair<string, string>("user_email", userEmail),
                new KeyValuePair<string, string>("user_username", userUsername),
                new KeyValuePair<string, string>("user_password", userPassword)
            });

            var response = client.PostAsync(baseUrl + "registreer.php", content).Result;

            response.EnsureSuccessStatusCode();

            string json = response.Content.ReadAsStringAsync().Result;

            dynamic result = JsonConvert.DeserializeObject(json);

            if (result != null && result.success == true)
            {
                // registratie gelukt
                MessageBox.Show("Login successful!");
                return;
            }
            else
            {
                throw new Exception("Registratie mislukt");
            }
        }
    }
}