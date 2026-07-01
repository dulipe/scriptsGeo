using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FlagTouch : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private bool isDragging = false;
    private Vector2 initialTouchPos;

    private GameObject objectFather;
    private GameObject panelFlag;
    private GameObject tipButton;
    private GameObject imageFlag;
    private Image imagemNova;
    private GameObject nameCountry;
    private TextMeshProUGUI nomePais;
    private GameObject textPanel;
    private TextMeshProUGUI text;
    private GameObject panel;
    private string panelName;
    private GameObject continenteActive;
    private Continente scriptContinente;
    private string nameSelectedFlag;

    public void Start()
    {
        objectFather = transform.parent.gameObject;
        panel = objectFather.transform.parent.gameObject;
        textPanel = panel.transform.Find("TextPanel").gameObject;
        text = textPanel.GetComponent<TextMeshProUGUI>();
        panelName = panel.name;
        continenteActive = GameObject.Find(panelName.Substring(5));
        scriptContinente = continenteActive.GetComponent<Continente>();
        panelFlag = objectFather.transform.Find("PanelFlag").gameObject;
        tipButton = panel.transform.Find("TipButton").gameObject;
        imageFlag = panelFlag.transform.Find("ImageFlag").gameObject;
        imagemNova = imageFlag.GetComponent<Image>();
        nameCountry = panelFlag.transform.Find("NameCountry").gameObject;
        nomePais = nameCountry.GetComponent<TextMeshProUGUI>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        initialTouchPos = eventData.position;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!isDragging && Vector2.Distance(initialTouchPos, eventData.position) < 10f)
        {
            Vector2 rayPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            // Executa a seleção da bandeira automaticamente
            RaycastHit2D flagHit = Physics2D.Raycast(rayPos, Vector2.zero, Mathf.Infinity, LayerMask.GetMask("UI"));
            if (flagHit.collider != null && flagHit.collider.CompareTag("Flag"))
            {
                nameSelectedFlag = flagHit.collider.gameObject.name.Substring(4);
                Image imagemAtual = flagHit.collider.gameObject.GetComponentInChildren<Image>();

                imagemNova.sprite = imagemAtual.sprite;

                nomePais.text = imagemAtual.sprite.name;
                text.text = "Selecione o território !";
                gameObject.SetActive(false);
                panelFlag.SetActive(true);
                tipButton.SetActive(true);
                scriptContinente.nameSelectedFlag = nameSelectedFlag;
                scriptContinente.isPanelFlagActive = true;
            }
        }
        isDragging = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        isDragging = true;
    }
}