using NNPN.Gateway.Common.Domain.Models.FareRule;

namespace NNPN.Gateway.Common.Domain.Models.Booking.Response
{
    public class BookingFareRuleResponse
    {
        public int ID { get; set; }
        public string Message { get; set; }
        public List<BookingFareRule> MiniRule { get; set; }
    }
}
