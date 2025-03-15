namespace NNPN.Gateway.Common.Domain.Models.Booking
{
    public class ModifySeatRequest : SaveBookingReqBase
    {
        public string? SecurityToken { get; set; }
        public List<BookingServiceModel>? Services { get; set; }
        public List<BookingModifySeatModel> Seats { get; set; }
        public string? IPAddress { get; set; }
    }
}
