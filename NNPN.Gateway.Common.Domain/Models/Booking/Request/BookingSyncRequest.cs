namespace NNPN.Gateway.Common.Domain.Models.Booking.Request
{
    public class BookingSyncRequest : SaveBookingReqBase
    {
        public string? IPAddress { get; set; }
        //public string PartnerId { get; set; }

        /// <summary>
        /// Only for Amadeus System
        /// </summary>
        public string? NDCOrderId { get; set; }

        public ContactInfo? ContactInfo { get; set; }
    }
}