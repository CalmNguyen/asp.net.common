using NNPN.Gateway.Common.Domain.Models.Flight;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.SeatMap
{
    public class SeatMapRequest: SaveBookingReqBase
    {
        public List<FlightResponse> Flights { get; set; }
    }
}
