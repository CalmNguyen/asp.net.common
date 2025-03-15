using NNPN.Framework.Logging.Entities;
using NNPN.Framework.Logging.Helpers;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Text;

namespace NNPN.Framework.Logging
{
    public class ObserverLogToFile : ILog
    {
        private const string _dateFormatLogFile = "yyyy_MM_dd_hh_mm_ss";

        public ObserverLogToFile()
        {
        }

        // write a log request to a file
        public void Log(LogEventArgs e)
        {
            //string message = string.Format("[{0}] {1}: {2} - {3}", e.LogDate, e.SeverityString, e.Message, e.SysMessage);
            FileStream fileStream;

            string logFileDirectoryPath = $"{LogConfigs.LogFilePath}/{DateTime.Now.ToString("dd-MM-yyyy")}";
            CreateDirectory(logFileDirectoryPath);
            string logFilePath = $"{logFileDirectoryPath}/Log-{DateTime.Now.ToString(_dateFormatLogFile)}.log";

            try
            {
                fileStream = new FileStream(logFilePath, FileMode.OpenOrCreate);
            }
            catch (DirectoryNotFoundException)
            {
                Directory.CreateDirectory((new FileInfo(logFilePath)).DirectoryName);
                fileStream = new FileStream(logFilePath, FileMode.OpenOrCreate);
            }

            // NOTE: be sure you have write privileges to folder
            using (StreamWriter sw = new StreamWriter(fileStream, new UTF8Encoding(false)))
            {
                var obj = JsonConvert.DeserializeObject<LogData>(e.Data);
                sw.WriteLine(ObjectDumper.Dump(obj));
            }
        }

        private void CreateDirectory(string path)
        {
            if (!Directory.Exists((path)))
            {
                Directory.CreateDirectory((path));
            }
        }
    }
}