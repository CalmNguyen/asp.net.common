using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Booking
{
    public class CheckPriceChangeBookingResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string SessionData { get; set; }
        public decimal TotalPenatyAmount { get; set; }
        public decimal TotalDifferentAmount { get; set; }
        public List<ExchangeItem> Exchanges { get; set; }
    }

    public class ExchangeItem
    {
        public string TicketNumber { get; set; }
        public string FullName { get; set; }
        public decimal PenatyAmount { get; set; }
        public decimal DifferentAmount { get; set; }
        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }
    }
}
