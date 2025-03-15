using NNPN.Gateway.Common.Domain.Enums;

namespace NNPN.Gateway.Common.Domain.Models.Booking.Request
{
    public class SaveDocumentCustomerRequestModel : SaveBookingReqBase
    {
        public string TokenKey { get; set; }
        public List<DocumentInfo> DocumentInfos { get; set; }
        public HistoryActionType HistoryLogType { get; set; }
        public string HistoryLogContent { get; set; }
    }
}
