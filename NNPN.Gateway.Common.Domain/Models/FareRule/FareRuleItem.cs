namespace NNPN.Gateway.Common.Domain.Models.FareRule
{
    public class FareRuleItem {
        public int CategoryId { get; set; }
        public string Code { get; set; }
        public List<FareRuleItem> Items { get; set; }
        public string Value { get; set; }
        public string Text { get; set; }
    }
}