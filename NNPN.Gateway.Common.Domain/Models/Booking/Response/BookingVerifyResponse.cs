namespace NNPN.Gateway.Common.Domain.Models.Booking
{
    public class BookingVerifyResponse
    {
        public int ID { get; set; }
        public string Message { get; set; }
        public BookingVerifyData VerifyData { get; set; }
        public object FareRule { get; set; }
        public string SessionVerify { get; set; }
    }
}