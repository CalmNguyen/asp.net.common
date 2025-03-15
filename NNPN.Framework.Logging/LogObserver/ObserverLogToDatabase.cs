namespace NNPN.Framework.Logging
{
    public class ObserverLogToDatabase : ILog
    {
        public void Log(LogEventArgs e)
        {
            // example code of entering a log event to database
            string message = "[" + e.LogDate.ToString() + "] " +
                             e.SeverityString + ": " + e.Message;

            // something like
            string sql = "INSERT INTO LOG (message) VALUES('" + message + "')";

            // commented out for now. You need database to store log values.
            //Db.Update(sql);
        }
    }
}