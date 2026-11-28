using UnityEngine;

public class ControlMovimiento : MonoBehaviour
{
    public float velocidad = 3f;

    private Rigidbody2D rb;
    private Vector2 direccion;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        rb.velocity = direccion.normalized * velocidad;
    }

    public void Mover(Vector2 nuevaDireccion)
    {
        direccion = nuevaDireccion;
    }

    public void Detener()
    {
        direccion = Vector2.zero;
    }
}

