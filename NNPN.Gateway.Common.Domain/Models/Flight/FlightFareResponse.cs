namespace NNPN.Gateway.Common.Domain.Models.Flight
{
    public class FlightFareResponse
    {
        public string Origin { get; set; }
        public string OriginName { get; set; }
        public string OriginCityName { get; set; }

        public string Destination { get; set; }
        public string DestinationName { get; set; }
        public string DestinationCityName { get; set; }

        public string AirlineCode { get; set; }
        public string AirlineLogo { get; set; }
        public string MarketingCarrier { get; set; }
        public string MarketingCarrierLogo { get; set; }
        public string OperatingCarrier { get; set; }
        public string OperatingCarrierLogo { get; set; }
        public DateTime DepartureDate { get; set; }
        public DateTime DepartureTime { get; set; }

        public DateTime ArrivalDate { get; set; }
        public DateTime ArrivalTime { get; set; }

        public string Duration { get; set; }

        public int IndexId { get; set; }
        public int FareDataId { get; set; }

        public int StopNum { get; set; }
        public string FlightNum { get; set; }
        public FlightResponse FlightData { get; set; }
        public List<AvailableFlight> ListAvailableFlight { get; set; }
    }
}
