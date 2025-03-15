using System.Net.Mail;

namespace NNPN.Framework.Logging
{
    public class ObserverLogToEmail : ILog
    {
        #region Private Members

        private string from;
        private string to;
        private string subject;
        private string body;
        private SmtpClient smtpClient;

        public ObserverLogToEmail(string from, string to, string subject, string body, SmtpClient smtpClient)
        {
            this.from = from;
            this.to = to;
            this.subject = subject;
            this.body = body;

            this.smtpClient = smtpClient;
        }

        #endregion Private Members

        #region ILog Members

        public void Log(LogEventArgs e)
        {
            string message = "[" + e.LogDate.ToString() + "] " +
                             e.SeverityString + ": " + e.Message;

            // commented out for now. you need privileges to send email.
            // _smtpClient.Send(from, to, subject, body);
        }

        #endregion ILog Members
    }
}