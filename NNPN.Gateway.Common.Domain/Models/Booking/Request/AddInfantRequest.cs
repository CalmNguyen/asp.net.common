namespace NNPN.Gateway.Common.Domain.Models.Booking
{
    public class AddInfantRequest : SaveBookingReqBase
    {
        public List<AddInfantItem> Infants { get; set; }
        public string? IPAddress { get; set; }
        public string? ticket_number { get; set; }
    }
    public class AddInfantItem
    {
        public string? PersonOrgId { get; set; }
        public string? ParentId { get; set; }
        public int PassengerTypeId { get; set; }
        public int FamilyId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? Birthday { get; set; }
        public string Gender { get; set; }
    }
}
