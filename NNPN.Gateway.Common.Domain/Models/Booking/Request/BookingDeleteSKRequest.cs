namespace NNPN.Gateway.Common.Domain.Models.Booking.Request
{
    public class BookingDeleteSKRequest : SaveBookingReqBase
    {
        public List<string> ListSK { get; set; }
    }
}
