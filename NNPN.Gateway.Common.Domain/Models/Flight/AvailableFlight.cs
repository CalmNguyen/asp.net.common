using System.Text.Json.Serialization;

namespace NNPN.Gateway.Common.Domain.Models.Flight
{
    public class AvailableFlight
    {
        public string? AirlineCode { get; set; }
        public string? AirlineLogo { get; set; }

        public string? MarketingCarrier { get; set; }
        public string? MarketingCarrierLogo { get; set; }
        public string? OperatingCarrier { get; set; }
        public string? OperatingCarrierLogo { get; set; }

        public string? FlightNum { get; set; }

        public string? FlightNumCode { get; set; }

        public DateTime? DepartureDate { get; set; }

        public string? Origin { get; set; }
        public string? OriginName { get; set; }
        public string? OriginCityName { get; set; }
        public string? Destination { get; set; }
        public string? DestinationName { get; set; }
        public string? DestinationCityName { get; set; }

        public string? DayChange { get; set; }

        public string? Equip { get; set; }

        public string? NumStops { get; set; }

        public string? Duration { get; set; }

        public DateTime? ArrivalDate { get; set; }

        public string? OpAirline { get; set; }
        public string? OpAirlineLogo { get; set; }
        public string? OriginTerminal { get; set; }
        public string? DestinationTerminal { get; set; }

        public string? ClassAdult { get; set; }

        public string? ClassChild { get; set; }

        public string? ClassInfant { get; set; }

        public string? IsLastItem { get; set; }

        public string? StopTime { get; set; }

        /// <summary>
        /// Temporary to Aggrigate data
        /// </summary>
        [JsonIgnore]
        public int StopTimeByMinute { get; set; }

        public string? StopOvernight { get; set; }

        public string? ChangeStation { get; set; }

        public string? ChangeAirport { get; set; }

        public bool NonRefund { get; set; }
    }
}
