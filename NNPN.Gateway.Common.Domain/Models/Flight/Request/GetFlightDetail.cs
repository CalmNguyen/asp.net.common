using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Flight.Request
{
    public class GetFlightDetail : SaveReqBase
    {
        public List<FlightResponse> Flights { get; set; }
    }
}
