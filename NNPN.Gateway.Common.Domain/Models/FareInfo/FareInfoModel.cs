using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.FareInfo
{
    public class FareInfoModel
    {
        public string CarrierCode { get; set; }
        public string FlightId { get; set; }
        public string SegmentId { get; set; }
        public int FareId { get; set; }
        public string FareClass { get; set; }
        public string FareBasis { get; set; }
        public string FareType { get; set; }
        public int PassengerTypeId { get; set; }
        public int SeatsRequired { get; set; }
        public decimal FareBaseAmount { get; set; }
        public decimal CommissionAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal SurChargeAmount { get; set; }
        public decimal VATAmount { get; set; }
        public decimal AirportFeesAmount { get; set; }
        public decimal FareTotalAmount { get; set; }
        public string Currency { get; set; }
        public decimal InternationalFee { get; set; }
    }
}
