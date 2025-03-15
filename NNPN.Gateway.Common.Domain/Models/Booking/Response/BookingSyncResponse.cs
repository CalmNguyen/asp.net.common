using NNPN.Gateway.Common.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Booking
{
    public class BookingSyncResponse
    {
        public int ID { get; set; }
        public string Message { get; set; }
        public string CarrierCode { get; set; }
        public string BookingCode { get; set; }
        public BookingStatus? Status { get; set; }
        public string TransactionId { get; set; }
    }
}
