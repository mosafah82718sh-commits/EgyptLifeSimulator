using UnityEngine;
using UnityEngine.SceneManagement;

public class EgyptSceneFlow : MonoBehaviour
{
    public static string TargetScene = "Prototype_Egypt";

    public void StartNewGame()
    {
        TargetScene = "Prototype_Egypt";
        EgyptSaveSystem.SetScene(TargetScene);
        SceneManager.LoadScene("Loading");
    }

    public void ContinueGame()
    {
        string saved = EgyptSaveSystem.Load().currentScene;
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
        int safeIndex = Mathf.Clamp(index, 0, Mathf.Max(0, QualitySettings.names.Length - 1));
        QualitySettings.SetQualityLevel(safeIndex, true);
        PlayerPrefs.SetInt("EgyptLife_Quality", safeIndex);
        PlayerPrefs.Save();
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat("EgyptLife_Volume", AudioListener.volume);
        PlayerPrefs.Save();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) EgyptSaveSystem.Save();
    }

    private void OnApplicationQuit() => EgyptSaveSystem.Save();
}