using UnityEngine;

public class MapaMundial : MonoBehaviour
{
    private Camera mainCamera;
    public static Transform ultimoContinenteClicado;
    private GameObject canvas;
    private GameObject panelMapaMundial;
    private GameObject continenteAtivo;
    private GameObject panelAtivo;
    private GameObject confirmButton;
    private GameObject topPanel;
    private GameObject panelExit;
    private GameObject finalPanel;

    void Start()
    {
        mainCamera = Camera.main;
        canvas = GameObject.Find("Canvas");
        panelMapaMundial = canvas.transform.Find("PanelMapaMundial").gameObject;
        finalPanel = canvas.transform.Find("FinalPanel").gameObject;
        topPanel = canvas.transform.Find("TopPanel").gameObject;
        panelExit = canvas.transform.Find("PanelExit").gameObject;
        confirmButton = panelMapaMundial.transform.Find("ConfirmButton").gameObject;
    }

    void Update()
    {
        ChoseContinete();
    }

    private void ChoseContinete()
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
                        // Volta a cor do último país selecionado para a cor original
                        
                        ultimoContinenteClicado.GetComponent<SpriteRenderer>().color = new Color(0.651f, 0.651f, 0.651f, 1.0f);
                    }

                    // Altera a cor do país selecionado
                    objTransform.GetComponent<SpriteRenderer>().color = Color.cyan;

                    ultimoContinenteClicado = objTransform;

                    confirmButton.SetActive(true);
                }
            }
        }
    }

    public void ChangeContinente()
    {
        if (ultimoContinenteClicado != null)
        {

            GameObject panel = canvas.transform.Find("Panel" + ultimoContinenteClicado.name[10..]).gameObject;
            panelAtivo = panel;
            panel.SetActive(true);

            GameObject[] objetosNaCena = Resources.FindObjectsOfTypeAll<GameObject>();

            foreach (GameObject objeto in objetosNaCena)
            {
                if (objeto.name == ultimoContinenteClicado.name[10..])
                {
                    panelMapaMundial.SetActive(false);
                    confirmButton.SetActive(false);
                    continenteAtivo = objeto;
                    SetCameraConfigs(objeto.name);
                    topPanel.SetActive(true);
                    objeto.SetActive(true);
                    break;
                }
            }

            if (ultimoContinenteClicado.name[10..] == "AmericaDoNorte")
            {
                Continente.continentName = "America Do Norte";
            }
            else if (ultimoContinenteClicado.name[10..] == "AmericaDoSul")
            {
                Continente.continentName = "America Do Sul";
            }
            else
            {
                Continente.continentName = ultimoContinenteClicado.name[10..];
            }

            ultimoContinenteClicado.GetComponent<SpriteRenderer>().color = new Color(0.651f, 0.651f, 0.651f, 1.0f);
            ultimoContinenteClicado = null;
        }
    }

    private void SetCameraConfigs(string continente)
    {
        mainCamera.transform.position = new Vector3(0f, 0f, -10f);
        
        if (continente.Equals("AmericaDoSul"))
            mainCamera.orthographicSize = 8.531075f;

        if (continente.Equals("Asia") || continente.Equals("Oceania") || continente.Equals("AmericaDoNorte"))
            mainCamera.orthographicSize = 13f;

        if (continente.Equals("Africa") || continente.Equals("Europa"))
            mainCamera.orthographicSize = 10f;
    }

    public void OpenPanelExit()
    {
        continenteAtivo.GetComponent<Continente>().isCounting = false;
        continenteAtivo.SetActive(false);
        panelAtivo.SetActive(false);
        topPanel.SetActive(false);
        panelExit.SetActive(true);
    }

    public void ClosePanelExit()
    {
        continenteAtivo.SetActive(true);
        panelAtivo.SetActive(true);
        topPanel.SetActive(true);
        panelExit.SetActive(false);
        continenteAtivo.GetComponent<Continente>().isCounting = true;
    }

    public void Exit()
    {
        continenteAtivo.SetActive(false);
        continenteAtivo.GetComponent<Continente>().ResetScene();
        continenteAtivo = null;
        panelAtivo.SetActive(false);
        panelAtivo = null;
        mainCamera.transform.position = new Vector3(0f, 0f, -10f);
        mainCamera.orthographicSize = 5f;
        panelExit.SetActive(false);
        panelMapaMundial.SetActive(true);

        if (finalPanel.activeSelf)
        {
            finalPanel.SetActive(false);
        }
    }

}
