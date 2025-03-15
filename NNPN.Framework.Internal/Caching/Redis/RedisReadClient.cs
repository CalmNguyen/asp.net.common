using NNPN.Framework.Helpers;
using NNPN.Framework.Logging;
using StackExchange.Redis;
using System.Diagnostics;

namespace NNPN.Framework.Internal.Caching.Redis
{
    public sealed class RedisReadClient
    {
        private static readonly string RedisReadClientHostAddress = AppHelpers.GetAppSetting(RedisConfig.ClientHost);
        private static readonly int RedisReadClientHostPort = Convert.ToInt32(AppHelpers.GetAppSetting(RedisConfig.ClientPort));
        private static readonly string RedisReadClientPassword = AppHelpers.GetAppSetting(RedisConfig.ClientPassword);
        private static readonly int RedisReadClientDBIndex = Convert.ToInt32(AppHelpers.GetAppSetting(RedisConfig.ClientDBIndex));
        //private static readonly int RedisReadClientDBLuaIndex = Convert.ToInt32(AppHelpers.GetAppSetting(RedisConfig.ClientDBLuaIndex));
        public static readonly long RedisReadClientExpiresTimeMinute = Convert.ToInt64(AppHelpers.GetAppSetting(RedisConfig.ClientExpiresTimeMinute));  // minutes
        public static readonly long RedisReadClientExpiresTimeDay = Convert.ToInt64(AppHelpers.GetAppSetting(RedisConfig.ClientExpiresTimeDay));  // day
        private static readonly int RedisClientSyncTimeout = Convert.ToInt32(AppHelpers.GetAppSetting(RedisConfig.ClientSyncTimeout));  // 20s

        private static readonly object SyncLock = new object();
        private static readonly object SyncConnectionLock = new object();

        private static volatile RedisReadClient _instance;
        private static SocketManager _socketManager;
        private ConnectionMultiplexer connectionRedis;

        public RedisReadClient()
        {
            _socketManager = new SocketManager(GetType().Name);
            connectionRedis = GetNewConnection();
        }

        public static RedisReadClient Current
        {
            get
            {
                if (_instance == null)
                {
                    lock (SyncLock)
                    {
                        if (_instance == null)
                        {
                            _instance = new RedisReadClient();
                        }
                    }
                }

                return _instance;
            }
        }

        public ConnectionMultiplexer GetConnection
        {
            get
            {
                lock (SyncConnectionLock)
                {
                    if (connectionRedis == null)
                        connectionRedis = GetNewConnection();
                    if (!connectionRedis.IsConnected)
                        connectionRedis = GetNewConnection();

                    if (connectionRedis.IsConnected)
                        return connectionRedis;
                    return connectionRedis;
                }
            }
        }

        public static IDatabase CurrentConnection
        {
            get
            {
                var connection = RedisReadClient.Current.GetConnection.GetDatabase(RedisReadClientDBIndex);
                return connection;
            }
        }

        //public static IDatabase CurrentConnectionLua
        //{
        //    get
        //    {
        //        var connection = RedisReadClient.Current.GetConnection.GetDatabase(RedisReadClientDBLuaIndex);
        //        return connection;
        //    }
        //}

        private static ConnectionMultiplexer GetNewConnection()
        {
            try
            {
                var config = ConfigurationOptions.Parse(RedisReadClientHostAddress + ":" + RedisReadClientHostPort);
                config.KeepAlive = 5;
                config.SyncTimeout = RedisClientSyncTimeout;
                config.AbortOnConnectFail = false;
                config.AllowAdmin = true;
                config.ConnectTimeout = RedisClientSyncTimeout;
                config.ConnectRetry = 2;
                config.SocketManager = _socketManager;
                config.Ssl = false;
                config.Password = RedisReadClientPassword;

                var connection = ConnectionMultiplexer.ConnectAsync(config);
                var muxer = connection.Result;
                return muxer;
            }
            catch (Exception ex)
            {
                string errorMessage = "Không thể kết nối với Redis \r\n" + ex.Source;
                CommonLogger.WriteLog(new Exception(errorMessage, ex), SystemLogSource.ApiListener);
                return null;
            }
        }

