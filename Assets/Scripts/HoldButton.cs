using UnityEngine;
using UnityEngine.EventSystems;

public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public bool IsHeld { get; private set; }
    public int ActivePointerId { get; private set; } = -1;

    public void OnPointerDown(PointerEventData eventData)
    {
        IsHeld = true;
        ActivePointerId = eventData.pointerId;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId == ActivePointerId || ActivePointerId == -1)
        {
            IsHeld = false;
            ActivePointerId = -1;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (eventData.pointerId == ActivePointerId)
        {
            IsHeld = false;
            ActivePointerId = -1;
        }
    }
}