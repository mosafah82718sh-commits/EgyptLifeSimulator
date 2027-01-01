using UnityEngine;

public class EgyptWorldAtmosphere : MonoBehaviour
{
    [Header("Time of day")]
    [Range(0f, 1f)] public float timeOfDay = 0.38f;
    public Light sun;
    public Color morningColor = new Color(1f, 0.78f, 0.56f);
    public Color daylightColor = new Color(1f, 0.95f, 0.84f);

    private void Awake()
    {
        Application.targetFrameRate = 60;
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 90f;
        RenderSettings.fogEndDistance = 360f;
        RenderSettings.fogColor = new Color(0.73f, 0.69f, 0.59f);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.58f, 0.57f, 0.52f);

        if (sun)
        {
            sun.transform.rotation = Quaternion.Euler(Mathf.Lerp(12f, 65f, timeOfDay), 145f, 0f);
            sun.color = Color.Lerp(morningColor, daylightColor, Mathf.Clamp01(timeOfDay * 2f));
            sun.intensity = Mathf.Lerp(0.75f, 1.15f, timeOfDay);
        }

        int savedQuality = PlayerPrefs.GetInt("EgyptLife_Quality", -1);
        if (savedQuality >= 0 && savedQuality < QualitySettings.names.Length)
            QualitySettings.SetQualityLevel(savedQuality, true);
        AudioListener.volume = PlayerPrefs.GetFloat("EgyptLife_Volume", 1f);
    }
}