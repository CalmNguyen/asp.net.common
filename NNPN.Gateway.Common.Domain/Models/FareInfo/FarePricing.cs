using NNPN.Gateway.Common.Domain.Models.Flight;

namespace NNPN.Gateway.Common.Domain.Models.FareInfo
{
    public class FarePricing
    {
        public string? TrackId { get; set; }
        public string? SystemCode { get; set; }
        public string? CarrierCode { get; set; }
        public string FlightId { get; set; }
        public string? SegmentId { get; set; }
        public int FareId { get; set; }
        public string FareClass { get; set; }
        public string FareBasis { get; set; }
        public int PassengerTypeId { get; set; }
        public int SeatsRequired { get; set; }
        public decimal FareBaseAmount { get; set; }
        public decimal FareTotalAmount { get; set; }
        public decimal CommissionAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal SurChargeAmount { get; set; }
        public decimal FareDisplayAmount { get; set; }
        public decimal FareSumAmount { get; set; }
        public string? SeatAvalible { get; set; }
        public decimal VATAmount { get; set; }
        public decimal DisplayFeeAmount { get; set; }
        public decimal TotalDisplayFeeAmount { get; set; }
        public decimal AirportFeeAmount { get; set; }
        public decimal InternationalFeeAmount { get; set; }

        public int SortOrder { get; set; }
        public string FareType { get; set; }
        public string? Currency { get; set; }
        public string? Cabin { get; set; }
        public string? CabinCode { get; set; }
        public List<FarePricing>? FarePricings { get; set; }
        public List<FlightSegmentAtribute>? LegAttribute { get; set; }
        public ConditionOption? ConditionOptions { get; set; }
    }
    public class ConditionOption
    {
        public bool ForceIssueTicket { get; set; }
        public decimal? CommissionFromCarrier { get; set; }
    }
}
