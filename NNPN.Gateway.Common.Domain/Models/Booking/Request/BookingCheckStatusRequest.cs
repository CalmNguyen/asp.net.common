namespace NNPN.Gateway.Common.Domain.Models.Booking.Request
{
    public class BookingCheckStatusRequest : SaveBookingReqBase
    {
        /// <summary>
        /// Only for Amadeus System
        /// </summary>
        public string? BookingCodeNDC { get; set; }
    }
}