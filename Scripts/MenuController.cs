using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Text;
using System;

public class MenuController : MonoBehaviour
{
    private GameObject canvas;
    private GameObject panelExit;
    private GameObject panelMenu;
    private GameObject panelLogin;
    private GameObject panelConfig;
    private GameObject panelRegister;
    private GameObject panelUser;
    private GameObject panelRanking;
    private GameObject msgText;
    public static User userData;
    public Toggle soundToggle;
    private List<TMP_InputField> inputFields = new();

    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_InputField emailInput;
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private TMP_Dropdown countryDropdown;

    [SerializeField] private TMP_InputField usernameLogin;
    [SerializeField] private TMP_InputField passwordLogin;

    public TextMeshProUGUI rankingTotal;

    private const string SoundPrefsKey = "SoundEnabled";

    void Start()
    {
        canvas = GameObject.Find("Canvas");
        panelExit = canvas.transform.Find("PanelExit").gameObject;
        panelMenu = canvas.transform.Find("PanelMenu").gameObject;
        panelLogin = canvas.transform.Find("PanelLogin").gameObject;
        panelConfig = canvas.transform.Find("PanelConfig").gameObject;
        panelRegister = canvas.transform.Find("PanelRegister").gameObject;
        panelUser = canvas.transform.Find("PanelUser").gameObject;
        panelRanking = canvas.transform.Find("PanelRanking").gameObject;
        msgText = canvas.transform.Find("MsgText").gameObject;
        

        foreach (TMP_InputField inputField in panelUser.GetComponentsInChildren<TMP_InputField>())
        {
            inputFields.Add(inputField);
        }

        userData = User.LoadUserData();
        FillUserData();

        LoadSoundPreferences();
    }

    public void OpenPanelExit()
    {
        panelMenu.SetActive(false);
        panelExit.SetActive(true);
    }

    public void ClosePanelExit()
    {
        panelExit.SetActive(false);
        panelMenu.SetActive(true);
    }

    public void OpenPanelConfig()
    {
        panelMenu.SetActive(false);
        panelConfig.SetActive(true);
    }

    public void ClosePanelConfig()
    {
        panelConfig.SetActive(false);
        panelMenu.SetActive(true);
    }

    public void OpenPanelLogin()
    {
        panelMenu.SetActive(false);

        if (userData.IsLoggedIn)
        {
            panelUser.SetActive(true);
        }
        else
        {
            panelLogin.SetActive(true);
        }
    }

    public void ClosePanelLogin()
    {

        if (userData.IsLoggedIn)
        {
            panelUser.SetActive(false);
        }
        else
        {
            panelLogin.SetActive(false);
        }

        msgText.SetActive(false);
        panelMenu.SetActive(true);
    }

    public void OpenPanelRegister()
    {
        panelLogin.SetActive(false);
        panelRegister.SetActive(true);
        msgText.SetActive(false);
    }

    public void ClosePanelRegister()
    {
        panelRegister.SetActive(false);
        msgText.SetActive(false);
        panelMenu.SetActive(true);
    }

    public void OpenPanelRanking()
    {
        FillRankData();
        panelMenu.SetActive(false);
        panelRanking.SetActive(true);
    }

    public void ClosePanelRanking()
    {
        panelRanking.SetActive(false);
        panelMenu.SetActive(true);
    }

    public async void Logar()
    {
        string username = usernameLogin.text;
        if (username.Equals(""))
        {
            msgText.SetActive(true);
            msgText.GetComponent<TextMeshProUGUI>().text = "Digite o nome de usuário!";
            return;
        }
        string password = passwordLogin.text;
        if (password.Equals(""))
        {
            msgText.SetActive(true);
            msgText.GetComponent<TextMeshProUGUI>().text = "Digite a senha!";
            return;
        }

        userData = await ServiceAPI.LoginAccount(username, password);
        if (userData.IsLoggedIn)
        {
            userData.SaveUserData();
            msgText.SetActive(false);
            panelLogin.SetActive(false);
            panelUser.SetActive(true);
            FillUserData();
        }
        else
        {
            msgText.SetActive(true);
            msgText.GetComponent<TextMeshProUGUI>().text = userData.Error;
        }
    }

