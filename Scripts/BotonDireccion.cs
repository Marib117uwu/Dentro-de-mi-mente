using UnityEngine;
using UnityEngine.EventSystems;

public class BotonDireccion : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler
{
    public ControlMovimiento jugador;
    public Vector2 direccion;

    public void OnPointerDown(PointerEventData eventData)
    {
        jugador.Mover(direccion);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        jugador.Detener();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        jugador.Detener();
    }
}

