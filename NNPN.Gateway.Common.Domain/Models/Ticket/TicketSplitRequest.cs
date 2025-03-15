using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Ticket
{
    public class TicketSplitRequest: SaveBookingReqBase
    {
        public List<TicketSplitPassenger> SplitPassengers { get; set; }
        public int PartnerId { get; set; }
        public string IPAddress { get; set; }
    }
}
