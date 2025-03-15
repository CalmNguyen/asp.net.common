using NNPN.Framework.Helpers;
using NNPN.Framework.Helpers.Extensions;
using System;
using System.IO;

namespace NNPN.Framework.Logging
{
    /// <summary>
    /// Write log system to file
    /// </summary>
    /// <author>anhnguyen</author>
    /// <created>20/11/2015 9:25 AM</created>
    public static class FileLogger
    {
        #region Variables

        private static bool IsLogging
        {
            get
            {
                string isLog = "1";//AppHelpers.GetAppSetting("Enow.LogSystem.IsLogFile");

                if (isLog != null && isLog == "1")
                {
                    return true;
                }
                return false;
            }
        }

        private static bool IsLoggingModified
        {
            get
            {
                string isLog = "1"; //AppHelpers.GetAppSetting("COMB.Logging.IsLoggingModified");

                if (isLog != null && isLog == "1")
                {
                    return true;
                }
                return false;
            }
        }

        private static int LogAfterMinute
        {
            get
            {
                string minuteText = "1";//AppHelpers.GetAppSetting("COMB.Logging.LoggingModifiedAfterMinute");

                if (minuteText.IsNotNullOrEmpty())
                {
                    int minute = 1;
                    int.TryParse(minuteText, out minute);
                    return minute;
                }
                return 1;
            }
        }

        private const string logPath = "Logs";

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
                    using (StreamWriter strW =
                        new StreamWriter(filePath, false))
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
        public static void WriteException(Exception ex, string nameSync = "", int falseJob = -1)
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
                        + "\r\n Message: \r\n\t" + ex.Message
                        + "\r\n StackTrace: \r\n\t" + ex.StackTrace
                        + "\r\n Source: \r\n\t" + ex.Source;

                    string filePath = path + "\\Error_" + DateTime.Now.ToString("yyyy_MM_dd_hh_mm_ss") + ".txt";

                    using (StreamWriter strW =
                        new StreamWriter(filePath, false))
                    {
                        Content = Content + "\r\n--------------------------------------------" +
                            "--------------------------------------------------------";
                        strW.WriteLine(DateTime.Now + ": " + Content);
                    }

                    //SEND MAIL
                    var value = "1";//AppHelpers.GetAppSetting("COMB.Logging.CountExceptionSendEmail");
                    int countFalseSendMail = value.IsNotNullOrEmpty() ? Convert.ToInt32(value) : 1;

                    if (nameSync.IsNotNullOrEmpty() && falseJob != -1 && ((falseJob % countFalseSendMail) == 0 || falseJob == 0))
                    {
                        // TODO: Gan code gui email
                    }
                }
            }
            catch (Exception exx)
            {
                Console.Write(exx.Message);
            }
        }

        public static void WriteLogModified(object logContent, string userCode, string title, string logModified = "LogModified", int? minuteLog = null)
        {
            if (!minuteLog.HasValue)
            {
                minuteLog = LogAfterMinute;
            }
            try
            {
                if (IsLoggingModified)
                {
                    string path = string.Concat(AppDomain.CurrentDomain.BaseDirectory, logModified, "/", DateTime.Now.ToString("yyyy_MM_dd"), "/", userCode);
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    string filePath = path + "\\" + GetNameDateFromMinute(minuteLog.Value) + ".log";
                    if (!File.Exists(filePath))
                    {
                        using (StreamWriter strW =
                        new StreamWriter(filePath, false))
                        {
                            strW.WriteLine(string.Concat("[", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "]", " - ", title));
                            strW.WriteLine(JsonExtensions.ToJSON(logContent));
                        }
                    } else
                    {
                        using (StreamWriter strW = File.AppendText(filePath))
                        {
                            strW.WriteLine("");
                            strW.WriteLine("---------------------------------------------------------------------------");
                            strW.WriteLine(string.Concat("[", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "]", " - ", title));
                            strW.WriteLine(JsonExtensions.ToJSON(logContent));
                        }
                    }
                    
                }
            }
            catch (Exception exi)
            {
                Console.Write(exi.Message);
            }
        }

        private static string GetNameDateFromMinute(int minute)
        {
            
            var logDate = DateTime.Now;
            string result = logDate.ToString("yyyy_MM_dd");

            if (minute < 60)
            {
                var minuteLog = "";
                for (int i = 0; i < 60; i += minute)
                {
                    if (i < logDate.Minute)
                    {
                        minuteLog = logDate.ToString($"HH_{i}");
                    } else
                    {
                        break;
                    }
                }
                result = $"{result}_{minuteLog}"; 
            } else if (minute <= 1440)
            {
                var minuteLog = "";
                for (int i = 0; i < 1440; i += minute)
                {
                    if (i < ((logDate.Hour * 60) + logDate.Minute))
                    {
                        var time = TimeSpan.FromMinutes(i);
                        int totalHours = (int)time.TotalHours;
                        minuteLog = $"{totalHours}_{(time.TotalMinutes - (totalHours * 60))}";
                    }
                    else
                    {
                        break;
                    }
                }
                result = $"{result}_{minuteLog}";
            }
            return result;
        }
    }
}