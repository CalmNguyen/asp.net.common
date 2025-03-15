using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models
{
    public class PagingBase
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
