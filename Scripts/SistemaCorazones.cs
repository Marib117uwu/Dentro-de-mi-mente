using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SistemaCorazones : MonoBehaviour
{
    public static SistemaCorazones instancia;

    [Header("Interfaz")]
    public TextMeshProUGUI textoCorazones;

    [Header("Cantidad de corazones")]
    public int cantidadCorazones = 0;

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
    }

    private void BuscarTexto()
    {
        GameObject objetoTexto = GameObject.Find("TextoCorazones");

        if (objetoTexto != null)
        {
            textoCorazones = objetoTexto.GetComponent<TextMeshProUGUI>();
        }
    }

    public void AgregarCorazon()
    {
        cantidadCorazones++;
        ActualizarTexto();
    }

    public bool UsarCorazon()
    {
        if (cantidadCorazones <= 0)
            return false;

        cantidadCorazones--;
        ActualizarTexto();
        return true;
    }

    public void ReiniciarCorazones()
    {
        cantidadCorazones = 0;
        ActualizarTexto();
    }

    private void ActualizarTexto()
    {
        if (textoCorazones != null)
        {
            textoCorazones.text = "Corazones: " + cantidadCorazones;
        }
    }
}


