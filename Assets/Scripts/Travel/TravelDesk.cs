using System.Collections.Generic;
using UnityEngine;

public sealed class TravelDesk : MonoBehaviour
{
    [System.Serializable]
    public class Route
    {
        public string fromCode;
        public string toCode;
        public string flightNumber;
        public int fare;
        public int departureMinute;
    }

    [SerializeField] private List<Route> routes = new List<Route>();
    public FlightTicket Book(string from, string to)
    {
        Route route = routes.Find(r => r.fromCode == from && r.toCode == to);
        if (route == null) return null;
        return new FlightTicket {
            originAirportCode = route.fromCode,
            destinationAirportCode = route.toCode,
            flightNumber = route.flightNumber,
            departureMinuteOfDay = route.departureMinute,
            price = route.fare,
            checkedIn = false
        };
    }
}