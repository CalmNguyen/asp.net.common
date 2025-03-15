namespace NNPN.Gateway.Common.Domain.Models.Flight
{
    public class SearchRangeDateResponse
    {
        public string Origin { get; set; }
        public string Destination { get; set; }
        public DateTime SelectDate { get; set; }
        public List<ItemRangesDates> RangeDates { get; set; }
        public int SortOrder {  get; set; }
    }
}