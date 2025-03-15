namespace NNPN.Gateway.Common.Domain.Models.FareInfo
{
    public class FareRuleRequest : SaveBookingReqBase
    {
        public string SystemCode { get; set; }
        public string? FareClass { get; set; }
        public string AirlineCode { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string? TransactionId { get; set; }
    }
}
