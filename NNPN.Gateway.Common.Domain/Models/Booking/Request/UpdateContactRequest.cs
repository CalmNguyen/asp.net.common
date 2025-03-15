namespace NNPN.Gateway.Common.Domain.Models.Booking.Request
{
    public class UpdateContactRequest : SaveBookingReqBase
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }
}
