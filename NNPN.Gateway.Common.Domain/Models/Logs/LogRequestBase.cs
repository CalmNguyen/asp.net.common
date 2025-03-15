namespace NNPN.Gateway.Common.Domain.Models.Logs
{
    public class LogRequestBase
    {
        public string TransactionId { get; set; }
        public string RequestData { get; set; }
        public string ResponseData { get; set; }
        public int ResponseCode { get; set; }
        public string Message { get; set; }
        public TimeSpan Duration { get; set; }
    }
}
