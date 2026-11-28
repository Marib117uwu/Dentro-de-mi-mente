using UnityEngine;
using UnityEngine.UI;

public class ControladorMusica : MonoBehaviour
{
    public Toggle toggleMusica;
    public AudioSource reproductorMusica;

    void Start()
    {
        bool musicaActivada = PlayerPrefs.GetInt("Musica", 1) == 1;

        toggleMusica.isOn = musicaActivada;

        reproductorMusica.mute = !musicaActivada;

        toggleMusica.onValueChanged.AddListener(CambiarMusica);
    }

    public void CambiarMusica(bool activada)
    {
        reproductorMusica.mute = !activada;

        PlayerPrefs.SetInt("Musica", activada ? 1 : 0);
        PlayerPrefs.Save();
    }
}
