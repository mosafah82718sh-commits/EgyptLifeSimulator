using UnityEngine;
using UnityEngine.EventSystems;

public sealed class HoldDriveButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public enum InputKind { Forward, Reverse, Left, Right, Brake, Handbrake }
    [SerializeField] private InputKind inputKind;
    [SerializeField] private MobileInput input;

    public void Bind(MobileInput target, InputKind kind) { input = target; inputKind = kind; }

    public void OnPointerDown(PointerEventData eventData) => Apply(true);
    public void OnPointerUp(PointerEventData eventData) => Apply(false);
    public void OnPointerExit(PointerEventData eventData) => Apply(false);

    private void Apply(bool pressed)
    {
        if (input == null) input = MobileInput.Instance;
        if (input == null) return;
        switch (inputKind)
        {
            case InputKind.Forward: input.SetThrottle(pressed ? 1f : 0f); break;
            case InputKind.Reverse: input.SetThrottle(pressed ? -1f : 0f); break;
            case InputKind.Left: input.SetSteering(pressed ? -1f : 0f); break;
            case InputKind.Right: input.SetSteering(pressed ? 1f : 0f); break;
            case InputKind.Brake: input.SetBrake(pressed); break;
            case InputKind.Handbrake: input.SetHandbrake(pressed); break;
        }
    }
}