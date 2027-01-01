using UnityEngine;

[CreateAssetMenu(menuName = "Egypt Life/Car Definition", fileName = "CarDefinition")]
public sealed class CarDefinition : ScriptableObject
{
    public string carId = "egypt_sedan_01";
    public string displayName = "Sedan";
    [Min(0)] public int price = 150000;
    [Min(1)] public float maxSpeedKmh = 160f;
    [Min(1)] public float acceleration = 8f;
    public GameObject vehiclePrefab;
}