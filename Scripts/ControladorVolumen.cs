using UnityEngine;
using UnityEngine.UI;

public class ControladorVolumen : MonoBehaviour
{
    public Slider sliderVolumen;

    void Start()
    {
        float volumenGuardado = PlayerPrefs.GetFloat("Volumen", 1f);

        AudioListener.volume = volumenGuardado;

        sliderVolumen.value = volumenGuardado;

        sliderVolumen.onValueChanged.AddListener(CambiarVolumen);
    }

    public void CambiarVolumen(float volumen)
    {
        AudioListener.volume = volumen;

        PlayerPrefs.SetFloat("Volumen", volumen);
        PlayerPrefs.Save();
    }
}

