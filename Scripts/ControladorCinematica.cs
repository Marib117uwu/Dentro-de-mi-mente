using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using System.Collections;

public class ControladorCinematica : MonoBehaviour
{
    [Header("Reproductor")]
    public VideoPlayer videoPlayer;

    [Header("Videos")]
    public VideoClip cinematicaInicial;
    public VideoClip cinematicaComplementaria;

    [Header("Panel de nivel")]
    public GameObject panelNivel1;

    [Header("Boton Omitir")]
    public GameObject btnOmitir;
    public CanvasGroup grupoBotonOmitir;
    public float tiempoParaMostrarOmitir = 10f;
    public float duracionAparicion = 1.5f;

    [Header("Configuracion")]
    public string nombreEscenaJuego = "Nivel1";
    public float duracionPanel = 3f;

    private int videoActual = 0;
    private bool transicionIniciada = false;

    void Start()
    {
        panelNivel1.SetActive(false);

        btnOmitir.SetActive(false);
        grupoBotonOmitir.alpha = 0f;
        grupoBotonOmitir.interactable = false;
        grupoBotonOmitir.blocksRaycasts = false;

        videoPlayer.loopPointReached += TerminoVideo;

        videoActual = 1;
        videoPlayer.clip = cinematicaInicial;
        videoPlayer.Play();

        StartCoroutine(MostrarBotonOmitir());
    }

    void TerminoVideo(VideoPlayer vp)
    {
        if (transicionIniciada)
            return;

        if (videoActual == 1)
        {
            videoActual = 2;
            videoPlayer.clip = cinematicaComplementaria;
            videoPlayer.Play();
        }
        else if (videoActual == 2)
        {
            MostrarPanelNivel1();
        }
    }

    IEnumerator MostrarBotonOmitir()
    {
        yield return new WaitForSecondsRealtime(tiempoParaMostrarOmitir);

        if (!transicionIniciada)
        {
            btnOmitir.SetActive(true);

            float tiempo = 0f;

            while (tiempo < duracionAparicion)
            {
                if (transicionIniciada)
                    yield break;

                tiempo += Time.unscaledDeltaTime;

                grupoBotonOmitir.alpha =
                    Mathf.Clamp01(tiempo / duracionAparicion);

                yield return null;
            }

            grupoBotonOmitir.alpha = 1f;
            grupoBotonOmitir.interactable = true;
            grupoBotonOmitir.blocksRaycasts = true;
        }
    }

    public void OmitirCinematica()
    {
        MostrarPanelNivel1();
    }

    public void ProbarBoton()
    {
        Debug.Log("El botón funciona correctamente");
    }

    void MostrarPanelNivel1()
    {
        if (transicionIniciada)
            return;

        transicionIniciada = true;

        videoPlayer.Stop();
        btnOmitir.SetActive(false);

        StartCoroutine(MostrarNivel());
    }

    IEnumerator MostrarNivel()
    {
        panelNivel1.SetActive(true);

        yield return new WaitForSecondsRealtime(duracionPanel);

        SceneManager.LoadScene(nombreEscenaJuego);
    }

    void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= TerminoVideo;
        }
    }
}


