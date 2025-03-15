using NNPN.Gateway.Common.Domain.Enums;
namespace NNPN.Gateway.Common.Domain.Models.Booking.Request
{
    public class HistoryLogRequest : SaveBookingRequest
    {
        public HistoryActionType ActionTypeId { get; set; } = HistoryActionType.Other;
        public string ActionName { get; set; }
        public string Remark { get; set; }
    }
}
