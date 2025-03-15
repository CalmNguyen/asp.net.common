using NNPN.Framework.Helpers.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Booking
{
    public class BookingFlight
    {
        public int Index { get; set; }
        public int BookingId { get; set; }
        public string FlightId { get; set; }
        public string FlightKey { get; set; }

        //[JsonConverter(typeof(DateFormatConverter), "yyyy-MM-dd HH:mm")]
        public DateTime DepartureDate { get; set; }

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

        //[JsonConverter(typeof(DateFormatConverter), "yyyy-MM-dd HH:mm")]
        public DateTime DepartureTime { get; set; }

        //[JsonConverter(typeof(DateFormatConverter), "yyyy-MM-dd HH:mm")]
        public DateTime ArrivalDate { get; set; }

        //[JsonConverter(typeof(DateFormatConverter), "yyyy-MM-dd HH:mm")]
        public DateTime Arrivaltime { get; set; }

        public string? FlightDuration { get; set; }
        public string SystemCode { get; set; }
        public string CarrierCode { get; set; }
        public string? OperatingCode { get; set; }
        public string FlightNumber { get; set; }
        public string? FlightNumCode { get; set; }
        public string Cabin { get; set; }
        public string FareClass { get; set; }
        public string FareBasis { get; set; }
        public string FareType { get; set; }
    }
}