using NNPN.Framework.Helpers.Extensions;
using NNPN.Framework.Logging.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Framework.Logging.Entities
{
    public class LogConfigs
    {
        #region Constant Variables

        public const int TimeOut = 1000;
        public const string ErrorSourceFormat = "{0}.{1}";
        public const string SystemMessageFormat = "{0}-{1}-{2}";

        #endregion Constant Variables

        #region Static Variables

        public static bool LogFileIsEnable
        {
            get
            {
                var value = LoggingHelpers.GetAppSetting("Enow.LogFile.IsEnable");
                return value.IsNotNullOrEmpty() ? value.Equals("true") : true; // default enable log to file
            }
        }

        public static string LogFilePath
        {
            get
            {
                var value = LoggingHelpers.GetAppSetting("Enow.LogFile.Path");
                return value.IsNotNullOrEmpty() ? value : "C:\\COMB\\Logs";
            }
        }

        public static bool RabbitLogIsEnable
        {
            get
            {
                var value = LoggingHelpers.GetAppSetting("Enow.LogRabbitMQ.IsEnable");
                return value.IsNotNullOrEmpty() ? value.Equals("true") : false; // default disable log to rabbit
            }
        }

        public static int LogPortConfig
        {
            get
            {
                var value = LoggingHelpers.GetAppSetting("Enow.LogRabbitMQ.Port");
                return value.IsNotNullOrEmpty() ? Convert.ToInt32(value) : 5432;
            }
        }

        public static string LogHostNameConfig
        {
            get
            {
                return LoggingHelpers.GetAppSetting("Enow.LogRabbitMQ.HostName") ?? "localhost";
            }
        }

        public static string LogUserName
        {
            get
            {
                return LoggingHelpers.GetAppSetting("Enow.LogRabbitMQ.UserName") ?? "guest";
            }
        }

        public static string LogPassword
        {
            get
            {
                return LoggingHelpers.GetAppSetting("Enow.LogRabbitMQ.Password") ?? "guest";
            }
        }

        public static string ModuleName
        {
            get
            {
                return LoggingHelpers.GetAppSetting("Enow.LogRabbitMQ.ModuleName") ?? "COMB";
            }
        }

        public static string QueueName
        {
            get
            {
                return LoggingHelpers.GetAppSetting("Enow.LogRabbitMQ.QueueName") ?? "COMB-Logs";
            }
        }

        #endregion Static Variables
    }
}
