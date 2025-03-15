namespace NNPN.Gateway.Common.Domain.Models.Booking.Request
{
    public class BookingAddSKRequest : SaveBookingReqBase
    {
        public List<ItemSKRequest> ListSK { get; set; }
    }
    public class ItemSKRequest
    {
        public string PersonOrgId { get; set; }
        public string NoteSK { get; set; }
        public string Type { get; set; }
    }
}
