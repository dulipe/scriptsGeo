using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MessageController : MonoBehaviour
{
    private TextMeshProUGUI textMesh;
    public float time = 1f;


    public void Start()
    {
        textMesh = gameObject.GetComponent<TextMeshProUGUI>();
    }

    public void ShowMessage(string message, Color color)
    {
        textMesh.text = message;
        textMesh.color = color;
        StartCoroutine(BlinkMessage());
        StartCoroutine(HideMessage());
    }

    private IEnumerator HideMessage()
    {
        yield return new WaitForSeconds(time);
        this.gameObject.SetActive(false);
        textMesh.text = "";
    }

    private IEnumerator BlinkMessage()
    {
        while (true)
        {
            textMesh.color = new Color(textMesh.color.r, textMesh.color.g, textMesh.color.b, 0f);
            yield return new WaitForSeconds(0.1f);
            textMesh.color = new Color(textMesh.color.r, textMesh.color.g, textMesh.color.b, 1f);
            yield return new WaitForSeconds(0.1f);
        }
    }
}
