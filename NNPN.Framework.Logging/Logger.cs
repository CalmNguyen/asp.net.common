using NNPN.Framework.Logging.DoLog;
using NNPN.Framework.Logging.Entities;
using Newtonsoft.Json;
using System;

namespace NNPN.Framework.Logging
{
    public sealed class Logger
    {
        #region Private Members

        private static object LockInit = new object();

        public event LogEventHandler Log;

        private LogSeverity severity;

        // delegate event handler that hooks up requests.
        public delegate void LogEventHandler(LogEventArgs e);

        // gets and sets the severity level of logging activity.
        public LogSeverity Severity
        {
            get { return severity; }
            set { severity = value; }
        }

        #endregion Private Members

        #region The Singleton definition

        // the one and only Singleton Logger instance.
        private static readonly Logger instance = new Logger();

        // tuananh->dem vào trong kiem tra bat log
        //public RabbitMqPublisher RabbitMqPublisher = new RabbitMqPublisher(RabbitMqConnection.Current.GetConnection, ConstantValue.QueueName);

        // private constructor. Initializes default severity to "Error".
        private Logger()
        {
            // default severity is Error level
            Severity = LogSeverity.Error;
        }

        // gets the instance of the singleton logger object
        public static Logger Instance
        {
            get { return instance; }
        }

        #endregion The Singleton definition

        #region Log events

        // invokes the Log event
        public void OnLog(LogEventArgs e)
        {
            if (Log != null)
            {
                //e.ModuleName = ConstantValue.ModuleName;
                Log(e);
            }
        }

        // attach a listening observer logging device to logger
        public void Attach(ILog observer)
        {
            Log += observer.Log;
        }

        // detach a listening observer logging device from logger
        public void Detach(ILog observer)
        {
            Log -= observer.Log;
        }

        #endregion Log events

        #region Do log

        // call in Global.asax / Application_Start
        public static void InitLog()
        {
            if (LogConfigs.RabbitLogIsEnable)
            {
                lock (LockInit)
                {
                    var rabbitMqPublisher = new RabbitMqPublisher(RabbitMqConnection.Current.GetConnection, LogConfigs.QueueName);
                    var logToQueue = new ObserverLogToQueue();
                    Instance.Attach(logToQueue);
                }
            }

            if (LogConfigs.LogFileIsEnable)
            {
                lock (LockInit)
                {
                    var logToFile = new ObserverLogToFile();
                    Instance.Attach(logToFile);
                }
            }
        }

        public void WriteLog(int severity, string message, string sysmessage, string userid, string username,
            string exception)
        {
            //OnLog(new LogEventArgs(ConstantValue.ModuleName, severity, message, sysmessage, userid, username, exception));

            var objData = new LogDataModel();
            objData.ModuleName = LogConfigs.ModuleName;
            objData.Severity = (LogSeverity)severity;
            objData.Message = message;
            objData.SysMessage = sysmessage;
            objData.UserId = userid;
            objData.UserName = username;
            objData.Exception = exception;
            objData.LogDate = DateTime.Now;
            OnLog(new LogEventArgs(JsonConvert.SerializeObject(objData)));
        }

        #endregion Do log
    }
}