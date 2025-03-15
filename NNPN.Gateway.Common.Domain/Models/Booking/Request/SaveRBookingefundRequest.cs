using NNPN.Gateway.Common.Domain.Enums;

namespace NNPN.Gateway.Common.Domain.Models.Booking
{
    public class SaveBookingRefundRequest : SaveBookingReqBase
    {
        public string TokenKey { get; set; }
        public decimal RefundAmount { get; set; }
        public decimal RefundFeeAmount { get; set; }
        public BookingFeeType BookingFeeType { get; set; } = BookingFeeType.RefundFee;
        public BookingStatus BookingStatusId { get; set; }
    }
}
