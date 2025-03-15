using NNPN.Gateway.Common.Domain.Enums;

namespace NNPN.Gateway.Common.Domain.Models.Booking
{
    public class ModifySegmentRequest : SaveBookingReqBase
    {
        public string SecurityToken { get; set; }
        public string OldLogicalFlightKey { get; set; }
        public int OldLogicalFlightId { get; set; }
        public int OldSegmentId { get; set; }
        public DateTime FlightDate { get; set; }
        public string LogicalFlightKeyNew { get; set; }
        public int LogicalFlightIdNew { get; set; }
        public int FareInfoId { get; set; }
        public CreateBookingSegment Flight { get; set; }
        //public CreateBookingSegment FlightOld { get; set; }
        //public List<CreateBookingFareInfo> FareInfos { get; set; }
        //public List<BookingCustomerModel> Customers { get; set; }
        //public List<BookingCustomerFareModel> FareCustomers { get; set; }
        //public List<BookingSeatResponse> Seats { get; set; }
        public string IPAddress { get; set; }
        public ItineraryType Itinerary { get; set; }

        public string ContactTitle { get; set; }
        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public string ContactEmail { get; set; }
        public string SessionData { get; set; }
        public bool IsConfirm { get; set; }
        public int PartnerId { get; set; }
    }
}
