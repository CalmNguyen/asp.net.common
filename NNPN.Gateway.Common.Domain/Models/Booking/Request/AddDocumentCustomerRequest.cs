namespace NNPN.Gateway.Common.Domain.Models.Booking.Request
{
    public class AddDocumentCustomerRequest : SaveBookingReqBase
    {
        public bool IsUpdate { get; set; }
        public List<DocumentInfo> DocumentInfos { get; set; }
    }

    public class DocumentInfo
    {
        public string PersonOrgId { get; set; }
        public int DocumentId { get; set; }
        public string DocumentNo { get; set; }
        public int? DocumentType { get; set; }
        public string PlaceCountry { get; set; }
        public string? PlaceCountryFull { get; set; }
        public string? Citizenship { get; set; }
        public string? CitizenshipFull { get; set; }
        public string? ResidenceCountry { get; set; }
        public string? ResidenceCountryFull { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public DateTime? BirthDay { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
    }
}
