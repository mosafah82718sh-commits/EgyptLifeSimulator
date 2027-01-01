using UnityEngine;
using UnityEngine.SceneManagement;

public class EgyptSceneFlow : MonoBehaviour
{
    public static string TargetScene = "Prototype_Egypt";

    public void StartNewGame()
    {
        TargetScene = "Prototype_Egypt";
        SceneManager.LoadScene("Loading");
    }

    public void ContinueGame()
    {
        string saved = PlayerPrefs.GetString("EgyptLife_LastScene", "Prototype_Egypt");
        TargetScene = string.IsNullOrEmpty(saved) ? "Prototype_Egypt" : saved;
        SceneManager.LoadScene("Loading");
    }

    public void OpenSettings()
    {
        var panel = GameObject.Find("SettingsPanel");
        if (panel) panel.SetActive(!panel.activeSelf);
    }

    public void CloseSettings()
    {
        var panel = GameObject.Find("SettingsPanel");
        if (panel) panel.SetActive(false);
    }

    public void SetQuality(int index)
    {
        QualitySettings.SetQualityLevel(Mathf.Clamp(index, 0, QualitySettings.names.Length - 1), true);
        PlayerPrefs.SetInt("EgyptLife_Quality", index);
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat("EgyptLife_Volume", AudioListener.volume);
    }
}