using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Booking
{
    public class BookingPaymentResponse
    {
        public int ID { get; set; }
        public string Message { get; set; }
        public string ErrorMessage { get; set; }
    }
}
