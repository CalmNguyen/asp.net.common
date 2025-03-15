namespace NNPN.Gateway.Common.Domain.Models.Booking.Request
{
    public class BookingDeleteOSIRequest : SaveBookingReqBase
    {
        public List<string> OSIIds { get; set; }
    }
}
