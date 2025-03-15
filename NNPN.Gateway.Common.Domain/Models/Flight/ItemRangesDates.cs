namespace NNPN.Gateway.Common.Domain.Models.Flight
{
    public class ItemRangesDates
    {
        public int SortOrder { get; set; }
        public DateTime? DateSearch { get; set; }
        public string DateName { get; set; }
        public decimal FareAmount { get; set; }
        public decimal FareIncludeFeeAmount { get; set; }
        public string Carrier { get; set; }
        public string AirLine { get; set; }
        public bool IsActive { get; set; }
        public bool IsSelect { get; set; }
        public List<PriceDataByDateModel> Prices { get; set; }
    }
}