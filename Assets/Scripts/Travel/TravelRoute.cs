using UnityEngine;

public enum TravelMode { Road, Sea, Air }

[CreateAssetMenu(menuName = "Egypt Life/Travel Route", fileName = "TravelRoute")]
public sealed class TravelRoute : ScriptableObject
{
    public string routeId;
    public string origin;
    public string destination;
    public TravelMode mode;
    [Min(0)] public int ticketPrice;
    [Min(1)] public int travelMinutes = 10;
    public string destinationScene;
}