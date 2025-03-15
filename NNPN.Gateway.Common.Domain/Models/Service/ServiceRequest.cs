using NNPN.Gateway.Common.Domain.Models.FareInfo;
using NNPN.Gateway.Common.Domain.Models.Flight;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Service
{
    public class ServiceRequest : SaveBookingReqBase
    {
        public List<FlightResponse> Flights { get; set; }
    }
}
