using UnityEngine;

public sealed class MobileInput : MonoBehaviour
{
    public enum SteeringMode { DirectionButtons = 0, TiltPhone = 1 }

    public static MobileInput Instance { get; private set; }
    public float Throttle { get; private set; }
    public float Steering { get; private set; }
    public bool Brake { get; private set; }
    public bool Handbrake { get; private set; }
    public SteeringMode CurrentSteeringMode { get; private set; } = SteeringMode.DirectionButtons;

    [Header("Tilt steering")]
    [SerializeField, Range(0.05f, 1f)] private float tiltSensitivity = 0.38f;
    [SerializeField, Range(0.1f, 10f)] private float tiltSmoothing = 4f;
    [SerializeField, Range(0.02f, 0.5f)] private float tiltDeadZone = 0.08f;
    private float tiltCenter;
    private bool tiltCalibrated;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        CurrentSteeringMode = (SteeringMode)Mathf.Clamp(PlayerPrefs.GetInt("EgyptLife_SteeringMode", 0), 0, 1);
    }

    private void Update()
    {
        if (CurrentSteeringMode != SteeringMode.TiltPhone) return;

        // On landscape phones, horizontal tilt is read from the gravity vector's X axis.
        float raw = Input.acceleration.x;
        if (!tiltCalibrated)
        {
            tiltCenter = raw;
            tiltCalibrated = true;
        }

        float delta = raw - tiltCenter;
        if (Mathf.Abs(delta) < tiltDeadZone) delta = 0f;
        float target = Mathf.Clamp(delta / Mathf.Max(0.05f, tiltSensitivity), -1f, 1f);
        Steering = Mathf.Lerp(Steering, target, Time.deltaTime * tiltSmoothing);
    }

    public void SetSteeringMode(int mode)
    {
        CurrentSteeringMode = (SteeringMode)Mathf.Clamp(mode, 0, 1);
        PlayerPrefs.SetInt("EgyptLife_SteeringMode", (int)CurrentSteeringMode);
        PlayerPrefs.Save();
        tiltCalibrated = false;
        if (CurrentSteeringMode == SteeringMode.DirectionButtons) Steering = 0f;
    }

    public void RecalibrateTilt()
    {
        tiltCenter = Input.acceleration.x;
        tiltCalibrated = true;
        Steering = 0f;
    }

    public void SetThrottle(float v) => Throttle = Mathf.Clamp(v, -1f, 1f);
    public void SetSteering(float v)
    {
        if (CurrentSteeringMode == SteeringMode.DirectionButtons)
            Steering = Mathf.Clamp(v, -1f, 1f);
    }
    public void SetBrake(bool v) => Brake = v;
    public void SetHandbrake(bool v) => Handbrake = v;

    public void Clear()
    {
        Throttle = 0f;
        Steering = 0f;
        Brake = false;
        Handbrake = false;
    }

    private void OnDisable() => Clear();
}