using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [Header("Movimiento")]
    public float runSpeed = 3f;

    [Header("Joystick")]
    public JoystickUI joystick;

    [Header("Orientacion")]
    public SpriteRenderer spriteRenderer;

    private Rigidbody2D rb2D;
    private Vector2 movimiento;

    void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        if (joystick != null)
        {
            movimiento = new Vector2(
                joystick.Horizontal,
                joystick.Vertical
            );

            movimiento = Vector2.ClampMagnitude(movimiento, 1f);

            rb2D.velocity = movimiento * runSpeed;

            // Voltear al hamster segun la direccion
            if (movimiento.x > 0.1f)
            {
                spriteRenderer.flipX = false;
            }
            else if (movimiento.x < -0.1f)
            {
                spriteRenderer.flipX = true;
            }
        }
        else
        {
            Debug.LogWarning("No hay un joystick asignado");
        }
    }
}