    public void Deslogar()
    {
        userData = new User();
        userData.SaveUserData();
        panelUser.SetActive(false);
        ClosePanelLogin();
    }

    public async void Registrar()
    {
        string username = usernameInput.text;
        if (username.Equals(""))
        {
            msgText.SetActive(true);
            msgText.GetComponent<TextMeshProUGUI>().text = "Digite o nome de usuário!";
            return;
        }
        string password = passwordInput.text;
        if (password.Equals(""))
        {
            msgText.SetActive(true);
            msgText.GetComponent<TextMeshProUGUI>().text = "Digite a senha!";
            return;
        }
        string email = emailInput.text;
        if (email.Equals(""))
        {
            msgText.SetActive(true);
            msgText.GetComponent<TextMeshProUGUI>().text = "Digite o E-mail!";
            return;
        }
        
        string country = countryDropdown.options[countryDropdown.value].text;

        userData = await ServiceAPI.CreateUser(username, email, country, password);
        if (userData.IsLoggedIn)
        {
            userData.SaveUserData();
            msgText.SetActive(false);
            panelRegister.SetActive(false);
            panelUser.SetActive(true);
            FillUserData();
        }
        else
        {
            msgText.SetActive(true);
            msgText.GetComponent<TextMeshProUGUI>().text = userData.Error;
        }

    }

    private void FillUserData()
    {
        TextMeshProUGUI Nick = panelUser.transform.Find("Nick").GetComponent<TextMeshProUGUI>();
        Nick.text = userData.Nick;
        inputFields[0].text = userData.Nick;
        inputFields[1].text = userData.Email;
        inputFields[2].text = userData.Country;
    }

    private async void FillRankData()
    {
        try
        {
            JArray rankArray = await ServiceAPI.GetRankList("total");

            string rankTable = CreateRankTable(rankArray); // Cria a tabela com base no rankArray

            // Exibe a tabela
            Debug.Log(rankTable);
            rankingTotal.text = rankTable;
        }
        catch (Exception ex)
        {
            Debug.Log("Erro ao obter a lista de classificação: " + ex.Message);
        }
    }

    private string CreateRankTable(JArray rankArray)
    {
        StringBuilder sb = new StringBuilder();

        sb.AppendLine("User           | Country       | Points");
        sb.AppendLine("--------------------------------------");

        int columnSize = 14; // Tamanho fixo da coluna

        for (int i = 0; i < rankArray.Count; i++)
        {
            JObject rankItem = (JObject)rankArray[i];

            string rank = (i + 1).ToString().PadRight(2);
            string user = TruncateText(rankItem["nick"].ToString(), columnSize).PadRight(columnSize);
            string country = TruncateText(rankItem["country"].ToString(), columnSize).PadRight(columnSize);
            string points = rankItem["points"].ToString().PadRight(6);

            sb.AppendLine($"{rank} - {user} | {country} | {points}");
        }

        return sb.ToString();
    }

    private string TruncateText(string text, int maxLength)
    {
        if (text.Length > maxLength)
        {
            return text.Substring(0, maxLength - 3) + "...";
        }
        else
        {
            return text.PadRight(maxLength);
        }
    }

    public void ToggleSound()
    {
        bool isSoundEnabled = soundToggle.isOn;
        AudioListener.volume = isSoundEnabled ? 1f : 0f;

        SaveSoundPreferences(isSoundEnabled);
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    private void LoadSoundPreferences()
    {
        bool isSoundEnabled = PlayerPrefs.GetInt(SoundPrefsKey, 1) == 1;
        soundToggle.isOn = isSoundEnabled;
        AudioListener.volume = isSoundEnabled ? 1f : 0f;
    }

    private void SaveSoundPreferences(bool isSoundEnabled)
    {
        int soundValue = isSoundEnabled ? 1 : 0;
        PlayerPrefs.SetInt(SoundPrefsKey, soundValue);
        PlayerPrefs.Save();
    }
}
