using NNPN.Framework.Helpers;
using NNPN.Framework.Helpers.Extensions;
using System;
using System.IO;
using System.Threading.Tasks;

namespace NNPN.Framework.Logging
{
    public static class CommonLogger
    {
        private static bool IsLoggingModified
        {
            get
            {
                string isLog = "1"; //AppHelpers.GetAppSetting("Enow.Logging.IsLoggingModified");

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
                string minuteText = "1";//AppHelpers.GetAppSetting("Puni.Logging.LoggingModifiedAfterMinute");

                if (minuteText.IsNotNullOrEmpty())
                {
                    int minute = 1;
                    int.TryParse(minuteText, out minute);
                    return minute;
                }
                return 1;
            }
        }

        public static bool WriteLog(System.Exception ex, SystemLogSource source = SystemLogSource.ApiClient)
        {
            return new LoggingManager().WriteLogToXmlByException(ex, source);
        }

        public static async Task<bool> WriteLogAsync(System.Exception ex, SystemLogSource source = SystemLogSource.ApiClient)
        {
            return await Task.Run(() => WriteLog(ex, source));
        }

        /// <summary>
        /// Ghi log lỗi của API nhúng vào project
        /// </summary>
        /// <param name="exMessage">Message lỗi trả về</param>
        /// <param name="apiName">Tên api</param>
        /// <returns></returns>
        /// <author>
        /// anhnguyen
        /// </author>
        /// <created>03/30/2016 10:31 AM</created>
        public static bool WriteLogApi(string exMessage, string apiName)
        {
            return WriteLogApi(new Exception(exMessage), apiName);
        }

        /// <summary>
        /// Ghi log lỗi của API nhúng vào project
        /// </summary>
        /// <param name="ex">Đối tượng exception trả về</param>
        /// <param name="apiName">Tên api</param>
        /// <returns></returns>
        /// <author>anhnguyen</author>
        /// <created>03/30/2016 10:31 AM</created>
        public static bool WriteLogApi(System.Exception ex, string apiName)
        {
            return new LoggingManager().WriteLogToXmlByException(ex, apiName);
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
                    }
                    else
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
                    }
                    else
                    {
                        break;
                    }
                }
                result = $"{result}_{minuteLog}";
            }
            else if (minute <= 1440)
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