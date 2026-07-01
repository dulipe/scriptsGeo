using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class ServiceAPI
{
    const string URL = "http://localhost:3001/";

    public static HttpClient GetClient()
    {
        HttpClient client = new();
        client.DefaultRequestHeaders.Add("accept", "aplication/json");
        client.DefaultRequestHeaders.Add("connection", "close");
        return client;
    }

    public async static Task<User> CreateUser(string nick, string email,string country, string password)
    {
        var parameters = new Dictionary<string, string>
        {
            { "nick", nick },
            { "email", email },
            { "country", country },
            { "password", password }
        };
       
        string json = JsonConvert.SerializeObject(parameters);
        HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");
        HttpClient client = GetClient();

        HttpResponseMessage response = await client.PostAsync(URL + "signup", content);
        string responseContent = await response.Content.ReadAsStringAsync();
        JObject jsonResponse = JObject.Parse(responseContent);

        string data = JsonConvert.SerializeObject(jsonResponse["data"]);

        if (response.IsSuccessStatusCode && !data.Equals("[]"))
        {
            var userData = jsonResponse["data"].ToObject<User>();
            userData.Error = "";
            userData.IsLoggedIn = true;

            return userData;
        }
        else
        {
            var userData = new User { Error = JsonConvert.SerializeObject(jsonResponse["error"]) };
            return userData;
        }
    }

    public async static Task<User> LoginAccount(string nick, string password)
    {
        var parameters = new Dictionary<string, string>
        {
            { "nick", nick },
            { "password", password }
        };

        string json = JsonConvert.SerializeObject(parameters);
        HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");
        HttpClient client = GetClient();

        HttpResponseMessage response = await client.PostAsync(URL + "signin", content);
        string responseContent = await response.Content.ReadAsStringAsync();
        JObject jsonResponse = JObject.Parse(responseContent);

        string data = JsonConvert.SerializeObject(jsonResponse["data"]);

        if (response.IsSuccessStatusCode && !data.Equals("[]"))
        {
            var userData = jsonResponse["data"].ToObject<User>();
            userData.Error = "";
            userData.IsLoggedIn = true;
            
            return userData;
        }
        else
        {
            var userData = new User{Error = JsonConvert.SerializeObject(jsonResponse["error"])};
            return userData;
        }
    }

    public async static void UpdateScore(object continentData)
    {
        string id = MenuController.userData._id;

        string json = JsonConvert.SerializeObject(continentData);
        HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");

        HttpClient client = GetClient();

        HttpResponseMessage response = await client.PutAsync(URL + "updateScore/" + id, content);
        string responseContent = await response.Content.ReadAsStringAsync();


        if (response.IsSuccessStatusCode)
        {
            Debug.Log(responseContent);
        }
        else
        {
            Debug.Log(responseContent);
        }
    }

    public async static Task<JArray> GetRankList(string rankType)
    {
        HttpClient client = GetClient();

        HttpResponseMessage response = await client.GetAsync(URL + "getRankList/" + rankType);
        string responseContent = await response.Content.ReadAsStringAsync();

        if (response.IsSuccessStatusCode)
        {
            JObject jsonObject = JObject.Parse(responseContent);
            JArray rankArray = (JArray)jsonObject["data"];
            return rankArray;
        }
        else
        {
            Debug.Log(responseContent);
            return null;
        }
    }

    public static List<string> GetCountries()
    {
        HttpClient client = GetClient();
        HttpResponseMessage response = client.GetAsync(URL + "countries").Result;
        string responseContent = response.Content.ReadAsStringAsync().Result;

        if (response.IsSuccessStatusCode)
        {
            JObject jsonResponse = JObject.Parse(responseContent);
            JArray dataArray = jsonResponse["data"] as JArray;

            List<string> countryNames = dataArray?.ToObject<List<string>>();

            return countryNames;
        }
        else
        {
            return null;
        }
    }

}
