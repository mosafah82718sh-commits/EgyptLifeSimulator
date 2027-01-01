using UnityEngine;

public sealed class QualityBootstrap : MonoBehaviour
{
    public enum Preset { Low, Medium, High }
    [SerializeField] private Preset startup = Preset.Medium;

    private void Awake() => Apply(startup);

    public void Apply(Preset preset)
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = preset == Preset.Low ? 30 : 60;
        int level = preset == Preset.Low ? 0 :
            preset == Preset.Medium ? Mathf.Min(1, QualitySettings.names.Length - 1) :
            QualitySettings.names.Length - 1;
        QualitySettings.SetQualityLevel(level, true);
        QualitySettings.shadows = preset == Preset.Low ? ShadowQuality.Disable :
            preset == Preset.Medium ? ShadowQuality.HardOnly : ShadowQuality.All;
        QualitySettings.antiAliasing = preset == Preset.High ? 4 : preset == Preset.Medium ? 2 : 0;
    }
}