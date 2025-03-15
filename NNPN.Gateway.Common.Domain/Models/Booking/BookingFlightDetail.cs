using Newtonsoft.Json;
using NNPN.Gateway.Common.Domain.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Booking
{
    public class BookingFlightDetail
    {
        public int FlightId { get; set; }
        public int SegmentId { get; set; }
        /// <summary>
        /// For mapping Segment and annother sector info in Response data
        /// </summary>
        public string SegmentKey { get; set; }
        public string Origin { get; set; }
        public string OriginName { get; set; }
        public string OriginNameEn { get; set; }
        public string OriginCityName { get; set; }
        public string OriginCityNameEn { get; set; }
        public string OriginTerminal { get; set; }
        public string Destination { get; set; }
        public string DestinationName { get; set; }
        public string DestinationNameEn { get; set; }
        public string DestinationCityName { get; set; }
        public string DestinationCityNameEn { get; set; }
        public string DestinationTerminal { get; set; }
        [JsonConverter(typeof(DateFormatConverter), "yyyy-MM-dd HH:mm")]
        public DateTime DepartureDate { get; set; }
        [JsonConverter(typeof(DateFormatConverter), "yyyy-MM-dd HH:mm")]
        public DateTime DepartureTime { get; set; }
        [JsonConverter(typeof(DateFormatConverter), "yyyy-MM-dd HH:mm")]
        public DateTime Arrivaltime { get; set; }
        public int FlightOrder { get; set; }
        public string FlightNumber { get; set; }
        public string OperatingCode { get; set; }
        public string CarrierCode { get; set; }
        public string FlightDuration { get; set; }
        public int FlightDurationByMinute { get; set; }
        public string AirCraftType { get; set; }
        public string AirCraftDescription { get; set; }
        public string Cabin { get; set; }
        public string FareClass { get; set; }
        public string FareBasis { get; set; }
        public string FareType { get; set; }
        public string Status { get; set; }
    }
}
