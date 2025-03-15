using NNPN.Gateway.Common.Domain.Enums;
using NNPN.Gateway.Common.Domain.Models.Logs;

namespace NNPN.Gateway.Common.Domain.Models.Booking.Response
{
    public class ConfirmBookingSyncResponse
    {
        public int ID { get; set; }
        public string Message { get; set; }
        public string BookingCode { get; set; }
        public string TransactionId { get; set; }

        public BookingStatus BookingStatusId { get; set; }
        public List<BookingLogRequest> Logs { get; set; }
    }
}
