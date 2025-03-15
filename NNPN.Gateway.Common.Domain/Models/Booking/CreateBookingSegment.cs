using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Booking
{
    public class CreateBookingSegment
    {
        public string TrackId { get; set; }
        public string SystemCode { get; set; }
        public string CarrierCode { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public DateTime FlightDate { get; set; }
        public DateTime ArrivalDate { get; set; }
        public int FlightId { get; set; }
        public int SegmentId { get; set; }
        public string CabinClass { get; set; }
        public string FlightNumber { get; set; }

        public string? FlightStatus { get; set; }
        public bool IsThroughFlight { get; set; }
        public bool IsDeiExists { get; set; }
        public string FareClass { get; set; }
        public string FareBasis { get; set; }
        public string BookingClass { get; set; }
        public string AircraftType { get; set; }
        public string? PromoCode { get; set; }
        public int DataOptionId { get; set; }
    }
}
