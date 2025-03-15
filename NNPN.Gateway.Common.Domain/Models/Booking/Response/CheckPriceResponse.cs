using NNPN.Gateway.Common.Domain.Models.FareInfo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Booking
{
    public class CheckPriceResponse
    {
        public string BookingCode { get; set; }
        public string SystemCode { get; set; }
        public string CarrierCode { get; set; }
        public decimal TotalAmount { get; set; }
        public List<FarePricing> FarePricings { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
    }

    
}
