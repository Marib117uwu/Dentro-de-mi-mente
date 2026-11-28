
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipalController : MonoBehaviour
{
    [Header("Paneles")]
    public GameObject mainPanel;
    public GameObject optionsPanel;
    public GameObject puntuacionesPanel;
    public GameObject creditsPanel;

    [Header("Escena del juego")]
    public string nombreEscenaJuego = "Juego";

    void Start()
    {
        MostrarMenuPrincipal();
    }

    public void MostrarMenuPrincipal()
    {
        mainPanel.SetActive(true);
        optionsPanel.SetActive(false);
        puntuacionesPanel.SetActive(false);
        creditsPanel.SetActive(false);
    }

    public void Jugar()
    {
        SceneManager.LoadScene("CinematicaInicial");
    }

    public void MostrarOpciones()
    {
        mainPanel.SetActive(false);
        optionsPanel.SetActive(true);
    }

    public void MostrarPuntuaciones()
    {
        mainPanel.SetActive(false);
        puntuacionesPanel.SetActive(true);
    }

    public void MostrarCreditos()
    {
        mainPanel.SetActive(false);
        creditsPanel.SetActive(true);
    }

    public void Salir()
    {
        Application.Quit();
    }
}

