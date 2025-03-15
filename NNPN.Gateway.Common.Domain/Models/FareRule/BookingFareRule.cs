namespace NNPN.Gateway.Common.Domain.Models.FareRule
{
    public class BookingFareRule
    {
        public string Origin { get; set; }
        public string Destination { get; set; }
        public DateTime DepartTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public string SystemCode { get; set; }
        public string CarrierCode { get; set; }
        public string FareBasis { get; set; }
        public List<FareRuleItem> Items { get; set; }
    }
}