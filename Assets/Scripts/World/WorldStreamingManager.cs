using System.Collections.Generic;
using UnityEngine;

public sealed class WorldStreamingManager : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private List<WorldCell> cells = new List<WorldCell>();
    [SerializeField] private float activationRadius = 500f;
    [SerializeField] private float updateEverySeconds = 1f;
    private float elapsed;

    private void Update()
    {
        if (!player) return;
        elapsed += Time.deltaTime;
        if (elapsed < updateEverySeconds) return;
        elapsed = 0f;
        float radiusSqr = activationRadius * activationRadius;
        foreach (WorldCell cell in cells)
        {
            if (!cell) continue;
            bool active = (cell.transform.position - player.position).sqrMagnitude <= radiusSqr;
            cell.SetLoaded(active);
        }
    }
}