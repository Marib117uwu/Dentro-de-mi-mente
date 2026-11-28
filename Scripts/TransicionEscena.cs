using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TransicionEscena : MonoBehaviour
{
    public CanvasGroup panel;
    public float duracion = 1.5f;

    void Start()
    {
        panel.alpha = 1f;
        panel.blocksRaycasts = true;

        StartCoroutine(AparecerEscena());
    }

    IEnumerator AparecerEscena()
    {
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            panel.alpha = 1f - (tiempo / duracion);

            yield return null;
        }

        panel.alpha = 0f;
        panel.blocksRaycasts = false;
    }

    public void CargarEscena(string nombreEscena)
    {
        StopAllCoroutines();
        StartCoroutine(OcultarEscena(nombreEscena));
    }

    IEnumerator OcultarEscena(string nombreEscena)
    {
        panel.blocksRaycasts = true;

        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            panel.alpha = tiempo / duracion;

            yield return null;
        }

        panel.alpha = 1f;

        SceneManager.LoadScene(nombreEscena);
    }
}

