using UnityEngine;

public class ProyectilMonstruo : MonoBehaviour
{
    public float velocidad = 5f;

    private Vector2 direccion;

    public void ConfigurarDireccion(Vector2 nuevaDireccion)
    {
        direccion = nuevaDireccion.normalized;
    }

    private void Update()
    {
        transform.Translate(
            direccion * velocidad * Time.deltaTime
        );
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        JugadorDano jugador = otro.GetComponentInParent<JugadorDano>();

        if (jugador != null)
        {
            jugador.RecibirDanoMonstruo();
            Destroy(gameObject);
        }
    }

    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}


