
using UnityEngine;
using UnityEngine.EventSystems;

public class JoystickUI : MonoBehaviour,
    IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform fondo;
    public RectTransform mango;

    public float Horizontal { get; private set; }
    public float Vertical { get; private set; }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 posicion;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            fondo,
            eventData.position,
            eventData.pressEventCamera,
            out posicion
        );

        float radio = fondo.rect.width / 2f;

        posicion = Vector2.ClampMagnitude(posicion, radio);

        mango.anchoredPosition = posicion;

        Horizontal = posicion.x / radio;
        Vertical = posicion.y / radio;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Horizontal = 0f;
        Vertical = 0f;

        mango.anchoredPosition = Vector2.zero;
    }
}


