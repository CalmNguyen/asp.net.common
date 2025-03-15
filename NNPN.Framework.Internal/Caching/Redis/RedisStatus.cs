using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Framework.Internal.Caching.Redis
{
    public class RedisStatus
    {
        public bool IsConnected { get; set; }
        public string Status { get; set; }
        public double ResponseTime { get; set; }
    }
    
}
