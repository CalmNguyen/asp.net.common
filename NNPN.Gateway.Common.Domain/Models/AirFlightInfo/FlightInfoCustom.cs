namespace NNPN.Gateway.Common.Domain.Models.AirFlightInfo
{
    public class FlightInfoCustom
    {
        public DateTime DepartureDate { get; set; }
        public string DepartureLocationId { get; set; }
        public string DepartureStationTerminal { get; set; }

        public DateTime ArrivalDate { get; set; }
        public string ArrivalLocationId { get; set; }
        public string ArrivalStationTerminal { get; set; }

        public string AircraftFlightCode { get; set; }
        public int FlightDurationByMinutes { get; set; }
        public string FlightDuration { get; set; }

        public string CarrierCode { get; set; }
        public string FlightNumber { get; set; }

        public string FreeText { get; set; }
        public Dictionary<string, int> CabinClassOfSeat { get; set; }
        public Dictionary<string, string> BookingClassDesignator { get; set; }
    }
}
