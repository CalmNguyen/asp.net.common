using NNPN.Framework.Helpers;
using System;
using System.IO;
namespace NNPN.Framework.Logging
{
    /// <summary>
    /// Write log system to file
    /// </summary>
    /// <author>anhnguyen</author>
    /// <created>20/11/2015 9:25 AM</created>
    public static class TraceLogger
    {
        #region Variables

        private static bool IsLogging
        {
            get
            {
                string isLog = "1"; //AppHelpers.GetAppSetting("Puni.IsLogLocal");

                if (isLog != null && isLog == "1")
                {
                    return true;
                }
                return false;
            }
        }

        private const string logPath = "LoggingSync";
        private const string runningLog = "RunningLog";
        private static string fileTimeCurrent = DateTime.Now.ToString("yyyy_MM_dd_hh_mm_ss");

        #endregion Variables

        /// <summary>
        /// Writes the response to XML file.
        /// </summary>
        /// <param name="xmlString">The XML string.</param>
        /// <param name="filePrefix">The file prefix.</param>
        /// <author>anhnguyen</author>
        /// <created>20/11/2015 9:25 AM</created>
        public static void WriteLog(string logContent, string filePrefix)
        {
            try
            {
                if (IsLogging)
                {
                    string path = string.Concat(AppDomain.CurrentDomain.BaseDirectory, logPath, "/", DateTime.Now.ToString("yyyy_MM_dd"));
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    string filePath = path + "\\" + filePrefix + "_" + DateTime.Now.ToString("yyyy_MM_dd_hh_mm_ss") + ".log";
                    using (System.IO.StreamWriter strW =
                        new System.IO.StreamWriter(filePath, false))
                    {
                        strW.WriteLine(logContent);
                    }
                }
            }
            catch (Exception exi)
            {
                Console.Write(exi.Message);
            }
        }

        /// <summary>
        /// Writes the log by exception.
        /// </summary>
        /// <param name="ex">The ex.</param>
        /// <author>anhnguyen</author>
        /// <created>20/11/2015 9:25 AM</created>
        public static void WriteException(Exception ex, string message = "")
        {
            try
            {
                if (IsLogging)
                {
                    string path = string.Concat(AppDomain.CurrentDomain.BaseDirectory, logPath, "/", DateTime.Now.ToString("yyyy_MM_dd"));
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    string Content = DateTime.Now.ToString()
                        + "\r\n MESSAGE: \r\n\t" + message
                        + "\r\n Message: \r\n\t" + ex.Message
                        + "\r\n StackTrace: \r\n\t" + ex.StackTrace
                        + "\r\n Source: \r\n\t" + ex.Source;

                    string filePath = path + "\\Error_" + DateTime.Now.ToString("yyyy_MM_dd_hh_mm_ss") + ".txt";

                    using (System.IO.StreamWriter strW =
                        new System.IO.StreamWriter(filePath, false))
                    {
                        Content = Content + "\r\n--------------------------------------------" +
                            "--------------------------------------------------------";
                        strW.WriteLine(DateTime.Now + ": " + Content);
                    }
                }
            }
            catch (Exception exx)
            {
                Console.Write(exx.Message);
            }
        }
    }
}
