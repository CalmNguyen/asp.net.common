using NNPN.Gateway.Common.Domain.Models.Flight;

namespace NNPN.Gateway.Common.Domain.Models.Booking
{
    public class CreateBookingRequest : SaveBookingReqBase
    {
        public int OrderId { get; set; }
        public int Itinerary { get; set; }
        public string? ContactTitle { get; set; }
        public string? ContactName { get; set; }
        public string? ContactPhone { get; set; }
        public string? ContactEmail { get; set; }
        public string? ContactAddress { get; set; }
        public string? ContactRemark { get; set; }
        public string? ContactSystemPhone { get; set; }
        public string? ContactSystemEmail { get; set; }
        public string? IPAddress { get; set; }
        public List<FlightResponse> Flights { get; set; }
        public List<BookingCustomer> CustomerInfos { get; set; }
        public List<BookingServiceModel>? Services { get; set; }
        public List<BookingSeatModel>? Seats { get; set; }
        public string? PromoCode { get; set; }
        public int? PartnerId { get; set; }
        public decimal? TotalFareAmount { get; set; }
        public bool IsSendBookingAirline { get; set; }
        public bool IsSendBookingSytem { get; set; }
        public decimal? DisplayFeeAmount { get; set; }
        public string? BookerCode { get; set; }
        public string? VerifySession { get; set; }
        public bool IsCombine { get; set; }
    }
}