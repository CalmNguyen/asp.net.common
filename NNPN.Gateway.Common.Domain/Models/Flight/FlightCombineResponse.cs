using System.Text.Json.Serialization;

namespace NNPN.Gateway.Common.Domain.Models.Flight
{
    public class FlightCombineResponse
    {
        public int Adult { get; set; }
        public int Child { get; set; }
        public int Infant { get; set; }
        public decimal AdultFareAmount { get; set; }
        public decimal ChildFareAmount { get; set; }
        public decimal InfantFareAmount { get; set; }
        public decimal AdultTaxAmount { get; set; }
        public decimal ChildTaxAmount { get; set; }
        public decimal InfantTaxAmount { get; set; }
        public decimal AdultDisplayFeeAmount { get; set; }
        public decimal ChildDisplayFeeAmount { get; set; }
        public decimal InfantDisplayFeeAmount { get; set; }
        public decimal TotalDisplayFeeAmount { get; set; }
        public decimal TotalAdultFareAmount
        {
            get
            {
                if (Adult > 0)
                    return (AdultFareAmount + AdultTaxAmount) * Adult;
                return 0;
            }
        }

        public decimal TotalChildFareAmount
        {
            get
            {
                if (Child > 0)
                    return (ChildFareAmount + ChildTaxAmount) * Child;
                return 0;
            }
        }

        public decimal TotalInfantFareAmount
        {
            get
            {
                if (Infant > 0)
                    return (InfantFareAmount + InfantTaxAmount) * Infant;
                return 0;
            }
        }

        public decimal TotalFareAmount
        {
            get
            {
                return TotalAdultFareAmount + TotalChildFareAmount + TotalInfantFareAmount;
            }
        }
        public decimal InternationalFee { get; set; }
        public int TotalPax { get; set; }
        public string CurrencyCode { get; set; }
        public int FareDataId { get; set; }
        public string PlatingCarrier { get; set; }
        public DateTime? LastExpiredFare { get; set; }
        public int Itinerary { get; set; }
        [JsonIgnore]
        public int MinDurationSegmentByMinute { get; set; }
        public TagInfo NDCTag { get; set; }
        public List<TagInfo> Tags { get; set; }
        public List<List<FlightResponse>> ListFlights { get; set; }
        /// <summary>
        /// Services item return to client, NOT use for submit data
        /// </summary>
        public List<FlightService> Services { get; set; }
    }

    public class FlightService
    {
        /// <summary>
        /// Start with "C" is CarryOn bag, "W" is Allowance
        /// </summary>
        public string Type { get; set; }
        public string Name { get; set; }
        public int LegId { get; set; }
    }
}