namespace NNPN.Gateway.Common.Domain.Models.Booking.Request
{
    public class BookingAddRemarkRequest : SaveBookingReqBase
    {
        public string Remark { get; set; }
        public bool IsPublic { get; set; }
    }
}
