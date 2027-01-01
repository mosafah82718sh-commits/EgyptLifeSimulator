using System;

[Serializable]
public class FlightTicket
{
    public string originAirportCode;
    public string destinationAirportCode;
    public string flightNumber;
    public int departureMinuteOfDay;
    public int price;
    public bool checkedIn;
}