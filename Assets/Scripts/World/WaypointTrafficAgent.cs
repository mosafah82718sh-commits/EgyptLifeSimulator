using UnityEngine;

/// <summary>Lightweight waypoint traffic prototype. Assign ordered waypoint transforms.</summary>
public sealed class WaypointTrafficAgent : MonoBehaviour
{
    [SerializeField] private Transform[] waypoints;
    [SerializeField, Min(1f)] private float speed = 7f;
    [SerializeField, Min(0.1f)] private float turnSpeed = 3f;
    [SerializeField, Min(0.2f)] private float reachDistance = 2f;
    private int targetIndex;

    private void Update()
    {
        if (waypoints == null || waypoints.Length == 0) return;
        var target = waypoints[targetIndex];
        if (!target) return;
        Vector3 delta = target.position - transform.position;
        delta.y = 0f;
        if (delta.sqrMagnitude <= reachDistance * reachDistance)
        {
            targetIndex = (targetIndex + 1) % waypoints.Length;
            return;
        }
        if (delta.sqrMagnitude > 0.001f)
        {
            var desired = Quaternion.LookRotation(delta.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, desired, turnSpeed * Time.deltaTime);
        }
        transform.position += transform.forward * (speed * Time.deltaTime);
    }
}