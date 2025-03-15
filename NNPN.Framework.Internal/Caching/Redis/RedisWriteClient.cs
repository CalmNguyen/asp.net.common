using Newtonsoft.Json;
using NNPN.Framework.Helpers;

//using NNPN.Framework.Network;
using StackExchange.Redis;

namespace NNPN.Framework.Internal.Caching.Redis
{
    public class RedisWriteClient
    {
        private static readonly double AcquiredTimeout = double.Parse(AppHelpers.GetAppSetting(RedisConfig.ClientAcquiredTimeout) ?? "10");
        private static readonly string RedisWriteClientHostAddress = AppHelpers.GetAppSetting(RedisConfig.ClientHost);
        private static readonly int RedisWriteClientHostPort = Convert.ToInt32(AppHelpers.GetAppSetting(RedisConfig.ClientPort));
        private static readonly string RedisWriteClientPassword = AppHelpers.GetAppSetting(RedisConfig.ClientPassword);
        private static readonly int RedisWriteClientDBIndex = Convert.ToInt32(AppHelpers.GetAppSetting(RedisConfig.ClientDBIndex));
        private static readonly long RedisClientExpiresTimeMinute = Convert.ToInt64(AppHelpers.GetAppSetting(RedisConfig.ClientExpiresTimeMinute));  // minutes
        private static readonly long RedisClientExpiresTimeDay = Convert.ToInt64(AppHelpers.GetAppSetting(RedisConfig.ClientExpiresTimeDay));  // 1 day
        private static readonly int RedisClientSyncTimeout = Convert.ToInt32(AppHelpers.GetAppSetting(RedisConfig.ClientSyncTimeout));  // 20s

        private static SocketManager _socketManager;
        private ConnectionMultiplexer _connection;
        private static volatile RedisWriteClient _instance;

        public static readonly object SyncLock = new object();
        public static readonly object SyncConnectionLock = new object();
        public static readonly object LogSetConnection = new object();
        public static readonly object LogDeleteConnection = new object();

        public static RedisWriteClient Current
        {
            get
            {
                if (_instance == null)
                {
                    lock (SyncLock)
                    {
                        if (_instance == null)
                        {
                            _instance = new RedisWriteClient();
                        }
                    }
                }

                return _instance;
            }
        }

        public RedisWriteClient()
        {
            _socketManager = new SocketManager(GetType().Name);
            _connection = GetNewConnection();
        }

        private static ConnectionMultiplexer GetNewConnection()
        {
            var config = ConfigurationOptions.Parse(RedisWriteClientHostAddress + ":" + RedisWriteClientHostPort);
            config.KeepAlive = 5;
            config.SyncTimeout = RedisClientSyncTimeout;
            config.AbortOnConnectFail = false;
            config.AllowAdmin = true;
            config.ConnectTimeout = RedisClientSyncTimeout;
            config.ConnectRetry = 2;
            config.SocketManager = _socketManager;
            config.Ssl = false;
            config.Password = RedisWriteClientPassword;

            var connection = ConnectionMultiplexer.ConnectAsync(config);
            var muxer = connection.Result;
            return muxer;
        }

        public ConnectionMultiplexer GetConnection
        {
            get
            {
                lock (SyncConnectionLock)
                {
                    if (_connection == null)
                        _connection = GetNewConnection();
                    if (!_connection.IsConnected)
                        _connection = GetNewConnection();

                    if (_connection.IsConnected)
                        return _connection;
                    return _connection;
                }
            }
        }

        public static IDatabase CurrentConnection
        {
            get
            {
                var connection = RedisWriteClient.Current.GetConnection.GetDatabase(RedisWriteClientDBIndex);
                return connection;
            }
        }

        public static void DeleteKeys(int dbid, string _pattern)
        {
            var server = RedisWriteClient.Current.GetConnection.GetServer(RedisWriteClientHostAddress + ":" + RedisWriteClientHostPort);
            var redisClient = RedisWriteClient.CurrentConnection;
            lock (LogDeleteConnection)
            {
                var listKey = server.Keys(dbid, _pattern);
                var redisKeys = listKey as RedisKey[] ?? listKey.ToArray();
                if (listKey != null && redisKeys.Any())
                {
                    foreach (var key in redisKeys)
                    {
                        redisClient.KeyDelete(key);
                    }
                }
            }
        }

