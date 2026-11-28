using UnityEngine;

public class DetectorFinalNivel1 : MonoBehaviour
{
    public FinalNivel1Controller controlador;
    public bool esPastillas;

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (!otro.CompareTag("Player"))
            return;

        if (controlador == null)
            return;

        if (esPastillas)
        {
            controlador.RecogerPastillas();
        }
        else
        {
            controlador.TocarCama();
        }
    }
}

