using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 2f;
    public float distancia = 2f;

    [Header("Dirección")]
    public bool movimientoVertical = false;

    private Vector3 posicionInicial;
    private bool moverAdelante = true;

    private Vector3 escalaOriginal;
    private Transform canvasMensaje;
    private Transform textoMensaje;
    private Vector3 escalaOriginalCanvas;

    void Start()
    {
        posicionInicial = transform.position;
        escalaOriginal = transform.localScale;
        canvasMensaje = transform.Find("CanvasDialogo");
        if (canvasMensaje != null)
        {
            escalaOriginalCanvas = canvasMensaje.localScale;
        }
    }

    void Update()
    {
        if (movimientoVertical)
        {
            if (moverAdelante)
            {
                transform.Translate(Vector2.up * velocidad * Time.deltaTime);
            }
            else
            {
                transform.Translate(Vector2.down * velocidad * Time.deltaTime);
            }

            if (transform.position.y >= posicionInicial.y + distancia)
                moverAdelante = false;

            if (transform.position.y <= posicionInicial.y - distancia)
                moverAdelante = true;
        }
        else
        {
            if (moverAdelante)
            {
                transform.Translate(Vector2.right * velocidad * Time.deltaTime);
            }
            else
            {
                transform.Translate(Vector2.left * velocidad * Time.deltaTime);
            }

            if (transform.position.x >= posicionInicial.x + distancia)
                moverAdelante = false;

            if (transform.position.x <= posicionInicial.x - distancia)
                moverAdelante = true;

            // Voltear el enemigo según su dirección
            Vector3 escala = escalaOriginal;
            escala.x = Mathf.Abs(escalaOriginal.x) * (moverAdelante ? 1 : -1);
            transform.localScale = escala;

            if (canvasMensaje != null)
            {
                Vector3 escalaCanvas = canvasMensaje.localScale;
                escalaCanvas.x = Mathf.Abs(escalaCanvas.x) * (moverAdelante ? -1 : 1);
                canvasMensaje.localScale = escalaCanvas;
            }

            if (canvasMensaje != null)
            {
                Vector3 escalaCanvas = canvasMensaje.localScale;

                escalaCanvas.x = Mathf.Abs(escalaOriginalCanvas.x) *
                                 (moverAdelante ? 1 : -1);

                canvasMensaje.localScale = escalaCanvas;
            }
        }
        // Mantener el mensaje sin voltearse
        if (canvasMensaje != null)
        {
            canvasMensaje.rotation = Quaternion.identity;
        }
    }
}



