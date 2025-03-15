namespace NNPN.Gateway.Common.Domain.Models.Booking.Request
{
    public class BookingPaymentRequest : SaveBookingReqBase
    {
        public int? PartnerId { get; set; }
        public string? IPAddress { get; set; }
        public string? CACode { get; set; }
        public string? Tourcode { get; set; }
        public string? BookerCode { get; set; }

        /// <summary>
        /// Only for Amadeus System
        /// </summary>
        public string? NDCOrderId { get; set; }
        public decimal? TotalAmount { get; set; }
    }
}