        public static bool SetKeyAsBytes(string key, byte[] value, TimeSpan expire = default(TimeSpan))
        {
            if (!PingRedis)
            {
                return false;
            }

            var redisClient = RedisWriteClient.CurrentConnection;
            lock (LogSetConnection)
            {
                expire = expire.Equals(default(TimeSpan)) ? TimeSpan.FromMinutes(RedisWriteClient.RedisClientExpiresTimeMinute) : expire;
                return redisClient.StringSet(key, value, expire);
            }
        }

        public static bool SetKeyAsStrings(string key, string value, TimeSpan expire = default(TimeSpan))
        {
            if (!PingRedis)
            {
                return false;
            }

            var redisClient = RedisWriteClient.CurrentConnection;
            lock (LogSetConnection)
            {
                expire = expire.Equals(default(TimeSpan)) ? TimeSpan.FromMinutes(RedisWriteClient.RedisClientExpiresTimeMinute) : expire;
                return redisClient.StringSet(key, value, expire);
            }
        }

        public static bool SetKeyAsBytesDay(string key, byte[] value, int day = 0)
        {
            if (!PingRedis)
            {
                return false;
            }

            var redisClient = RedisWriteClient.CurrentConnection;
            lock (LogSetConnection)
            {
                TimeSpan expire = day > 0 ? TimeSpan.FromDays(day) : TimeSpan.FromDays(RedisWriteClient.RedisClientExpiresTimeDay);
                return redisClient.StringSet(key, value, expire);
            }
        }

        public static bool SetKeyAsStringsDay(string key, byte[] value, int day = 0)
        {
            if (!PingRedis)
            {
                return false;
            }

            var redisClient = RedisWriteClient.CurrentConnection;
            lock (LogSetConnection)
            {
                TimeSpan expire = day > 0 ? TimeSpan.FromDays(day) : TimeSpan.FromDays(RedisWriteClient.RedisClientExpiresTimeDay);
                return redisClient.StringSet(key, value, expire);
            }
        }

        public static bool SetKeyAsBytes(string key, byte[] value, int dbIndex, TimeSpan expire = default(TimeSpan))
        {
            if (!PingRedis)
            {
                return false;
            }

            var redisClient = RedisWriteClient.CurrentConnectionDb(dbIndex);
            lock (LogSetConnection)
            {
                expire = expire.Equals(default(TimeSpan)) ? TimeSpan.FromMinutes(RedisWriteClient.RedisClientExpiresTimeMinute) : expire;
                return redisClient.StringSet(key, value, expire);
            }
        }

        public static bool SetKeyAsStrings(string key, string value, int dbIndex, TimeSpan expire = default(TimeSpan))
        {
            if (!PingRedis)
            {
                return false;
            }

            var redisClient = RedisWriteClient.CurrentConnectionDb(dbIndex);
            lock (LogSetConnection)
            {
                expire = expire.Equals(default(TimeSpan)) ? TimeSpan.FromMinutes(RedisWriteClient.RedisClientExpiresTimeMinute) : expire;
                return redisClient.StringSet(key, value, expire);
            }
        }

        public static IDatabase CurrentConnectionDb(int dbIndex)
        {
            var connection = RedisWriteClient.Current.GetConnection.GetDatabase(dbIndex);
            return connection;
        }

        public static bool DeleteKeyExpires(string key)
        {
            if (!PingRedis)
            {
                return false;
            }

            var redisClient = RedisWriteClient.CurrentConnection;
            lock (LogSetConnection)
            {
                return redisClient.StringSet(key, new RedisValue(), TimeSpan.FromMilliseconds(1));
            }
        }

        public static void DeleteKey(int dbid, string key)
        {
            if (PingRedis)
            {
                var redisClient = RedisWriteClient.Current.GetConnection;
                lock (LogDeleteConnection)
                {
                    redisClient.GetDatabase(dbid).KeyDelete(key);
                }
            }
        }

        public static bool DeleteKey(string key)
        {
            if (!PingRedis)
            {
                return false;
            }

            //var redisClient = RedisWriteClient.Current.GetConnection.GetDatabase(RedisWriteClientDBIndex);
            var redisClient = RedisWriteClient.CurrentConnection;
            lock (LogDeleteConnection)
            {
                //RedisWriteClient.Current.GetConnection.GetDatabase(RedisWriteClientDBIndex).KeyDelete(key);
                var value = redisClient.KeyDelete(key);
                return value;
            }
        }

