namespace NNPN.Gateway.Common.Domain.Models.Balance
{
    public class CreditResponse
    {
        public decimal AvaialableAmount { get; set; }
        public string CarrierCode { get; set; }
    }

    public class CurrencyRateResponse
    {
        public decimal RateValue { get; set; }
    }
}
