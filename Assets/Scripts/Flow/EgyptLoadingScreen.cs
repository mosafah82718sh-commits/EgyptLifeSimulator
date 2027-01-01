using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EgyptLoadingScreen : MonoBehaviour
{
    [SerializeField] private Slider progressBar;
    [SerializeField] private Text progressLabel;
    [SerializeField] private Text tipLabel;

    public void SetReferences(Slider bar, Text label, Text tip)
    {
        progressBar = bar;
        progressLabel = label;
        tipLabel = tip;
    }

    private readonly string[] tips =
    {
        "استكشف الشوارع والأحياء المصرية بهدوء.",
        "حافظ على سيارتك وتابع حالة الوقود.",
        "يمكنك تغيير جودة الرسومات من الإعدادات.",
        "كل منطقة جديدة ستُحمّل عند الاقتراب منها."
    };

    private IEnumerator Start()
    {
        if (tipLabel) tipLabel.text = tips[Random.Range(0, tips.Length)];
        yield return null;
        string target = string.IsNullOrEmpty(EgyptSceneFlow.TargetScene) ? "Prototype_Egypt" : EgyptSceneFlow.TargetScene;
        AsyncOperation operation = SceneManager.LoadSceneAsync(target);
        if (operation == null)
        {
            if (progressLabel) progressLabel.text = "تعذر تحميل المنطقة";
            yield break;
        }

        operation.allowSceneActivation = false;
        while (operation.progress < 0.9f)
        {
            float value = Mathf.Clamp01(operation.progress / 0.9f);
            UpdateProgress(value);
            yield return null;
        }

        // Briefly show completion so the transition feels deliberate.
        UpdateProgress(1f);
        yield return new WaitForSeconds(0.25f);
        operation.allowSceneActivation = true;
    }

    private void UpdateProgress(float value)
    {
        if (progressBar) progressBar.value = value;
        if (progressLabel) progressLabel.text = Mathf.RoundToInt(value * 100f) + "%";
    }
}