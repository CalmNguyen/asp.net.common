using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Framework.Internal.Caching
{
    [Serializable]
    public class RedisKeyModel
    {
        public string Key { get; set; }
    }

    [Serializable]
    public class RedisRemoveKeysModel
    {
        public string IP { get; set; }

        public int DB { get; set; }

        public string[] RedisKeyList { get; set; }

        public string RedisPass { get; set; }

        public bool IsServerDefault { get; set; }
    }
}
