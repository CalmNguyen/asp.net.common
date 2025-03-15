namespace NNPN.Gateway.Common.Domain.Models.Booking.Request
{
    public class UpdateMembershipRequest : SaveBookingReqBase
    {
        public List<CustomerMemberShip> Customers { get; set; }
    }
    public class CustomerMemberShip
    {
        public int PersonOrgId { get; set; }
        public string MembershipId { get; set; }
        public string Membership { get; set; }
    }
}
