using UnityEngine;

public sealed class MobileInput : MonoBehaviour
{
    public static MobileInput Instance { get; private set; }
    public float Throttle { get; private set; }
    public float Steering { get; private set; }
    public bool Brake { get; private set; }
    public bool Handbrake { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void SetThrottle(float v) => Throttle = Mathf.Clamp(v, -1f, 1f);
    public void SetSteering(float v) => Steering = Mathf.Clamp(v, -1f, 1f);
    public void SetBrake(bool v) => Brake = v;
    public void SetHandbrake(bool v) => Handbrake = v;
    public void Clear() { Throttle = 0f; Steering = 0f; Brake = false; Handbrake = false; }
    private void OnDisable() => Clear();
}