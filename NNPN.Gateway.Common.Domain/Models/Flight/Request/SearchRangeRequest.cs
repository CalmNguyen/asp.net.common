using NNPN.Gateway.Common.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Flight
{
    public class SearchRangeRequest
    {
        public string SystemCode { get; set; }
        public string TransactionId { get; set; }
        public RangeDateType SearchType { get; set; }
        public int Itinerary { get; set; }
        public List<RangeSegment> Segments { get; set; }
        public int CentralId { get; set; }
    }
}
