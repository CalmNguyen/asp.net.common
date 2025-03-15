using NNPN.Framework.Logging.DoLog;
using System.Threading;

namespace NNPN.Framework.Logging
{
    public class ObserverLogToQueue : ILog
    {
        public void Log(LogEventArgs e)
        {
            ThreadPool.QueueUserWorkItem(RabbitMqPublisher.PublishMessage, e);
        }
    }
}