namespace NNPN.Gateway.Common.Domain.Models.Flight
{
    public class FlightSegment
    {
        public int FlightId { get; set; }
        public int? SegmentId { get; set; }
        public string? TrackingId { get; set; }
        public int DataOptionId { get; set; }
        public string Origin { get; set; }
        public string OriginName { get; set; }
        public string? OriginNameEn { get; set; }
        public string OriginCityName { get; set; }
        public string? OriginCityNameEn { get; set; }
        public string Destination { get; set; }
        public string DestinationName { get; set; }
        public string? DestinationNameEn { get; set; }
        public string DestinationCityName { get; set; }
        public string? DestinationCityNameEn { get; set; }
        public DateTime DepartureDate { get; set; }
        public DateTime ArrivalDate { get; set; }
        public bool International { get; set; }
        public int FlightTime { get; set; }
        public int DurationByMinute { get; set; }
        public string Duration { get; set; }
        public string FlightNumCode { get; set; }
        public string FlightNumber { get; set; }
        public string? FareClass { get; set; }
        public string? FareBasis { get; set; }
        public string? FareType { get; set; }
        /// <summary>
        /// Display Aircraft Code.
        /// Ex: "320"
        /// </summary>
        public string? AircraftType { get; set; }
        /// <summary>
        /// Display Aircraft info.
        /// Ex: "AIRBUS A321"
        /// </summary>
        public string? AircraftDescription { get; set; }

        public string? AircraftLayoutName { get; set; }
        //public string ServiceType { get; set; }
        public string? MarketingCode { get; set; }
        public string? OperatingCode { get; set; }
        public string? Cabin { get; set; }
        
        public string? StopTime { get; set; }
        public string? ChangeStation { get; set; }
        public string? ChangeStationEn { get; set; }
        public string? OriginTerminal { get; set; }
        public string? DestinationTerminal { get; set; }
        public List<FlightService>? InFlightServices { get; set; }
        public List<FlightService>? Services { get; set; }
    }
}
