using System.Runtime.CompilerServices;

namespace NNPN.Gateway.Common.Domain.Models.Booking.Request
{
    public class UpdateCustomerRequest : SaveBookingReqBase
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
        public string TicketNumber { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string PassportNumer { get; set; }
        public DateTime? PassportExpireDate { get; set; }
        public string PassportCountryCode { get; set; }
        public string PassportIssueCity { get; set; }
        public DateTime? PassportIssueDate { get; set; }
    }

    public class UpdateCustomerNameRequest : UpdateCustomerRequest
    {
    }
    public class ChangeCustomerInfoRequest : SaveBookingReqBase
    {
        public string PersonOrgId { get; set; }
        public int FamilyId { get; set; }
        public DateTime? Birthday { get; set; }
        public string Gender { get; set; }
        public int PassengerTypeId { get; set; }
        public string? IPAddress { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
    }
    public class CheckPricePassengerRequest : SaveBookingReqBase
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PersonOrgId { get; set; }
        public int PassengerTypeId { get; set; }
    }
}
