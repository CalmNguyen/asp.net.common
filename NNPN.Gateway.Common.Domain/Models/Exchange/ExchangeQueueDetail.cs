using NNPN.Gateway.Common.Domain.Models.Booking.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Exchange
{
    public class ExchangeQueueDetail
    {
        public int Id { get; set; }
        public string BookingCode { get; set; }
        public string SystemCode { get; set; }
        public string CarrierCode { get; set; }
        public string TransactionId { get; set; }
        public DateTime ExpiredTime { get; set; }
        public int StatusId { get; set; }
        public ChangeFlightRequest JsonParam { get; set; }
    }
}
