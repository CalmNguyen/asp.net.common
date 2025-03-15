using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Framework.Internal.Caching
{
    public static partial class RedisConfig
    {
        public const string ClientCachePrefix = "Redis:ClientCachePrefix";
        public const string ClientAcquiredTimeout = "Redis:ClientAcquiredTimeout";
        public const string ClientHost = "Redis:ClientHost";
        public const string ClientPort = "Redis:ClientPort";
        public const string ClientPassword = "Redis:ClientPassword";
        public const string ClientDBIndex = "Redis:ClientDBIndex";
        public const string ClientExpiresTimeMinute = "Redis:ClientExpiresTimeMinute";
        public const string ClientExpiresTimeDay = "Redis:ClientExpiresTimeDay";
        public const string ClientSyncTimeout = "Redis:ClientSyncTimeout";
        public const string ClientEnable = "Redis:ClientEnable";
    }
}