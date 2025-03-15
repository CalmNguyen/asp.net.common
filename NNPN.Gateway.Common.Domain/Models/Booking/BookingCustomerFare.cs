namespace NNPN.Gateway.Common.Domain.Models.Booking
{
    public class BookingCustomerFareModel
    {
        public string FullName { get; set; }
        public decimal FareAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal AirportFeeAmount { get; set; }
        public decimal VAT { get; set; }
        public decimal InternationalFee { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal NNPNCommissionAmount { get; set; }
        public int SortOrder { get; set; }
        public string PersonOrgId { get; set; }
        public int PassengerTypeId { get; set; }
        public string PassengerOrgKey { get; set; }
        public List<BookingServiceModel> BookingServices { get; set; }
    }
}
