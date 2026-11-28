using System.Collections;
using UnityEngine;

public class AparicionBotones : MonoBehaviour
{
    public CanvasGroup grupoBotones;
    public float duracion = 2f;

    void Start()
    {
        grupoBotones.alpha = 0f;
        grupoBotones.interactable = false;
        grupoBotones.blocksRaycasts = false;
    }

    public void MostrarBotones()
    {
        StartCoroutine(Aparecer());
    }

    IEnumerator Aparecer()
    {
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;

            grupoBotones.alpha = tiempo / duracion;

            yield return null;
        }

        grupoBotones.alpha = 1f;
        grupoBotones.interactable = true;
        grupoBotones.blocksRaycasts = true;
    }
}
