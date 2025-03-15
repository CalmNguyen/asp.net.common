using System;

namespace NNPN.Framework.Logging
{
    /// <summary>
    /// Contains log specific event data for log events.
    /// </summary>
    ///
    public class LogEventArgs : EventArgs
    {
        #region Cách mới

        public LogEventArgs(string objJsonSerialize)
        {
            Data = objJsonSerialize;
        }

        public string Data { get; set; }

        #endregion Cách mới

        public LogEventArgs(string moduleName, int severity, string message, string sysmessage, string userid,
            string username, string exception)
        {
            ModuleName = moduleName;
            Severity = (LogSeverity)severity;
            Message = message;
            SysMessage = sysmessage;
            UserId = userid;
            UserName = username;
            Exception = exception;
            LogDate = DateTime.Now;
        }

        public string ModuleName { get; set; }

        public LogSeverity Severity { get; set; }

        public string Message { get; set; }

        public string SysMessage { get; set; }

        public string UserId { get; set; }

        public string UserName { get; set; }

        public string Exception { get; set; }

        public DateTime LogDate { get; set; }

        public String SeverityString
        {
            get { return Severity.ToString("G"); }
        }
    }

    public class LogDataModel
    {
        public string ModuleName { get; set; }

        public LogSeverity Severity { get; set; }

        public string Message { get; set; }

        public string SysMessage { get; set; }

        public string UserId { get; set; }

        public string UserName { get; set; }

        public string Exception { get; set; }

        public DateTime LogDate { get; set; }

        public String SeverityString
        {
            get { return Severity.ToString("G"); }
        }
    }
}