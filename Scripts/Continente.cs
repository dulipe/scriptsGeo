using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Continente : MonoBehaviour
{
    private Transform lastCountry;
    private Color originalColor;
    private GameObject panel;
    private GameObject textPanel;
    private TextMeshProUGUI text;
    private TextMeshProUGUI countText;
    private TextMeshProUGUI text1;
    private TextMeshProUGUI titleText;
    public static string continentName;
    private int countFlags;
    private int totalFlags;
    private int correctFlags;
    private int wrongFlags;
    private int countTips;
    private int score;
    private GameObject confirmButton;
    private GameObject tipButton;
    private GameObject topPanel;
    private GameObject tipCountry;
    private GameObject objectFlags;
    private GameObject container;
    private Scrollbar scrollbar;
    private GameObject panelFlag;
    private GameObject Message;
    private GameObject objectFlagsCount;
    private GameObject finalPanel;
    private MessageController messageController;
    public bool isPanelFlagActive = false;
    public string nameSelectedFlag;
    public List<Transform> rightCountries;
    public List<string> tips;
    private float deltaTime;
    private int timeInSeconds;
    public bool isCounting;
    private AudioSource correctAudio;
    private AudioSource wrongAudio;
    AudioSource[] audioSources;

    public GameObject prefabFlags;
    private GameObject prefabInstanciado;

    void Start()
    {
        originalColor = GetComponent<SpriteRenderer>().color;
        panel = GameObject.Find("Panel" + gameObject.name);
        textPanel = panel.transform.Find("TextPanel").gameObject;
        text = textPanel.GetComponent<TextMeshProUGUI>();
        confirmButton = panel.transform.Find("ConfirmButton").gameObject;
        tipButton = panel.transform.Find("TipButton").gameObject;
        objectFlags = panel.transform.Find("Flags").gameObject;
        container = objectFlags.transform.Find("Container").gameObject;
        scrollbar = container.GetComponentInChildren<Scrollbar>();
        panelFlag = objectFlags.transform.Find("PanelFlag").gameObject;
        Message = panel.transform.parent.gameObject.transform.Find("Message").gameObject;
        messageController = Message.GetComponent<MessageController>();
        Message.SetActive(false);
        topPanel = panel.transform.parent.gameObject.transform.Find("TopPanel").gameObject;
        objectFlagsCount = topPanel.transform.Find("FlagsCount").gameObject;
        finalPanel = panel.transform.parent.gameObject.transform.Find("FinalPanel").gameObject;
        text1 = finalPanel.transform.Find("Text1").GetComponent<TextMeshProUGUI>();
        titleText = finalPanel.transform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        countText = objectFlagsCount.GetComponent<TextMeshProUGUI>();

        audioSources = GameObject.Find("Canvas").GetComponentsInChildren<AudioSource>();
        correctAudio = audioSources[0];
        wrongAudio = audioSources[1];

        prefabInstanciado = Instantiate(prefabFlags, container.transform);
        prefabInstanciado.transform.position = container.transform.position;
        objectFlags.GetComponent<ScrollRect>().content = (RectTransform)prefabInstanciado.transform;

        correctFlags = 0;
        wrongFlags = 0;
        countTips = 0;
        score = 0;
        deltaTime = 0f;
        timeInSeconds = 0;
        countFlags = prefabInstanciado.transform.childCount;
        totalFlags = prefabInstanciado.transform.childCount;

        countText.text = "Territórios: " + correctFlags+"/"+ totalFlags;
        isCounting = true;
    }

    void Update()
    {
        if(countFlags == 4)
        {
            scrollbar.size = 1;
        }

        if (isCounting)
        {
            TimeCount();
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (isPanelFlagActive)
            {
                if (Input.touchCount > 0 && EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId))
                {
                    return; // Não executa o resto da função
                }

                if (EventSystem.current.IsPointerOverGameObject() || (Input.GetMouseButton(0) && EventSystem.current.IsPointerOverGameObject()))
                {
                    return;
                }

                Vector2 rayPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                RaycastHit2D hit = Physics2D.Raycast(rayPos, Vector2.zero);

                if (hit.collider != null && hit.collider.CompareTag("País"))
                {
                    Transform objTransform = hit.collider.transform;
                    if (objTransform != lastCountry)
                    {
                        if (lastCountry != null)
                        {
                            // Volta a cor do último país selecionado para a cor original
                            lastCountry.GetComponent<SpriteRenderer>().color = originalColor;
                        }
                        
                        // Altera a cor do país selecionado
                        objTransform.GetComponent<SpriteRenderer>().color = Color.cyan;

                        lastCountry = objTransform;

                        confirmButton.SetActive(true);
                    }
                }
            }
        }
    }

    void TimeCount()
    {
        deltaTime += Time.deltaTime * 60f;

        if((int)(deltaTime / 60f) >= 1){
            timeInSeconds += 1;
            deltaTime = 0f;
        }
    }

    public void CheckFlag()
    {
        GameObject imageFlag = GameObject.Find("ImageFlag");
        Image image = imageFlag.GetComponent<Image>();
        Sprite sprite = lastCountry.GetComponent<SpriteRenderer>().sprite;
        string nameFlag = image.sprite.name;
        string nameCountry = sprite.name;

        Message.SetActive(true);

        if (nameFlag.Equals(nameCountry))
        {
            correctAudio.Play();
            messageController.ShowMessage("Acertou! \n<color=#00ff00ff>+100</color>", Color.green);
            countFlags -= 1;
            correctFlags += 1;
            score += 100;
            countText.text = "Territórios: " + correctFlags + "/" + totalFlags;

            Color color = originalColor;
            color.a = 0.5f;
            lastCountry.GetComponent<Collider2D>().enabled = false;
            lastCountry.GetComponent<SpriteRenderer>().color = color;
            
            nameCountry = "Flag" + lastCountry.name;

            rightCountries.Add(lastCountry);
            lastCountry = null;
            BackToContainer();

            GameObject childObject = prefabInstanciado.transform.Find(nameCountry).gameObject;
            RectTransform contentRectTransform = prefabInstanciado.GetComponent<RectTransform>();
            float newWidth = contentRectTransform.rect.width - (childObject.GetComponent<RectTransform>().rect.width + 30f);
            Destroy(childObject);
            contentRectTransform.sizeDelta = new Vector2(newWidth, contentRectTransform.sizeDelta.y);

            if (countFlags <= 0)
            {
                finalPanel.SetActive(true);
                panel.SetActive(false);
                this.gameObject.SetActive(false);
                topPanel.SetActive(false);

                titleText.text = "Territorios\n" + continentName;

                if ((timeInSeconds/60) == 0)
                {
                    text1.text += "Você levou menos de 1 minuto";
                    
                }
                else if ((timeInSeconds/60) == 1)
                {
                    text1.text += "Você levou 1 minuto";
                }
                else
                {
                    text1.text += "Você levou " + (timeInSeconds/60) + " minutos";
                }
                
                text1.text += "\n\nBandeiras: " + correctFlags + " <color=#00ff00ff>+"+(correctFlags * 100)+"</color>";

                if(wrongFlags == 0)
                {
                    text1.text += "\nVocê não errou nenhuma" + " <color=#00ff00ff>+500</color>";
                    score += 500;
                } 
                else if(wrongFlags == 1)
                {
                    text1.text += "\nVocê errou 1 vez" + " <color=#ff0000ff>-10</color>";
                }
                else
                {
                    text1.text += "\nVocê errou " + wrongFlags+ " vezes" + " <color=#ff0000ff>-"+(wrongFlags * 10)+"</color>";
                }

                if (countTips == 0)
                {
                    text1.text += "\nVocê não usou nenhuma dica " + "<color=#00ff00ff>+500</color>";
                    score += 500;
                }
                else if (countTips == 1)
                {
                    text1.text += "\nVocê usou 1 dica" + " <color=#ff0000ff>-50</color>";
                }
                else
                {
                    text1.text += "\nVocê usou " + countTips + " dicas" + " <color=#ff0000ff>-" + (countTips * 50) + "</color>";
                }

                if(score > 0)
                {
                    text1.text += "\n\n\nPontuação: " + "<color=#00ff00ff>" + score + "</color>";
                }
                else
                {
                    text1.text += "\n\n\nPontuação: " + "<color=#ff0000ff>" + score + "</color>";
                }

                if (MenuController.userData.IsLoggedIn)
                {
                    string continentData = continentName.Replace(" ", "") + "Territory";

                    PropertyInfo continentProperty = MenuController.userData.GetType().GetProperty(continentData);
                    ContinentScore continentScore = (ContinentScore)continentProperty.GetValue(MenuController.userData);

                    if (score > continentScore.Points)
                    {
                        continentScore.Time = timeInSeconds; // Define o novo valor para a propriedade Time
                        continentScore.Points = score; // Define o novo valor para a propriedade Points
                        continentProperty.SetValue(MenuController.userData, continentScore); // Atualiza o valor da propriedade no objeto userData
                        MenuController.userData.SaveUserData();
                        SaveScore(continentData);
                    } 
                    else if(score == continentScore.Points && timeInSeconds < continentScore.Time)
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
            }
        }
        else
        {
            wrongAudio.Play();
            messageController.ShowMessage("Errou! \n <color=#ff0000ff>-10</color>", Color.red);
            wrongFlags += 1;
            score -= 10;
            BackToContainer();
        }
    }

    public void SaveScore(string continentData)
    {
        var continentScore = new
        {
            points = score,
            time = timeInSeconds,
        };

        var scoreData = new Dictionary<string, object>
        {
            { continentData, continentScore }
        };

        ServiceAPI.UpdateScore(scoreData);
    }

    public void BackToContainer()
    {
        panelFlag.SetActive(false);
        text.text = "Selecione uma bandeira !";
        tipButton.SetActive(false);
        isPanelFlagActive = false;
        confirmButton.SetActive(false);
        container.SetActive(true);

        if (lastCountry)
        {
            lastCountry.GetComponent<SpriteRenderer>().color = originalColor;
            lastCountry = null;
        }
    }

    public void CheckTip()
    {
        
        if (!tips.Contains(nameSelectedFlag))
        {
            countTips += 1;
            score -= 50; ;
            tips.Add(nameSelectedFlag);
        }

        tipCountry = gameObject.transform.Find(nameSelectedFlag).gameObject;
        Collider2D col = tipCountry.GetComponent<Collider2D>();
        Bounds bounds = col.bounds;

        // verifica se o país está na visão da câmera
        Camera cam = Camera.main;
        Plane[] planes = GeometryUtility.CalculateFrustumPlanes(cam);
        bool isVisible = GeometryUtility.TestPlanesAABB(planes, bounds);

        // alterna entre a cor original e a cor destacada
        StartCoroutine(HighlightTip(tipCountry, isVisible, bounds));
        
    }

    IEnumerator HighlightTip(GameObject country, bool isVisible, Bounds bounds)
    {
        Color currentColor = country.GetComponent<Renderer>().material.color;
        // se o país não estiver na visão da câmera, mova a câmera para ele
        if (!isVisible)
        {
            // salva a posição e o tamanho do retângulo que engloba o colisor
            Vector3 pos = bounds.center;

            // ajusta a posição da câmera
            Vector3 camPos = pos;
            camPos.z = Camera.main.transform.position.z;
            Camera.main.transform.position = camPos;
        }

        // alterna entre a cor original e a cor destacada
        for (int i = 0; i < 3; i++) // alterna 3 vezes
        {
            country.GetComponent<Renderer>().material.color = Color.blue;
            yield return new WaitForSeconds(0.2f);
            
            country.GetComponent<Renderer>().material.color = currentColor;
            yield return new WaitForSeconds(0.2f);
        }
    }

    public void ResetScene()
    {
        Destroy(prefabInstanciado);
        prefabInstanciado = Instantiate(prefabFlags, container.transform);
        prefabInstanciado.transform.position = container.transform.position;
        objectFlags.GetComponent<ScrollRect>().content = (RectTransform)prefabInstanciado.transform;

        correctFlags = 0;
        wrongFlags = 0;
        countTips = 0;
        score = 0;
        countFlags = prefabInstanciado.transform.childCount;
        totalFlags = prefabInstanciado.transform.childCount;
        tips.Clear();
        deltaTime = 0f;
        timeInSeconds = 0;
        isCounting = true;

        countText.text = "Territórios: " + correctFlags + "/" + totalFlags;
        text1.text = "";

        if (lastCountry)
        {
            lastCountry.GetComponent<SpriteRenderer>().color = originalColor;
            lastCountry = null;
        }
        
        BackToContainer();

        foreach (Transform obj in rightCountries)
        {
            obj.GetComponent<Collider2D>().enabled = true;
            obj.GetComponent<SpriteRenderer>().color = originalColor;
        }
    }
}