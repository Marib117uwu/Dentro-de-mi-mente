using UnityEngine;
using System.Collections;

public class AtaqueMonstruo : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject prefabPoder;
    public Transform puntoLanzamiento;
    public Transform jugador;

    [Header("Ataque")]
    public float tiempoEntreAtaques = 5f;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private bool atacando = false;

    private void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        StartCoroutine(CicloAtaque());
    }

    private void Update()
    {
        if (jugador == null || spriteRenderer == null)
            return;

        // Voltear al monstruo según la posición del hámster.
        spriteRenderer.flipX = false;
    }

    private IEnumerator CicloAtaque()
    {
        while (true)
        {
            yield return new WaitForSeconds(tiempoEntreAtaques);

            if (jugador != null && !atacando)
                Atacar();
        }
    }

    private void Atacar()
    {
        atacando = true;

        bool jugadorALaIzquierda =
            jugador.position.x < transform.position.x;

        if (animator != null)
        {
            if (jugadorALaIzquierda)
                animator.SetTrigger("LanzarIzquierda");
            else
                animator.SetTrigger("LanzarDerecha");
        }

        GameObject poder = Instantiate(
            prefabPoder,
            puntoLanzamiento.position,
            Quaternion.identity
        );

        ProyectilMonstruo proyectil =
            poder.GetComponent<ProyectilMonstruo>();

        Vector2 direccion =
            jugador.position - puntoLanzamiento.position;

        if (proyectil != null)
            proyectil.ConfigurarDireccion(direccion);

        atacando = false;
    }
}

