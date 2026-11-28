using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicaPersistente : MonoBehaviour
{
    private static MusicaPersistente instancia;

    public AudioSource reproductorMusica;

    void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);

            SceneManager.sceneLoaded += AlCargarEscena;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        if (escena.name == "Nivel1" || escena.name == "Nivel1_2")
        {
            if (reproductorMusica != null &&
                !reproductorMusica.isPlaying)
            {
                reproductorMusica.Play();
            }
        }
    }

    public void DetenerMusica()
    {
        if (reproductorMusica != null)
        {
            reproductorMusica.Stop();
        }
    }

    void OnDestroy()
    {
        if (instancia == this)
        {
            SceneManager.sceneLoaded -= AlCargarEscena;
            instancia = null;
        }
    }
}




