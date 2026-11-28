using UnityEngine;

public class RecolectarFrutilla : MonoBehaviour
{
    [Header("Sonido de recolección")]
    public AudioClip sonidoFrutilla;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            JugadorDano jugador =
                collision.GetComponentInParent<JugadorDano>();

            if (jugador != null)
            {
                // Reproducir el sonido una sola vez.
                if (sonidoFrutilla != null)
                {
                    AudioSource.PlayClipAtPoint(
                        sonidoFrutilla,
                        transform.position
                    );
                }

                // Recuperar una vida.
                jugador.RecuperarVida();

                // Destruir la frutilla.
                Destroy(gameObject);
            }
        }
    }
}


