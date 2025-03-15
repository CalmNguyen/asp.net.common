using NNPN.Gateway.Common.Domain.Models.Flight;

namespace NNPN.Gateway.Common.Domain.Models.Booking.Request
{
    public class ChangeFlightRequest: SaveBookingReqBase
    {
        public List<BookingFlight>? OldFlight { get; set; }
        public List<FlightResponse> NewFlight { get; set; }
        public string IPAddress { get; set; }
        public string? SessionData { get; set; }
        public string? SessionExChange { get; set; }
        public bool IsConfirm { get; set; }
    }
}
