using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Order
{
    public class SaveOrderRequest : SaveReqBase
    {
        public string TransactionId { get; set; }
        public string NNPNCode { get; set; }
        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public string ContactEmail { get; set; }
        public string ContactAddress { get; set; }
        public int ItineraryId { get; set; }
        public decimal TotalAmount { get; set; }
        public string Note { get; set; }
        public int PartnerId { get; set; }
        public bool IsSendEmailCarrier { get; set; }
        public bool IsSendEmailSystem { get; set; }
        public List<BookingItem> Bookings { get; set; }
    }

    public class BookingItem
    {
        public int BookingId { get; set; }
    }
}