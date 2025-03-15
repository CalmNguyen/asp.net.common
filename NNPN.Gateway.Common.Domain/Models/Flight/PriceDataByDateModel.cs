using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Flight
{
    public class PriceDataByDateModel
    {
        public DateTime DateSearch { get; set; }
        public decimal FareAmount { get; set; }
        public decimal FareIncludeFeeAmount { get; set; }
        public string Carrier { get; set; }
        public string AirLine { get; set; }
    }
}
