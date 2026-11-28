using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class FinalNivel1Controller : MonoBehaviour
{
    [Header("Pastillas")]
    public GameObject pastillas;
    public GameObject mensajePastillas;
    public GameObject flechaPastillas;
    public AudioClip sonidoPastillas;

    [Header("Cama")]
    public GameObject cama;

    [Header("Imagen Hamster Dormido")]
    public GameObject imagenHamsterDormido;
    public CanvasGroup grupoImagenDormido;
    public float duracionFadeImagen = 2f;
    public GameObject barraVida;
    public AudioSource soundtrackDormido;
    public float duracionImagenDormido = 10f;

    [Header("Panel Nivel 2")]
    public GameObject panelNivel2;
    public CanvasGroup grupoPanelNivel2;
    public float duracionPanelNivel2 = 3f;

    [Header("Transicion")]
    public CanvasGroup grupoPanelNegro;
    public float duracionFadeNegro = 1.5f;

    [Header("Escena")]
    public string nombreEscenaNivel2 = "Nivel2";

    private bool pastillasRecogidas = false;
    private bool secuenciaIniciada = false;

    void Start()
    {
        if (imagenHamsterDormido != null)
            imagenHamsterDormido.SetActive(false);

        if (panelNivel2 != null)
            panelNivel2.SetActive(false);

        if (mensajePastillas != null)
            mensajePastillas.SetActive(false);

        if (flechaPastillas != null)
            flechaPastillas.SetActive(true);

        if (grupoPanelNegro != null)
        {
            grupoPanelNegro.alpha = 0f;
            grupoPanelNegro.blocksRaycasts = false;
        }

        if (grupoImagenDormido != null)
            grupoImagenDormido.alpha = 0f;

        if (grupoPanelNivel2 != null)
            grupoPanelNivel2.alpha = 0f;
    }

    public void RecogerPastillas()
    {
        if (pastillasRecogidas)
            return;

        pastillasRecogidas = true;

        // Reproducir sonido al recoger las pastillas.
        if (sonidoPastillas != null)
        {
            AudioSource.PlayClipAtPoint(
                sonidoPastillas,
                transform.position
            );
        }

        if (pastillas != null)
            pastillas.SetActive(false);

        if (mensajePastillas != null)
            mensajePastillas.SetActive(false);

        if (flechaPastillas != null)
            flechaPastillas.SetActive(false);
    }

    public void TocarCama()
    {
        if (secuenciaIniciada)
            return;

        if (!pastillasRecogidas)
        {
            if (mensajePastillas != null)
                mensajePastillas.SetActive(true);

            return;
        }

        secuenciaIniciada = true;

        if (mensajePastillas != null)
            mensajePastillas.SetActive(false);

        StartCoroutine(SecuenciaFinalNivel1());
    }

    IEnumerator SecuenciaFinalNivel1()
    {
        Time.timeScale = 1f;

        // Detener el soundtrack del Nivel 1.
        MusicaPersistente musica = FindFirstObjectByType<MusicaPersistente>();

        if (musica != null)
        {
            musica.DetenerMusica();
        }

        // Reproducir el nuevo soundtrack.
        if (soundtrackDormido != null)
        {
            soundtrackDormido.Play();
        }

        if (barraVida != null)
            barraVida.SetActive(false);

        imagenHamsterDormido.SetActive(true);
        grupoImagenDormido.alpha = 0f;

        float tiempo = 0f;

        while (tiempo < duracionFadeImagen)
        {
            tiempo += Time.deltaTime;
            grupoImagenDormido.alpha =
                Mathf.Clamp01(tiempo / duracionFadeImagen);

            yield return null;
        }

        grupoImagenDormido.alpha = 1f;

        // Mantener la imagen durante al menos 10 segundos.
        yield return new WaitForSeconds(duracionImagenDormido);

        // Detener el nuevo soundtrack.
        if (soundtrackDormido != null)
        {
            soundtrackDormido.Stop();
        }

        imagenHamsterDormido.SetActive(false);

        panelNivel2.SetActive(true);
        grupoPanelNivel2.alpha = 1f;

        yield return new WaitForSeconds(duracionPanelNivel2);

        tiempo = 0f;

        while (tiempo < duracionFadeNegro)
        {
            tiempo += Time.deltaTime;
            grupoPanelNegro.alpha =
                Mathf.Clamp01(tiempo / duracionFadeNegro);

            yield return null;
        }

        grupoPanelNegro.alpha = 1f;

        SceneManager.LoadScene(nombreEscenaNivel2);
    }
}

