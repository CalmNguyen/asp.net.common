
using NNPN.Gateway.Common.Domain.Models.Service;

namespace NNPN.Gateway.Common.Domain.Models.Booking
{
    public class BookingSeatModel
    {
        public string? Key { get; set; } //for vj
        public string? SeatSession { get; set; } //for qh
        public string SystemCode { get; set; }
        public string CarrierCode { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string PersonOrgId { get; set; }
        public string? PersonOrgIdConfirmed { get; set; } //require for qh <= guest_id
        public string PassengerKey { get; set; } // Using for VJ
        public int PassengerTypeId { get; set; }
        public DateTime? DepartureDate { get; set; }
        public int FlightId { get; set; }
        public int SegmentId { get; set; }
        public string SegmentCode { get; set; }  // Using for VJ
        public int SeatId { get; set; }
        public string Seat { get; set; }
        public int RowNumber { get; set; }
        public string SeatName { get; set; }
        public decimal Amount {  get; set; }
        public decimal VATAmount {  get; set; }
        public decimal TotalAmount {  get; set; }
        public bool IsSelected { get; set; }
        public ServiceItem? SeatService { get; set; } // service seat for vu
    }
}