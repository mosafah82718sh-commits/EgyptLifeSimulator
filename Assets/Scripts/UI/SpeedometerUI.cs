using UnityEngine;
using UnityEngine.UI;

public sealed class SpeedometerUI : MonoBehaviour
{
    [SerializeField] private VehicleController vehicle;
    [SerializeField] private Text speedText;

    private void Update()
    {
        if (vehicle && speedText)
            speedText.text = Mathf.RoundToInt(vehicle.SpeedKph).ToString("000") + " km/h";
    }
}