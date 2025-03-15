using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Exchange
{
    public class ChangeStatusExchangeQueue : SaveBookingReqBase
    {
        public int StatusId { get; set; }
    }
}
