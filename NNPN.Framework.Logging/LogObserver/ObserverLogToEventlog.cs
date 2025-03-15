using System.Diagnostics;

namespace NNPN.Framework.Logging
{
    public class ObserverLogToEventlog : ILog
    {
        public void Log(LogEventArgs e)
        {
            string message = string.Format("[{0}] {1}: {2}", e.LogDate, e.SeverityString, e.Message);
            var eventLog = new EventLog() { Source = e.ModuleName };

            // map severity level to an Windows EventLog entry type
            var type = EventLogEntryType.Error;
            if (e.Severity < LogSeverity.Warning) type = EventLogEntryType.Information;
            if (e.Severity < LogSeverity.Error) type = EventLogEntryType.Warning;

            // in try catch. You will need proper privileges to write to eventlog
            try
            {
                eventLog.WriteEntry(message, type);
            }
            catch
            {
                /* do nothing */
            }
        }
    }
}