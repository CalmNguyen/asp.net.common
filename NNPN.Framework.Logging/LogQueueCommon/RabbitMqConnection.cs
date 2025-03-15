using NNPN.Framework.Logging.Entities;
using RabbitMQ.Client;
using System;

namespace NNPN.Framework.Logging.DoLog
{
    public class RabbitMqConnection
    {
        private IConnection clientConnect;
        private static volatile RabbitMqConnection _instance;
        public static readonly object SyncLock = new object();
        public static readonly object SyncConnectionLock = new object();

        public static RabbitMqConnection Current
        {
            get
            {
                if (_instance == null)
                {
                    lock (SyncLock)
                    {
                        if (_instance == null)
                        {
                            _instance = new RabbitMqConnection();
                        }
                    }
                }
                return _instance;
            }
        }

        private RabbitMqConnection()
        {
            clientConnect = InitializeRabbitConnection();
        }

        private static IConnection GetNewConnection()
        {
            var client = new RabbitMqConnection().InitializeRabbitConnection();
            return client;
        }

        public IConnection GetConnection
        {
            get
            {
                if (clientConnect == null)
                {
                    lock (SyncConnectionLock)
                    {
                        if (clientConnect == null)
                        {
                            clientConnect = GetNewConnection();
                        }
                    }
                }
                lock (SyncConnectionLock)
                {
                    if (!clientConnect.IsOpen)
                    {
                        clientConnect = GetNewConnection();
                    }
                }

                return clientConnect;
            }
        }

        public IConnection InitializeRabbitConnection()
        {
            var con = new ConnectionFactory()
            {
                HostName = string.IsNullOrEmpty(ConstantValue.LogHostNameConfig) ? "10.220.61.104" : ConstantValue.LogHostNameConfig,
                Port = string.IsNullOrEmpty(ConstantValue.LogPortConfig) ? 5672 : Convert.ToInt32(ConstantValue.LogPortConfig),
                //UserName = "myapp",
                //Password = "password",
                RequestedHeartbeat = new TimeSpan(), // heartbeat is what lets your code detect problems communicating with
                // the RabbitMQ server. A heartbeat of 4 will cause the server to send
                // a heartbeat 'ping' message every 4 seconds. If the client has not
                // received a ping in 8 seconds (heartbeat*2) then it will consider the
                // connection to be bad and throw a ConnectionShutdown event.
            };

            var singletonConnection = con.CreateConnection();
            //singletonConnection?.AutoClose = false;

            singletonConnection.ConnectionShutdown += (conn, reason) =>
            {
                var connection = conn as IConnection;
                if (connection.IsOpen)
                {
                    connection.Close();
                    connection.Abort();
                }
            }; // handle disconnects
            return singletonConnection;
        }

        //private void SingletonConnection_ConnectionShutdown(IConnection connection, ShutdownEventArgs reason)
        //{
        //    if (connection.IsOpen)
        //    {
        //        connection.Close();
        //        connection.Abort();
        //    }
        //}
    }
}