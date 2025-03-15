using Newtonsoft.Json;
using NNPN.Gateway.Common.Domain.Commons;

namespace NNPN.Gateway.Common.Domain.Models.Booking
{
    public class BookingCustomer
    {
        public string PersonOrgId { get; set; }
        public string? PersonOrgIdConfirmed { get; set; } //require for qh <= guest_id
        public string? PersonOrgCode { get; set; } //Require in VJ
        public string? CustomerKey { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        [JsonConverter(typeof(DateFormatConverter), "yyyy-MM-dd")]
        public DateTime? BirthDay { get; set; }
        public string Gender { get; set; }
        //public string? Country { get; set; }
        public string? Title { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? AddressFull { get; set; }
        public int PassengerTypeId { get; set; }
        public int? RowNumber { get; set; }

        /// <summary>
        /// Type in passort, include 2 Char
        /// </summary>
        public string? PassportType { get; set; }

        /// <summary>
        /// Passport Code, include 3 Char
        /// </summary>
        public string? PassportCode { get; set; }

        /// <summary>
        /// passport number
        /// </summary>
        public string? Passport { get; set; }

        public string? PassportIssuer { get; set; }
        [JsonConverter(typeof(DateFormatConverter), "yyyy-MM-dd")]
        public DateTime? PassportExpired { get; set; }
        public string? Nationality { get; set; }
        public bool IsContract { get; set; }
        public int? ParentGuestId { get; set; }
        public int? ParentGuestIdConfirmed { get; set; }
        //public int? FamilyId { get; set; }
        public int? SortOrder { get; set; }      
        public string? ParentGuestCode { get; set; } //Require in VJ
        public string? LoyaltyNumber { get; set; }
    }
}