using UnityEngine;
using UnityEngine.EventSystems;

public class VirtualJoystick : MonoBehaviour, IDragHandler, IPointerUpHandler, IPointerDownHandler
{
    [Header("References")]
    public RectTransform background;
    public RectTransform handle;

    private Vector2 inputVector;
    public Vector2 InputDirection => inputVector;

    public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 pos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background, eventData.position, eventData.pressEventCamera, out pos);

        float radius = background.sizeDelta.x * 0.5f;
        pos = Vector2.ClampMagnitude(pos, radius);
        handle.localPosition = pos;
        inputVector = pos / radius;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        inputVector = Vector2.zero;
        handle.localPosition = Vector2.zero;
    }
}