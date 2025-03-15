namespace NNPN.Gateway.Common.Domain.Models.Booking.Response
{
    public class BookingRefundResponse
    {
        public int ID { get; set; }
        public string Message { get; set; }
        public string BookingCode { get; set; }
        public string TransactionId { get; set; }

        public decimal RefundAmount { get; set; }
        public decimal RefundFeeAmount { get; set; }
    }
}
