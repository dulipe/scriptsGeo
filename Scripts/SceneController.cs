using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{

    public GameObject canvas;
    public Slider progressSlider;

    public void LoadMapScene() 
    {
        StartCoroutine(LoadScene("MapScene"));
    }

    public void LoadQuizScene()
    {
        SceneManager.LoadSceneAsync("QuizScene");
    }

    public void BackToMenuScene()
    {
        SceneManager.LoadSceneAsync("MenuScene");
    }

    public IEnumerator LoadScene(string scene)
    {
        progressSlider.value = 0;
        canvas.SetActive(true);

        AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(scene);
        asyncOperation.allowSceneActivation = false;

        float progress = 0;

        while (!asyncOperation.isDone)
        {
            progress = Mathf.MoveTowards(progress, asyncOperation.progress, Time.deltaTime);
            progressSlider.value = progress;
            if(progress >= 0.9f)
            {
                progressSlider.value = 1;
                asyncOperation.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
