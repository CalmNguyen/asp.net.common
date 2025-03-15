using NNPN.Gateway.Common.Domain.Enums;

namespace NNPN.Gateway.Common.Domain.Models.Email.Request
{
    public class EmailBookingRequest : SaveBookingReqBase
    {
        public string BookingCode { get; set; }
        public string Email { get; set; }
        public List<string>? ticket_number { get; set; }
        public CarrierCode CarrierCode { get; set; }
    }
}
