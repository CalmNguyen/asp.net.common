using NNPN.Gateway.Common.Domain.Models.Service;

namespace NNPN.Gateway.Common.Domain.Models.Booking
{
    public class BookingModifySeatModel
    {
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public int FlightId { get; set; }
        public int SegmentId { get; set; }
        public string? CustomerKey { get; set; }
        public int SeatId { get; set; }
        public string? Seat { get; set; }
        public string? SeatName { get; set; }
        public string? SeatCode { get; set; }
        public int RowNumber { get; set; }
        public string? OldSeat { get; set; }
        public string? OldSeatName { get; set; }
        public string? OldRowNumber { get; set; }
        public bool IsSelected { get; set; }
        public string PersonOrgId { get; set; }
        public decimal Amount { get; set; }
        public int PassengerTypeId { get; set; }
        public string? Key { get; set; } //require for vj
        public ServiceItem? SeatService { get; set; }
    }
}
