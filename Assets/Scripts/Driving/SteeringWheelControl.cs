using UnityEngine;
using UnityEngine.EventSystems;

public sealed class SteeringWheelControl : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private MobileInput input;
    [SerializeField] private RectTransform wheelVisual;
    [SerializeField, Range(40f, 240f)] private float dragRange = 115f;
    [SerializeField, Range(45f, 180f)] private float maxWheelAngle = 135f;
    private float dragValue;

    public void Bind(MobileInput target, RectTransform visual)
    {
        input = target;
        wheelVisual = visual;
    }

    public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

    public void OnDrag(PointerEventData eventData)
    {
        if (input == null) input = MobileInput.Instance;
        if (input == null) return;
        input.SetSteeringMode((int)MobileInput.SteeringMode.DirectionButtons);
        dragValue = Mathf.Clamp(dragValue + eventData.delta.x / dragRange, -1f, 1f);
        input.SetSteering(dragValue);
        if (wheelVisual != null)
            wheelVisual.localRotation = Quaternion.Euler(0f, 0f, -dragValue * maxWheelAngle);
    }

    public void OnPointerUp(PointerEventData eventData) => Center();
    public void OnPointerExit(PointerEventData eventData) => Center();

    private void Center()
    {
        dragValue = 0f;
        if (input != null) input.SetSteering(0f);
        if (wheelVisual != null) wheelVisual.localRotation = Quaternion.identity;
    }

    private void OnDisable() => Center();
}