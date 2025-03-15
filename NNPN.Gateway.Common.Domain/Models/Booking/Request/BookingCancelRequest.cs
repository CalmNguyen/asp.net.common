namespace NNPN.Gateway.Common.Domain.Models.Booking.Request
{
    public class BookingCancelRequest: SaveBookingReqBase
    {
        public int SegmentId { get; set; }
        public int BookingStatusId { get; set; }
        public string HistoryLogContent { get; set; }

        /// <summary>
        /// Only for Amadeus System
        /// </summary>
        public string NDCOrderId { get; set; }
    }
}
