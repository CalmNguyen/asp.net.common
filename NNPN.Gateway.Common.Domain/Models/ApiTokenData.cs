using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models
{
    public class ApiTokenData
    {
        public string Token { get; set; }
        public DateTime? Expired { get; set; }
    }
}
