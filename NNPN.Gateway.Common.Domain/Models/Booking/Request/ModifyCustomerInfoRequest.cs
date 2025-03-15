namespace NNPN.Gateway.Common.Domain.Models.Booking.Request
{
    //  Move from UpdateCustomerRequest
    public class ModifyCustomerInfoRequest : SaveBookingReqBase
    {
        public string PersonOrgId { get; set; }
        public int FamilyId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? Birthday { get; set; }
        public string Gender { get; set; }
        public int PassengerTypeId { get; set; }
        public string LoyaltyNumber { get; set; }
        public string IPAddress { get; set; }
        public string ticket_number { get; set; }
    }
}
