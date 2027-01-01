using UnityEngine;
using UnityEngine.EventSystems;

public sealed class SteeringWheelControl : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private MobileInput input;
    [SerializeField] private RectTransform wheelVisual;
    [SerializeField, Range(40f, 240f)] private float dragRange = 115f;
    [SerializeField, Range(45f, 180f)] private float maxWheelAngle = 135f;
    [SerializeField, Range(1f, 12f)] private float returnSpeed = 5f;

    private float dragValue;
    private bool isDragging;

    public void Bind(MobileInput target, RectTransform visual)
    {
        input = target;
        wheelVisual = visual;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isDragging = true;
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging) return;
        if (input == null) input = MobileInput.Instance;
        if (input == null) return;

        input.SetSteeringMode((int)MobileInput.SteeringMode.DirectionButtons);
        dragValue = Mathf.Clamp(dragValue + eventData.delta.x / dragRange, -1f, 1f);
        input.SetSteering(dragValue);
        UpdateWheelVisual();
    }

    public void OnPointerUp(PointerEventData eventData) => BeginReturn();
    public void OnPointerExit(PointerEventData eventData)
    {
        if (isDragging) BeginReturn();
    }

    private void Update()
    {
        if (isDragging) return;

        dragValue = Mathf.MoveTowards(dragValue, 0f, returnSpeed * Time.unscaledDeltaTime);
        if (input == null) input = MobileInput.Instance;
        if (input != null) input.SetSteering(dragValue);
        UpdateWheelVisual();
    }

    private void BeginReturn()
    {
        isDragging = false;
    }

    private void UpdateWheelVisual()
    {
        if (wheelVisual != null)
        {
            Quaternion target = Quaternion.Euler(0f, 0f, -dragValue * maxWheelAngle);
            wheelVisual.localRotation = Quaternion.Slerp(
                wheelVisual.localRotation, target, Time.unscaledDeltaTime * returnSpeed);
        }
    }

    private void OnDisable()
    {
        isDragging = false;
        dragValue = 0f;
        if (input != null) input.SetSteering(0f);
        if (wheelVisual != null) wheelVisual.localRotation = Quaternion.identity;
    }
}