        public static List<RedisKeyModel> GetKeys(string pattern)
        {
            var redisClient = RedisWriteClient.Current.GetConnection.GetServer(RedisWriteClientHostAddress, RedisWriteClientHostPort);
            return redisClient.Keys(RedisWriteClientDBIndex, pattern).Select(m => new RedisKeyModel() { Key = m.ToString() }).ToList();
        }

        public static bool PingRedis
        {
            get
            {
                int totalFail = 0;
                bool isConnected = PingHelpers.PingHost(RedisWriteClientHostAddress, RedisWriteClientHostPort);

                if (!isConnected)
                {
                    totalFail++;

                    if (totalFail == 10)
                    {
                        //EmailHelpers.SendEmailNotify(" mất kết nối với Server Redis", "Mất kết nối với Server Redis vào lúc: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                        totalFail = 0;
                    }
                }

                return isConnected;
            }
        }

        public static long SetKeyIncrement(string key, long value, TimeSpan expire = default(TimeSpan))
        {
            if (!PingRedis)
            {
                return 0;
            }

            var redisClient = RedisWriteClient.CurrentConnection;
            lock (LogSetConnection)
            {
                expire = expire.Equals(default(TimeSpan)) ? TimeSpan.FromMinutes(RedisWriteClient.RedisClientExpiresTimeMinute) : expire;
                var result = redisClient.StringIncrement(key, value);
                if (expire != default(TimeSpan))
                    redisClient.KeyExpireAsync(key, expire);              
                return result;
            }
        }
        /// <summary>
        /// Push 1 list Data vao redis HashSet -- Update cac hashKey neu da ton tai -- Add cac hashKey moi neu chua co
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="RedisKey"></param>
        /// <param name="value"></param>
        /// <param name="paramKey"></param>
        /// <param name="dbIndex"></param>
        /// <param name="expire"></param>
        /// <returns>true/false</returns>
        public static bool SetKeyHashSet_List<T>(string redisKey, List<T> value, string paramKey, int dbIndex, TimeSpan expire)
        {
            // TODO nen han che value truyen vao -- chi add nhung field can thiet
            if (!PingRedis)
            {
                return false;
            }

            var redisClient = RedisWriteClient.CurrentConnectionDb(dbIndex);
            lock (LogSetConnection)
            {
                try
                {
                    List<HashEntry> hashData = new List<HashEntry>();
                    value.ForEach(x =>
                    {
                        var hashKey = x.GetType().GetProperty(paramKey).GetValue(x).ToString();
                        hashData.Add(new HashEntry(new RedisValue(hashKey), new RedisValue(JsonConvert.SerializeObject(x))));
                    });

                    
                    redisClient.HashSet(redisKey, hashData.ToArray());
                    if (expire != default(TimeSpan))
                        redisClient.KeyExpireAsync(redisKey, expire);
                    return true;
                }
                catch (Exception ex) { return false; }
            }
        }
        /// <summary>
        /// Push 1 Data vao redis HashSet -- Update hashKey neu da ton tai -- Add hashKey neu chua co
        /// </summary>
        /// <param name="RedisKey"></param>
        /// <param name="hashKey"></param>
        /// <param name="value"></param>
        /// <param name="dbIndex"></param>
        /// <param name="expire"></param>
        /// <returns>true/false</returns>
        public static bool SetKeyHashSet_Single(string redisKey, string hashKey, string value, int dbIndex, TimeSpan expire)
        {
            // TODO nen han che value truyen vao -- chi add nhung field can thiet
            if (!PingRedis)
            {
                return false;
            }

            var redisClient = RedisWriteClient.CurrentConnectionDb(dbIndex);
            lock (LogSetConnection)
            {
                try
                {
                    redisClient.HashSet(redisKey, hashKey, value);
                    if (expire != default(TimeSpan))
                        redisClient.KeyExpireAsync(redisKey, expire);
                    return true;
                }
                catch (Exception ex) { return false; }
            }
        }

        public static bool DeletetKeyHashSet_Single(string redisKey, string hashKey)
        {
            // TODO nen han che value truyen vao -- chi add nhung field can thiet
            if (!PingRedis)
            {
                return false;
            }

            var redisClient = RedisWriteClient.CurrentConnection;
            lock (LogSetConnection)
            {
                try
                {
                    return redisClient.HashDelete(redisKey, hashKey);
                }
                catch (Exception ex) { return false; }
            }
        }
    }
}