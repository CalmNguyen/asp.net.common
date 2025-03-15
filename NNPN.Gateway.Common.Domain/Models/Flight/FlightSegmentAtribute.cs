using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Flight
{
    public class FlightSegmentAtribute
    {
        public int LegIdx { get; set; }
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public string? Cabin { get; set; }
        public string? FareClass { get; set; }
        public string? FareBasis { get; set; }
        public string? FareType { get; set; }
        public List<ServiceInFare>? Services { get; set; }
    }
    public class ServiceInFare
    {
        public int Type {  get; set; }
        public string? Name { get; set; }
    }
}
