using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models.FareInfo
{
    public class FareCodeItem
    {
        public string FareCode { get; set; }
        public string FareType { get; set; }
        public string CabinId { get; set; }
        public int SortOrder { get; set; }
    }
}
