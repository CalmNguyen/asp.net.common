using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Flight
{
    public class FlightSearchResponse
    {
        public string Destination { get; set; }
        public string DestinationCityName { get; set; }
        public string DestinationCityNameEn { get; set; }
        public string Origin { get; set; }
        public string OriginCityName { get; set; }
        public string OriginCityNameEn { get; set; }
        public DateTime FlightDate { get; set; }
        public string FlightDateName { get; set; }
        public int TotalSeatRequest { get; set; }
        public string CabinName { get; set; }
        public List<FlightResponse> Flights { get; set; }
    }
}
