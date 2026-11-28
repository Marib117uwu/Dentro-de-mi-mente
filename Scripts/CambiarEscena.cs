using UnityEngine;

public class CambiarEscena : MonoBehaviour
{
    public string nombreEscena;
    public TransicionEscena transicion;

    private bool cambiando = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !cambiando)
        {
            cambiando = true;

            transicion.CargarEscena(nombreEscena);
        }
    }
}