        public static object LogGetConnection = new object();

        public static byte[] GetKeyAsBytes(string key)
        {
            if (!PingRedis)
            {
                return null;
            }

            var redisClient = RedisReadClient.CurrentConnection;

            lock (LogGetConnection)
            {
                return redisClient.StringGet(key);
            }
        }

        public static byte[] GetKeyAsBytes(string key, int dbIndex)
        {
            if (!PingRedis)
            {
                return null;
            }

            var redisClient = RedisReadClient.CurrentConnectionDb(dbIndex);

            lock (LogGetConnection)
            {
                return redisClient.StringGet(key);
            }
        }
        public static string GetKeyAsStrings(string key)
        {
            if (!PingRedis)
            {
                return null;
            }

            var redisClient = RedisReadClient.CurrentConnection;

            lock (LogGetConnection)
            {
                return redisClient.StringGet(key);
            }
        }
        public static string GetKeyAsStrings(string key, int dbIndex)
        {
            if (!PingRedis)
            {
                return null;
            }

            var redisClient = RedisReadClient.CurrentConnectionDb(dbIndex);

            lock (LogGetConnection)
            {
                return redisClient.StringGet(key);
            }
        }
        /// <summary>
        /// Get tat ca cac Data co trong HashSet theo redisKey
        /// </summary>
        /// <param name="redisKey"></param>
        /// <param name="dbIndex"></param>
        /// <returns>List string data</returns>
        public static List<string>? GetHashSet_All(string redisKey, int dbIndex = 9)
        {
            if (!PingRedis)
            {
                return null;
            }

            var redisClient = RedisReadClient.CurrentConnectionDb(dbIndex);
            return redisClient.HashValues(redisKey).Select(x => (string)x).ToList();
        }
        /// <summary>
        /// Get 1 Data co trong HashSet theo redisKey va hashKey
        /// </summary>
        /// <param name="RedisKey"></param>
        /// <param name="hashKey"></param>
        /// <param name="dbIndex"></param>
        /// <returns>string data</returns>
        public static string? GetHashSet_Single(string redisKey, string hashKey, int dbIndex = 9)
        {
            if (!PingRedis)
            {
                return null;
            }

            var redisClient = RedisReadClient.CurrentConnectionDb(dbIndex);
            return redisClient.HashGet(redisKey, hashKey);
        }

        public static IDatabase CurrentConnectionDb(int dbIndex)
        {
            var connection = RedisReadClient.Current.GetConnection.GetDatabase(dbIndex);
            return connection;
        }

        public static bool PingRedis
        {
            get
            {
                int totalFail = 0;
                bool isConnected = PingHelpers.PingHost(RedisReadClientHostAddress, RedisReadClientHostPort);

                if (!isConnected)
                {
                    totalFail++;

                    //if (totalFail == 10)
                    //{
                    //    var emailReciever = AppHelpers.GetAppSetting("COMB.EmailSystemManager");
                    //    var emailFromName = AppHelpers.GetAppSetting("COMB.EmailFromName");
                    //    EmailHelpers.SendEmailNotify(" mất kết nối với Server Redis", "Mất kết nối với Server Redis vào lúc: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), emailFromName, emailReciever);
                    //    totalFail = 0;
                    //}
                }

                return isConnected;
            }
        }

        public static RedisStatus GetStatus
        {
            get
            {
                RedisStatus status = new RedisStatus();
                try
                {
                    Stopwatch stopwatch = Stopwatch.StartNew();
                    status.IsConnected = RedisWriteClient.Current.GetConnection.IsConnected;
                    status.Status = RedisWriteClient.Current.GetConnection.GetStatus();
                    stopwatch.Stop();
                    status.ResponseTime = stopwatch.Elapsed.TotalMilliseconds;
                }
                catch (Exception exception)
                {
                    InvokeLogging.WriteLog(exception);
                    status.IsConnected = false;
                    status.Status = exception.Message + exception.StackTrace;
                }
                return status;
            }
        }
    }
}