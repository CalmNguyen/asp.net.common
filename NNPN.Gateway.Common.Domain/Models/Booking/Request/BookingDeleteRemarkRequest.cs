namespace NNPN.Gateway.Common.Domain.Models.Booking.Request
{
    public class BookingDeleteRemarkRequest : SaveBookingReqBase
    {
        public List<string> RemarkIds { get; set; }
    }
}
