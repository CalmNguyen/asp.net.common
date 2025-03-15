namespace NNPN.Gateway.Common.Domain.Models.Booking
{
    public class BookingServiceModel
    {
        public string? ServiceKey { get; set; }
        public string SystemCode { get; set; }
        public string CarrierCode { get; set; }
        public string PersonOrgId { get; set; }
        public string? PersonOrgIdConfirmed { get; set; } //require for qh <= guest_id
        public string? PassengerCode { get; set; } //Using for VJ
        public string? CustomerKey { get; set; } //Using for VJ
        public int FlightId { get; set; }
        public int SegmentId { get; set; }
        public string? SegmentCode { get; set; } //Using for VJ
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public string? CodeType { get; set; }
        public int ServiceId { get; set; }
        public string ServiceName { get; set; }
        public string ServiceCode { get; set; }
        public int CategoryId { get; set; }
        public decimal ServiceAmount { get; set; }
        public decimal ServiceVATAmount { get; set; }
        public decimal ServiceTotalAmount { get; set; }
        public string? CurrencyCode { get; set; }
        public bool Refundable { get; set; }
        public bool Commissionable { get; set; }
        public int ServiceType { get; set; }
        public int PassengerTypeId { get; set; }
        public int BaggageNumber { get; set; }
        public string? ServiceDescription { get; set; }
        public string? ServiceStatusCode { get; set; } // Using Sync VNA
        public string? Key { get; set; } //Using for VJ
        public DateTime? DepartureDate { get; set; } //using for VU
    }
}