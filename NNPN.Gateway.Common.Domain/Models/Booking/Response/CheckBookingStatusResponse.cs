using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Booking.Response
{
    public class CheckBookingStatusResponse
    {
        public bool IsSuccess { get; set; }
        public int ID { get; set; }
        public string Message { get; set; }
        public int StatusId { get; set; }
        public string BookingStatus { get; set; }
    }
}
