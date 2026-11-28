using UnityEngine;

public class LanzarCorazon : MonoBehaviour
{
    [Header("Proyectil")]
    public GameObject prefabCorazon;
    public Transform puntoLanzamiento;
    public float velocidadProyectil = 5f;

    [Header("Orientacion")]
    public SpriteRenderer spriteRenderer;

    [Header("Animacion")]
    public Animator animator;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Lanzar();
        }
    }

    public void Lanzar()
    {
        if (SistemaCorazones.instancia == null)
            return;

        if (!SistemaCorazones.instancia.UsarCorazon())
            return;

        if (animator != null)
        {
            animator.SetTrigger("Lanzar");
        }

        GameObject corazon = Instantiate(
            prefabCorazon,
            puntoLanzamiento.position,
            Quaternion.identity
        );

        corazon.SetActive(true);

        float direccion = spriteRenderer.flipX ? -1f : 1f;

        Rigidbody2D rb = corazon.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.velocity = new Vector2(
                direccion * velocidadProyectil,
                0f
            );
        }

        Destroy(corazon, 1.5f);
    }
}

