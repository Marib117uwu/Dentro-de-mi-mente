using UnityEngine;

public class VidaMonstruo : MonoBehaviour
{
    [Header("Vida del monstruo")]
    public int vidaMaxima = 10;

    private int vidaActual;

    private void Start()
    {
        vidaActual = vidaMaxima;

        Debug.Log("Vida del monstruo: " + vidaActual);
    }

    public void RecibirImpacto()
    {
        if (vidaActual <= 0)
            return;

        vidaActual--;

        Debug.Log("¡El monstruo recibió un impacto! Vida restante: " + vidaActual);

        if (vidaActual <= 0)
        {
            DerrotarMonstruo();
        }
    }

    private void DerrotarMonstruo()
    {
        Debug.Log("¡MONSTRUO DERROTADO!");

        gameObject.SetActive(false);
    }
}

