using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public sealed class VehicleController : MonoBehaviour
{
    [Header("Prototype physics")]
    [SerializeField] private float engineForce = 9500f;
    [SerializeField] private float reverseForce = 4500f;
    [SerializeField] private float brakeForce = 12000f;
    [SerializeField] private float maxForwardSpeed = 34f;
    [SerializeField] private float steeringDegreesPerSecond = 100f;
    [SerializeField, Range(0.1f, 1f)] private float highSpeedSteering = 0.42f;
    [SerializeField] private float normalDrag = 0.12f;
    [SerializeField] private float handbrakeDrag = 2.2f;

    private Rigidbody body;
    private float throttle;
    private float steer;
    private bool brake;
    private bool handbrake;

    public float SpeedKph => body ? body.velocity.magnitude * 3.6f : 0f;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.mass = 1250f;
        body.centerOfMass = new Vector3(0f, -0.45f, 0.05f);
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    private void Update()
    {
        float kbThrottle = Input.GetAxisRaw("Vertical");
        float kbSteer = Input.GetAxisRaw("Horizontal");
        float touchThrottle = MobileInput.Instance ? MobileInput.Instance.Throttle : 0f;
        float touchSteer = MobileInput.Instance ? MobileInput.Instance.Steering : 0f;

        throttle = Mathf.Clamp(kbThrottle + touchThrottle, -1f, 1f);
        steer = Mathf.Clamp(kbSteer + touchSteer, -1f, 1f);
        brake = Input.GetKey(KeyCode.S) || (MobileInput.Instance && MobileInput.Instance.Brake);
        handbrake = Input.GetKey(KeyCode.Space) || (MobileInput.Instance && MobileInput.Instance.Handbrake);
    }

    private void FixedUpdate()
    {
        Vector3 localVelocity = transform.InverseTransformDirection(body.velocity);
        float forwardSpeed = localVelocity.z;

        if (throttle > 0f && forwardSpeed < maxForwardSpeed)
            body.AddForce(transform.forward * throttle * engineForce, ForceMode.Force);
        else if (throttle < 0f)
        {
            if (forwardSpeed > 0.8f)
                body.AddForce(-transform.forward * brakeForce * -throttle, ForceMode.Force);
            else
                body.AddForce(transform.forward * throttle * reverseForce, ForceMode.Force);
        }

        if (brake && body.velocity.sqrMagnitude > 0.1f)
            body.AddForce(-body.velocity.normalized * brakeForce, ForceMode.Force);

        float speed01 = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / maxForwardSpeed);
        float steeringFactor = Mathf.Lerp(1f, highSpeedSteering, speed01);
        if (body.velocity.sqrMagnitude > 0.5f)
        {
            float direction = forwardSpeed >= 0f ? 1f : -1f;
            float yaw = steer * steeringDegreesPerSecond * steeringFactor * direction * Time.fixedDeltaTime;
            body.MoveRotation(body.rotation * Quaternion.Euler(0f, yaw, 0f));
        }

        body.linearDamping = handbrake ? handbrakeDrag : normalDrag;
    }
}