using NNPN.Gateway.Common.Domain.Models.FareInfo;
using NNPN.Gateway.Common.Domain.Models.Ticket;

namespace NNPN.Gateway.Common.Domain.Models.Booking.Request
{
    public class SaveBookingPaymentRequest: SaveBookingReqBase
    {
        public string TokenKey { get; set; }
        public string PaymentDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public int PartnerId { get; set; }
        public List<TicketDetailModel> TicketDetails { get; set; }
        public List<FareInfoModel> FareInfos { get; set; }
        //public List<BookingCustomer> CustomerFares { get; set; }
    }
}
