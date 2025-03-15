using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.Flight
{
    public class RangeSegment
    {
        public string Origin { get; set; }
        public string Destination { get; set; }
        public DateTime SelectDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool International { get; set; }
        public List<DateSearchItem> ListDate { get; set; }
        public int SortOrder {  get; set; }
    }
    public class DateSearchItem
    {
        public DateTime DateSearch { get; set; }
    }
}
