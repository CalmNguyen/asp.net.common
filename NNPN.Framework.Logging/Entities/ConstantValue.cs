using NNPN.Framework.Logging.Helpers;

namespace NNPN.Framework.Logging.Entities
{
    public class ConstantValue
    {
        public static string DataProvider = LoggingHelpers.GetAppSetting("DataProvider") ?? string.Empty;

        public static string ErrorSourceFormat = "{0}.{1}";
        public static string SystemMessageFormat = "{0}-{1}-{2}";

        public const string QueueName = "Log";
        public const int TimeOut = 1000;

        public static string LogHostNameConfig = LoggingHelpers.GetAppSetting("LogHostName");
        public static string LogPortConfig = LoggingHelpers.GetAppSetting("LogPort");

        public static string LogConfig = LoggingHelpers.GetAppSetting("IsLog");
        public static bool IsLog = !string.IsNullOrEmpty(LogConfig) && LogConfig.Equals("1");

        public static string ModuleNameConfig = LoggingHelpers.GetAppSetting("ModuleName");
        public static string ModuleName = string.IsNullOrEmpty(ModuleNameConfig) ? "Puni" : ModuleNameConfig;
    }
}