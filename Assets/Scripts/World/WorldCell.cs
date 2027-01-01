using UnityEngine;

public sealed class WorldCell : MonoBehaviour
{
    [SerializeField] private string cellId = "EG-SHR-ZAQ-001";
    [SerializeField] private GameObject contentRoot;
    public string CellId => cellId;
    public void SetLoaded(bool loaded)
    {
        if (contentRoot) contentRoot.SetActive(loaded);
    }
}