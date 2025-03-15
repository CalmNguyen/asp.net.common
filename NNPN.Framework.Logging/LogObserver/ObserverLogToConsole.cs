using System.Diagnostics;

namespace NNPN.Framework.Logging
{
    public class ObserverLogToConsole : ILog
    {
        public void Log(LogEventArgs e)
        {
            // example code of entering a log event to output console
            string message = "[" + e.LogDate.ToString() + "] " +
                e.SeverityString + ": " + e.Message;

            // writes message to debug output window
            Debugger.Log(0, null, message + "\r\n\r\n");
        }
    }
}