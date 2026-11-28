using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SistemaScore : MonoBehaviour
{
    public static SistemaScore instancia;

    [Header("Interfaz")]
    public TextMeshProUGUI textoScore;

    [Header("Puntuacion")]
    public int score = 0;
    private int scoreAlEntrarEscena = 0;

    private void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= AlCargarEscena;
    }

    private void Start()
    {
        BuscarTexto();
        ActualizarTexto();
    }

    private void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        BuscarTexto();
        ActualizarTexto();
        scoreAlEntrarEscena = score;
    }

    private void BuscarTexto()
    {
        GameObject objetoTexto = GameObject.Find("TextoScore");

        if (objetoTexto != null)
        {
            textoScore = objetoTexto.GetComponent<TextMeshProUGUI>();
        }
    }

    public void SumarPuntos(int puntos)
    {
        score += puntos;
        ActualizarTexto();
    }

    private void ActualizarTexto()
    {
        if (textoScore != null)
        {
            textoScore.text = "Score: " + score;
        }
    }
    public void RestaurarScore()
    {
        score = scoreAlEntrarEscena;
        ActualizarTexto();
    }
}


