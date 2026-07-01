using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Quiz : MonoBehaviour
{
    public static string quiz;
    public GameObject africa;
    public GameObject americaDoNorte;
    public GameObject americaDoSul;
    public GameObject asia;
    public GameObject europa;
    public GameObject oceania;
    public static GameObject prefabInstanciado;

    private GameObject canvas;
    public static Transform ultimoContinenteClicado;
    private string continentName;
    private GameObject confirmButton;
    private GameObject panelQuiz;
    private GameObject panelQuestion;
    private GameObject buttonBackToMenuQuiz;
    private GameObject panelAnswers;
    private GameObject panelContinente;
    private GameObject panelFinal;
    private TextMeshProUGUI title; 
    private TextMeshProUGUI roundCountText;
    private TextMeshProUGUI finalText;
    private TextMeshProUGUI titleText;
    private SpriteRenderer SpriteFlag;
    private List<SpriteRenderer> childRenderers;
    private List<string> childNames;
    private Dictionary<string, string> capitalsDictionary;
    private int correctIndex;
    private Color originalColor;
    private TextMeshProUGUI alternativeA;
    private TextMeshProUGUI alternativeB;
    private TextMeshProUGUI alternativeC;
    private TextMeshProUGUI alternativeD;
    private string rightAnswer;
    private BoxCollider2D[] alternativeColliders;
    public static int amountOfQuestions;
    public static int roundCount;
    public static int rightCount;
    public static int wrongCount;
    private int points;
    private string corrects;
    private float deltaTime;
    private int timeInSeconds;
    public static bool isCounting;
    private AudioSource correctAudio;
    private AudioSource wrongAudio;
    AudioSource[] audioSources;
    private string type;

    // Start is called before the first frame update
    void Start()
    {
        canvas = GameObject.Find("Canvas");
        panelContinente = canvas.transform.Find("PanelContinente").gameObject;
        confirmButton = panelContinente.transform.Find("ConfirmButton").gameObject;
        panelFinal = canvas.transform.Find("PanelFinal").gameObject;
        panelQuiz = canvas.transform.Find("PanelQuiz").gameObject;
        panelQuestion = panelQuiz.transform.Find("PanelQuestion").gameObject; 
        buttonBackToMenuQuiz = panelQuestion.transform.Find("ButtonBackToMenuQuiz").gameObject;
        panelAnswers = panelQuiz.transform.Find("PanelAnswers").gameObject;
        alternativeColliders = panelAnswers.transform.GetComponentsInChildren<BoxCollider2D>();
        title = panelQuestion.transform.Find("Title").GetComponent<TextMeshProUGUI>();
        roundCountText = panelQuestion.transform.Find("RoundCount").GetComponent<TextMeshProUGUI>();
        finalText = panelFinal.transform.Find("FinalText").GetComponent<TextMeshProUGUI>();
        titleText = panelFinal.transform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        SpriteFlag = panelQuestion.GetComponentInChildren<SpriteRenderer>();
        originalColor = panelAnswers.transform.Find("AlternativeA").GetComponentInChildren<Image>().color;
        alternativeA = panelAnswers.transform.Find("AlternativeA").GetComponentInChildren<TextMeshProUGUI>();
        alternativeB = panelAnswers.transform.Find("AlternativeB").GetComponentInChildren<TextMeshProUGUI>();
        alternativeC = panelAnswers.transform.Find("AlternativeC").GetComponentInChildren<TextMeshProUGUI>();
        alternativeD = panelAnswers.transform.Find("AlternativeD").GetComponentInChildren<TextMeshProUGUI>();
        audioSources = GameObject.Find("Canvas").GetComponentsInChildren<AudioSource>();
        correctAudio = audioSources[0];
        wrongAudio = audioSources[1];
    }

    void Update()
    {
        CheckClick();
        if (isCounting)
        {
            TimeCount();
        }
    }

    void TimeCount()
    {
        deltaTime += Time.deltaTime * 60f;

        if ((int)(deltaTime / 60f) >= 1)
        {
            timeInSeconds += 1;
            deltaTime = 0f;
        }
    }

    private void CheckClick()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 rayPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(rayPos, Vector2.zero);

            if (hit.collider != null && hit.collider.CompareTag("Continente"))
            {
                Transform objTransform = hit.collider.transform;
                if (objTransform != ultimoContinenteClicado)
                {
                    if (ultimoContinenteClicado != null)
                    {
                        ultimoContinenteClicado.GetComponent<SpriteRenderer>().color = new Color(0.651f, 0.651f, 0.651f, 1.0f);
                    }
                    
                    objTransform.GetComponent<SpriteRenderer>().color = Color.cyan;
                    ultimoContinenteClicado = objTransform;
                    confirmButton.SetActive(true);
                }              
            }

            if (hit.collider != null && hit.collider.CompareTag("Alternative"))
            {
                if (hit.collider.name[11..] == rightAnswer)
                {
                    correctAudio.Play();
                    rightCount++;
                    StartCoroutine(HighLightAnswer(hit.collider.gameObject, new Color(0f, 1f, 0f)));
                } else
                {
                    wrongAudio.Play();
                    wrongCount++;
                    StartCoroutine(HighLightAnswer(hit.collider.gameObject, new Color(1f, 0f, 0f)));
                }
            }
        }
    }

    public void FormQuiz()
    {
        string continent = ultimoContinenteClicado.name;

        if (continent == "Africa") 
            prefabInstanciado = Instantiate(africa);
        if (continent == "AmericaDoNorte")
            prefabInstanciado = Instantiate(americaDoNorte);
        if (continent == "AmericaDoSul")
            prefabInstanciado = Instantiate(americaDoSul);
        if (continent == "Asia")
            prefabInstanciado = Instantiate(asia);
        if (continent == "Europa")
            prefabInstanciado = Instantiate(europa);
        if (continent == "Oceania")
            prefabInstanciado = Instantiate(oceania);

        childRenderers = new List<SpriteRenderer>(prefabInstanciado.GetComponentsInChildren<SpriteRenderer>());
        childNames = new List<string>();

        if (quiz.Equals("Bandeira"))
        {
            foreach (SpriteRenderer sprite in childRenderers)
            {
                childNames.Add(sprite.name);
            }

            type = "Flag";
            title.text = "Esta bandeira pertence a qual país ?";
        }

        if (quiz.Equals("Capital"))
        {
            capitalsDictionary = new Dictionary<string, string>();

            foreach (SpriteRenderer renderer in childRenderers)
            {
                Text text = renderer.GetComponentInChildren<Text>();
                capitalsDictionary.Add(renderer.sprite.name, text.text);
                childNames.Add(text.text);
            }
            type = "Capital";
        }

        amountOfQuestions = childNames.Count;

        FormQuestions();
        deltaTime = 0f;
        timeInSeconds = 0;
        isCounting = true;

        panelQuiz.SetActive(true);
        panelContinente.SetActive(false);
    }

    void FormQuestions()
    {
        roundCount++;
        if (roundCount > amountOfQuestions)
        {
            isCounting = false;
            Destroy(prefabInstanciado);

            if(ultimoContinenteClicado.name == "AmericaDoNorte")
            {
                continentName = "America Do Norte";
            } 
            else if(ultimoContinenteClicado.name == "AmericaDoSul")
            {
                continentName = "America Do Sul";
            }
            else
            {
                continentName = ultimoContinenteClicado.name;
            }

            titleText.text = "Quiz - "+ quiz + "\n"+ continentName;

            if ((timeInSeconds / 60) == 0)
            {
                finalText.text = "Tempo: " + timeInSeconds + " segundos\n\n";

            }
            else
            {
                finalText.text = "Tempo: " + (timeInSeconds / 60) + " minutos e " + (timeInSeconds - (timeInSeconds / 60 * 60)) + " segundos\n\n";
            }
            
            finalText.text += "\nTotal: " + amountOfQuestions;
            finalText.text += "\nAcertos: <color=#00ff00ff>" + rightCount+"</color>";
            finalText.text += "\nErros: <color=#ff0000ff>" + wrongCount + "</color>";

            panelQuiz.SetActive(false);
            panelFinal.SetActive(true);

            if (MenuController.userData.IsLoggedIn)
            {

                string continentData = continentName.Replace(" ", "") + type;

                PropertyInfo continentProperty = MenuController.userData.GetType().GetProperty(continentData);
                ContinentScore continentScore = (ContinentScore)continentProperty.GetValue(MenuController.userData);

                points = rightCount * 100;
                corrects = rightCount + "/" + amountOfQuestions;

                if (points > continentScore.Points)
                {
                    continentScore.Time = timeInSeconds; 
                    continentScore.Points = points;
                    continentScore.Corrects = corrects;
                    continentProperty.SetValue(MenuController.userData, continentScore); 
                    MenuController.userData.SaveUserData();
                    SaveScore(continentData);
                }
                else if (points == continentScore.Points && timeInSeconds < continentScore.Time)
                {
                    continentScore.Time = timeInSeconds;
                    continentProperty.SetValue(MenuController.userData, continentScore);
                    MenuController.userData.SaveUserData();
                    SaveScore(continentData);
                }
                else
                {
                    // exibe o record do usuario
                    Debug.Log("nao passou seu record!");
                }
            }

            return;
        }

        int randomFlagIndex = Random.Range(0, childRenderers.Count - 1);
        string nameCountry = childRenderers[randomFlagIndex].sprite.name;
        SpriteFlag.sprite = childRenderers[randomFlagIndex].sprite;
        
        if (quiz.Equals("Bandeira"))
        {
            correctIndex = childNames.IndexOf(nameCountry);
        }

        if (quiz.Equals("Capital"))
        {
            title.text = "Qual é a Capital de " + childRenderers[randomFlagIndex].sprite.name + " ?";
            correctIndex = childNames.IndexOf(capitalsDictionary[nameCountry]);
        }

        childRenderers.RemoveAt(randomFlagIndex);

        string[] letters = { "A", "B", "C", "D" };
        int[] numbers = new int[4];
        numbers[0] = correctIndex;

        var i = 1;
        while (i < 4)
        {
            int newNumber = Random.Range(0, childNames.Count - 1);

            if (!numbers.Contains(newNumber))
            {
                numbers[i] = newNumber;
                i++;
            }
        }

        numbers = numbers.OrderBy(x => Random.Range(0, 1000)).ToArray();

        foreach (int number in numbers)
        {
            if (number == correctIndex)
            {
                int index = System.Array.IndexOf(numbers, number);
                rightAnswer = letters[index];
            }
        }

        alternativeA.text = childNames[numbers[0]];
        alternativeB.text = childNames[numbers[1]];
        alternativeC.text = childNames[numbers[2]];
        alternativeD.text = childNames[numbers[3]];

        roundCountText.text = "Rodada: "+ roundCount+ "/" + amountOfQuestions;
    }

    public void SaveScore(string continentData)
    {
        var continentScore = new
        {
            points,
            corrects,
            time = timeInSeconds,
        };

        var scoreData = new Dictionary<string, object>
        {
            { continentData, continentScore }
        };

        ServiceAPI.UpdateScore(scoreData);
    }

    void DisableAlternatives()
    {
        buttonBackToMenuQuiz.SetActive(false);
        foreach (BoxCollider2D collider in alternativeColliders)
        {
            collider.enabled = false;
        }
    }

    void EnableAlternatives()
    {
        buttonBackToMenuQuiz.SetActive(true);
        foreach (BoxCollider2D collider in alternativeColliders)
        {
            collider.enabled = true;
        }
    }

    IEnumerator HighLightAnswer(GameObject answer, Color color)
    {
        DisableAlternatives();

        for (int i = 0; i < 4; i++)
        {
            answer.GetComponent<Image>().color = color;
            yield return new WaitForSeconds(0.1f);

            answer.GetComponent<Image>().color = originalColor;
            yield return new WaitForSeconds(0.1f);
        }

        answer.GetComponent<Image>().color = color;
        yield return new WaitForSeconds(0.5f);

        EnableAlternatives();
        FormQuestions();
        answer.GetComponent<Image>().color = originalColor;
    }
}