using UnityEngine;
using UnityEngine.UI;

public class ControladorBrillo : MonoBehaviour
{
    [Header("Elementos")]
    public Slider sliderBrillo;
    public Image capaBrillo;

    [Header("Configuración")]
    [Range(0f, 1f)]
    public float oscuridadMaxima = 0.8f;

    void Start()
    {
        float brilloGuardado = PlayerPrefs.GetFloat("Brillo", 1f);

        sliderBrillo.value = brilloGuardado;
        CambiarBrillo(brilloGuardado);

        sliderBrillo.onValueChanged.AddListener(CambiarBrillo);
    }

    public void CambiarBrillo(float brillo)
    {
        Color color = Color.black;
        color.a = Mathf.Lerp(oscuridadMaxima, 0f, brillo);

        capaBrillo.color = color;

        PlayerPrefs.SetFloat("Brillo", brillo);
        PlayerPrefs.Save();
    }
}
