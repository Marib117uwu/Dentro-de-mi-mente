using UnityEngine;

public class MovimientoMonstruo : MonoBehaviour
{
    [Header("Movimiento vertical")]
    public float velocidad = 2f;
    public float distancia = 3f;

    private Vector3 posicionInicial;
    private bool subiendo = true;
    private Animator animator;

    private void Start()
    {
        posicionInicial = transform.position;
        animator = GetComponent<Animator>();

        if (animator != null)
            animator.SetBool("MirandoArriba", true);
    }

    private void Update()
    {
        float limiteSuperior = posicionInicial.y + distancia;
        float limiteInferior = posicionInicial.y - distancia;

        if (subiendo)
        {
            transform.position += Vector3.up * velocidad * Time.deltaTime;

            if (transform.position.y >= limiteSuperior)
            {
                subiendo = false;
                ActualizarAnimacion();
            }
        }
        else
        {
            transform.position += Vector3.down * velocidad * Time.deltaTime;

            if (transform.position.y <= limiteInferior)
            {
                subiendo = true;
                ActualizarAnimacion();
            }
        }
    }

    private void ActualizarAnimacion()
    {
        if (animator != null)
            animator.SetBool("MirandoArriba", subiendo);
    }
}
