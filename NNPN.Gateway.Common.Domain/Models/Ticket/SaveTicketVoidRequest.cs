using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Ticket
{
    public class SaveTicketVoidRequest : SaveBookingReqBase
    {
        public List<TicketVoidItem> Tickets { get; set; }
    }

    public class TicketVoidItem
    {
        public string TicketNumber { get; set; }
    }
}