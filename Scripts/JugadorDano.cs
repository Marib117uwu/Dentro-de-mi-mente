using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class JugadorDano : MonoBehaviour
{
    public int vidas = 3;
    public float tiempoRojo = 0.5f;
    public float tiempoProteccion = 1.5f;
    public AparicionBotones aparicionBotones;

    // Variables compartidas entre escenas.
    private static int vidasCompartidas = 3;
    private static bool reiniciarVidas = false;

    private SpriteRenderer sprite;
    private Color colorOriginal;
    private bool invulnerable = false;

    public GameObject imagenGameOver;

    [Header("Barra de vida")]
    public Slider barraVida;

    [Header("Audio Game Over")]
    public AudioSource audioGameOver;

    void Start()
    {
        // Si el jugador acaba de regresar de un Game Over,
        // comienza una partida nueva con 3 vidas.
        if (reiniciarVidas)
        {
            vidasCompartidas = 3;
            reiniciarVidas = false;
        }

        // Recuperar las vidas que tenía en la escena anterior.
        vidas = vidasCompartidas;

        imagenGameOver.SetActive(false);

        sprite = GetComponentInChildren<SpriteRenderer>();

        if (sprite != null)
        {
            colorOriginal = sprite.color;
        }

        Debug.Log("Sistema de daño iniciado. Vidas: " + vidas);

        barraVida.maxValue = 3;
        barraVida.value = vidas;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        EnemyPatrol enemigo = collision.gameObject
            .GetComponentInParent<EnemyPatrol>();

        if (enemigo != null)
        {
            RecibirDano();
        }
    }

    public void RecibirDanoMonstruo()
    {
        RecibirDano();
    }
    void RecibirDano()
    {
        if (invulnerable || vidas <= 0)
            return;

        vidas--;
        vidasCompartidas = vidas;

        barraVida.value = vidas;

        Debug.Log("¡DAÑO RECIBIDO! Vidas restantes: " + vidas);

        StartCoroutine(EfectoDano());

        if (vidas <= 0)
        {
            Debug.Log("¡GAME OVER!");

            // La siguiente vez que se cree el jugador,
            // comenzará con 3 vidas.
            reiniciarVidas = true;

            MusicaPersistente musica =
                FindFirstObjectByType<MusicaPersistente>();

            if (musica != null)
            {
                musica.DetenerMusica();
            }

            imagenGameOver.SetActive(true);

            if (audioGameOver != null)
            {
                audioGameOver.Play();
            }

            aparicionBotones.MostrarBotones();
        }
    }

    // Recuperar una vida al recoger una frutilla.
    public void RecuperarVida()
    {
        if (vidas >= 3 || vidas <= 0)
            return;

        vidas++;

        vidasCompartidas = vidas;
        barraVida.value = vidas;

        Debug.Log("¡FRUTILLA RECOGIDA! Vidas: " + vidas);
    }

    IEnumerator EfectoDano()
    {
        invulnerable = true;

        if (sprite != null)
        {
            sprite.color = Color.red;

            yield return new WaitForSeconds(tiempoRojo);

            sprite.color = colorOriginal;
        }

        yield return new WaitForSeconds(
            Mathf.Max(0, tiempoProteccion - tiempoRojo)
        );

        invulnerable = false;
    }
}




