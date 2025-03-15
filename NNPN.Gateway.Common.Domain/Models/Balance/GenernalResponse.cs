namespace NNPN.Gateway.Common.Domain.Models.Balance
{
    public class GenernalResponse
    {
        public string ResultCode { get; set; }
        public CreditResponse Balance { get; set; }
        public CurrencyRateResponse RateAmount { get; set; }
    }
}
