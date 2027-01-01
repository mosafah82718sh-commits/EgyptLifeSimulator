using UnityEngine;

public sealed class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 4.1f, -7.2f);
    [SerializeField] private float followSharpness = 7f;
    [SerializeField] private float lookHeight = 1.1f;

    public void SetTarget(Transform value) => target = value;

    private void LateUpdate()
    {
        if (!target) return;
        Vector3 desired = target.TransformPoint(offset);
        float t = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, desired, t);
        Vector3 lookAt = target.position + Vector3.up * lookHeight;
        Quaternion rotation = Quaternion.LookRotation(lookAt - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, t);
    }
}