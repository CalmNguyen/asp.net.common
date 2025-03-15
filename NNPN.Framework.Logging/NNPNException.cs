using NNPN.Framework.Logging.Helpers;
using System;
using System.ComponentModel;

namespace NNPN.Framework.Logging
{
    public class NNPNException : Exception
    {
        public ErrorSeverity ErrorSeverity { get; set; }

        public ErrorCode ErrorCode { get; set; }

        public string ErrorSource { get; set; }

        public string ErrorDescription { get; set; }

        public string ErrorStackTrace { get; set; }

        /// <summary>
        /// Friendly message
        /// </summary>
        public string UserMessage
        {
            get
            {
                return ErrorCode.GetDescription();
            }
        }

        /// <summary>
        /// System message, use for logging
        /// </summary>
        public string SystemMessage
        {
            get
            {
                return string.Format(ConstValue.SystemMessageFormat, ErrorCode, ErrorSource, ErrorStackTrace);
            }
        }

        /// <summary>
        /// Construct new AdaryoiException
        /// </summary>
        /// <param name="errorSeverity"></param>
        /// <param name="errorCode"></param>
        /// <param name="errorSource"></param>
        /// <param name="errorDescription"></param>
        /// <param name="errorStackTrace"></param>
        public NNPNException(ErrorSeverity errorSeverity, ErrorCode errorCode, string errorSource, string errorDescription, string errorStackTrace)
        {
            ErrorSeverity = errorSeverity;
            ErrorCode = errorCode;
            ErrorSource = errorSource;
            ErrorDescription = errorDescription;
            ErrorStackTrace = errorStackTrace;
        }

        /// <summary>
        /// Append stace trace
        /// </summary>
        /// <param name="errorSource"></param>
        public void AddSource(string errorSource)
        {
            ErrorSource = string.IsNullOrEmpty(ErrorSource) ? errorSource : string.Format("{0}-{1}", errorSource, ErrorSource);
        }
    }

    public enum ErrorSeverity
    {
        Debug = 1,
        Info = 2,
        Warning = 3,
        Error = 4,
        Fatal = 5
    }

    public enum ErrorCode
    {
        /// <summary>
        /// Lỗi không xác định
        /// </summary>
        [Description("Lỗi không xác định")]
        UnknownError,

        /// <summary>
        /// Không thể mở kết nối tới CSDL
        /// </summary>
        [Description("Không thể mở kết nối tới CSDL")]
        CouldNotOpenDBConnection,

        /// <summary>
        /// Không thể thực thi truy vấn đến CSDL
        /// </summary>
        [Description("Không thể thực thi truy vấn dữ liệu")]
        CouldNotExecuteQuery,

        /// <summary>
        /// Không đọc được dữ liệu trong cache
        /// </summary>
        [Description("Lỗi đọc dữ liệu")]
        CouldNotReadRedisData,

        /// <summary>
        /// Lỗi không kết nối được máy chủ redis
        /// </summary>
        [Description("Lỗi không kết nối được máy chủ caching")]
        CouldNotConnectCacheServer,

        /// <summary>
        /// Lỗi không kết nối được máy chủ dịch vụ
        /// </summary>
        [Description("Lỗi không kết nối được máy chủ dịch vụ")]
        CouldNotConnectService,

        /// <summary>
        /// Xảy ra lỗi. Vui lòng thử lại
        /// </summary>
        [Description("Xảy ra lỗi. Vui lòng thử lại")]
        MVCRuntimeError,

        /// <summary>
        /// Xảy ra lỗi. Vui lòng thử lại
        /// </summary>
        [Description("Lỗi xữ lý dữ liệu ở Business")]
        BusinessProcessError,
    }

    public class ConstValue
    {
        //public static string DataProvider = AppHelpers.GetAppSetting("DataProvider") ?? string.Empty;

        public static string ErrorSourceFormat = "{0}.{1}";
        public static string SystemMessageFormat = "{0}-{1}-{2}";

        //public const string QueueName = "Log";
        //public const int TimeOut = 1000;

        //public static string LogHostNameConfig = AppHelpers.GetAppSetting("LogHostName");
        //public static string LogPortConfig = AppHelpers.GetAppSetting("LogPort");

        //public static string LogConfig = AppHelpers.GetAppSetting("IsLog");
        //public static bool IsLog = !string.IsNullOrEmpty(LogConfig) && LogConfig.Equals("1");

        //public static string ModuleNameConfig = AppHelpers.GetAppSetting("ModuleName");
        //public static string ModuleName = string.IsNullOrEmpty(ModuleNameConfig) ? "Puni" : ModuleNameConfig;
    }
}