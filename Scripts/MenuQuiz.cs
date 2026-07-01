using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuQuiz : MonoBehaviour
{
    private GameObject canvas;
    private GameObject panelMenuQuiz;
    private GameObject panelContinente;
    private GameObject confirmButton;
    private GameObject panelQuiz;
    private GameObject panelExit;
    private GameObject panelFinal;

    void Start()
    {
        canvas = GameObject.Find("Canvas");
        panelMenuQuiz = canvas.transform.Find("PanelMenuQuiz").gameObject;
        panelContinente = canvas.transform.Find("PanelContinente").gameObject;
        confirmButton = panelContinente.transform.Find("ConfirmButton").gameObject;
        panelQuiz = canvas.transform.Find("PanelQuiz").gameObject;
        panelExit = canvas.transform.Find("PanelExit").gameObject;
        panelFinal = canvas.transform.Find("PanelFinal").gameObject;
    }
    
    public void BackToMenuQuiz()
    {

        if (Quiz.prefabInstanciado)
            Destroy(Quiz.prefabInstanciado);

        if (Quiz.ultimoContinenteClicado)
        {
            Quiz.ultimoContinenteClicado.GetComponent<SpriteRenderer>().color = new Color(0.651f, 0.651f, 0.651f, 1.0f);
            Quiz.ultimoContinenteClicado = null;
        }

        Quiz.amountOfQuestions = 0;
        Quiz.rightCount = 0;
        Quiz.wrongCount = 0;
        Quiz.roundCount = 0;
        panelFinal.SetActive(false);
        panelContinente.SetActive(false);
        confirmButton.SetActive(false);
        panelQuiz.SetActive(false);
        panelExit.SetActive(false);
        panelMenuQuiz.SetActive(true);
    }

    public void OpenFlagsQuizPanel()
    {
        Quiz.quiz = "Bandeira";
        panelMenuQuiz.SetActive(false);
        panelContinente.SetActive(true);
    }

    public void OpenPanelExit()
    {
        panelQuiz.SetActive(false);
        panelExit.SetActive(true);
        Quiz.isCounting = false;
    }

    public void ClosePanelExit()
    {
        panelExit.SetActive(false);
        panelQuiz.SetActive(true);
        Quiz.isCounting = true;
    }

    public void OpenCapitalQuizPanel()
    {
        Quiz.quiz = "Capital";
        panelMenuQuiz.SetActive(false);
        panelContinente.SetActive(true);
    }
}
