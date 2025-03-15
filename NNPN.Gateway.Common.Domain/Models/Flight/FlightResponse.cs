using NNPN.Gateway.Common.Domain.Enums;
using NNPN.Gateway.Common.Domain.Models.FareInfo;

namespace NNPN.Gateway.Common.Domain.Models.Flight
{
    public class FlightResponse
    {
        public string? FareClass { get; set; }
        public string? FlightData { get; set; }
        public string? SessionData { get; set; }
        public int FlightId { get; set; }
        public int? SegmentId { get; set; }
        public int DataOptionId { get; set; }
        public string? SystemCode { get; set; }
        public string CarrierCode { get; set; }
        public string? MarketingCode { get; set; }
        public string? OperatingCode { get; set; }
        public string Origin { get; set; }
        public string OriginName { get; set; }
        public string? OriginNameEn { get; set; }
        public string OriginCityName { get; set; }
        public string? OriginCityNameEn { get; set; }
        public string Destination { get; set; }
        public string DestinationName { get; set; }
        public string? DestinationNameEn { get; set; }
        public string DestinationCityName { get; set; }
        public string? DestinationCityNameEn { get; set; }
        public DateTime DepartureDate { get; set; }
        public DateTime ArrivalDate { get; set; }
        public int DurationByMinute { get; set; }
        public string? Duration { get; set; }
        public int LegCount { get; set; }
        public int Stops { get; set; }
        public string? FlightNumber { get; set; } // not require for VJ
        public string? FlightNumCode { get; set; }
        public string? AircraftDescription { get; set; }
        public string? AircraftType { get; set; }
        public string? FareBasis { get; set; }
        //public string TokenKey { get; set; }
        public List<FarePricing>? FareOption { get; set; }
        public FarePricing? FlightFare { get; set; }
        public List<FlightSegment>? Segments { get; set; }
        public decimal SumTotalAmount { get; set; }
        //public string AgencyCode { get; set; }
        public string? FlightStatus { get; set; }
        public string? PromoCode { get; set; }
        public decimal DisplayFeeAmount { get; set; }
        public string? TrackingId { get; set; }
        public NDCInfo? NDCInfo { get; set; }
        public List<TagInfo>? Tags { get; set; }
        /// <summary>
        /// Services item return to client, NOT use for submit data
        /// </summary>
        public List<FlightService>? Services { get; set; }
        public decimal ExchangeRate { get; set; }
        public string? VerifySession { get; set; }
    }

    public class TagInfo
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public TagType Type { get; set; }
        public DateTime? ExpireTime { get; set; }
    }

    public class OfferData
    {
        public string ShoppingResponseID { get; set; }
        public List<string> ShoppingOfferItemID { get; set; }
        public string ShoppingOwnerCode { get; set; }
        public string ShoppingOfferID { get; set; }
        public DateTime? OTL { get; set; }
        public DateTime? TTL { get; set; }
    }

    public class NDCInfo
    {
        public DateTime ExpireTime { get; set; }
        public OfferData OfferData { get; set; }
    }
}