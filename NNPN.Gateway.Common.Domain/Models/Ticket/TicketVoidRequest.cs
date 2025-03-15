using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Ticket
{
    public class TicketVoidRequest: SaveBookingReqBase
    {
        public List<TicketVoidItem> Tickets { get; set; }
        public bool IsCancel { get; set; }
        public string IPAddress { get; set; }
    }
}
