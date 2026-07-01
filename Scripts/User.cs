using UnityEngine;
using Newtonsoft.Json;
public class User
{
    public bool IsLoggedIn { get; set; }
    public string _id { get; set; }
    public string Nick { get; set; }
    public string Email { get; set; }
    public string Country { get; set; }
    public int ScoreTotal { get; set; }
    public int RankingTotal { get; set; }
    public ContinentScore AfricaTerritory { get; set; }
    public ContinentScore AmericaDoNorteTerritory { get; set; }
    public ContinentScore AmericaDoSulTerritory { get; set; }
    public ContinentScore AsiaTerritory { get; set; }
    public ContinentScore EuropaTerritory { get; set; }
    public ContinentScore OceaniaTerritory { get; set; }
    public ContinentScore AfricaFlag { get; set; }
    public ContinentScore AmericaDoNorteFlag { get; set; }
    public ContinentScore AmericaDoSulFlag { get; set; }
    public ContinentScore AsiaFlag { get; set; }
    public ContinentScore EuropaFlag { get; set; }
    public ContinentScore OceaniaFlag { get; set; }
    public ContinentScore AfricaCapital { get; set; }
    public ContinentScore AmericaDoNorteCapital { get; set; }
    public ContinentScore AmericaDoSulCapital { get; set; }
    public ContinentScore AsiaCapital { get; set; }
    public ContinentScore EuropaCapital { get; set; }
    public ContinentScore OceaniaCapital { get; set; }
    public string Error { get; set; }

    private const string PlayerPrefKey = "UserData";

    public static User LoadUserData()
    {
        string json = PlayerPrefs.GetString(PlayerPrefKey);
        if (!string.IsNullOrEmpty(json))
        {
            return JsonConvert.DeserializeObject<User>(json);
        }
        else
        {
            return new User ();
        }
    }

    public void SaveUserData()
    {
        string json = JsonConvert.SerializeObject(this);
        PlayerPrefs.SetString(PlayerPrefKey, json);
        PlayerPrefs.Save();
    }

    public User()
    {
        IsLoggedIn = false;
        AfricaTerritory = new ContinentScore();
        AmericaDoNorteTerritory = new ContinentScore();
        AmericaDoSulTerritory = new ContinentScore();
        AsiaTerritory = new ContinentScore();
        EuropaTerritory = new ContinentScore();
        OceaniaTerritory = new ContinentScore();
        AfricaFlag = new ContinentScore();
        AmericaDoNorteFlag = new ContinentScore();
        AmericaDoSulFlag = new ContinentScore();
        AsiaFlag = new ContinentScore();
        EuropaFlag = new ContinentScore();
        OceaniaFlag = new ContinentScore();
        AfricaCapital = new ContinentScore();
        AmericaDoNorteCapital = new ContinentScore();
        AmericaDoSulCapital = new ContinentScore();
        AsiaCapital = new ContinentScore();
        EuropaCapital = new ContinentScore();
        OceaniaCapital = new ContinentScore();
    }
}

public class ContinentScore
{
    public int Points { get; set; }
    public string Corrects { get; set; }
    public int Time { get; set; }
    public int Ranking { get; set; }
}
