namespace NNPN.Gateway.Common.Domain.Models.Booking
{
    public class ModifyServiceRequest : SaveBookingReqBase
    {
        public string? SecurityToken { get; set; }
        public int TotalCustomer { get; set; }
        public List<BookingServiceModel> Services { get; set; }
        public List<BookingCustomer>? Customers { get; set; }
        public string? IPAddress { get; set; }
    }
}
