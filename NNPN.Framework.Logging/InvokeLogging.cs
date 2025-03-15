using Newtonsoft.Json;
using System;

namespace NNPN.Framework.Logging
{
    public static class InvokeLogging
    {
        /// <summary>
        /// Ghi log lỗi sinh ra từ Exception
        /// </summary>
        /// <param name="ex">Exception.</param>
        /// <author>Nguyễn Tuấn Anh</author>
        /// <created>07/13/2017 - 10:58 AM</created>
        public static void WriteLog(Exception ex)
        {
            var exNew = new NNPNException(ErrorSeverity.Error, ErrorCode.UnknownError, ex.Source, ex.Message, ex.StackTrace);
            WriteLog(exNew);
        }

        /// <summary>
        /// Ghi log lỗi sinh ra từ Exception
        /// </summary>
        /// <param name="ex">COMB Exception.</param>
        /// <author>Nguyễn Tuấn Anh</author>
        /// <created>07/13/2017 - 10:58 AM</created>
        public static void WriteLog(NNPNException ex)
        {
            WriteLog(ex, "");
        }

        public static void WriteLog(NNPNException ex, string userId = "", string userName = "")
        {
            Logger.Instance.WriteLog((int)ex.ErrorSeverity, ex.ErrorDescription, string.Format("{0}{1}", ex.ErrorDescription, ex.ErrorStackTrace), userId, userName, JsonConvert.SerializeObject(ex));
        }

        /// <summary>
        /// Ghi log lỗi không sinh ra từ Exception
        /// </summary>
        /// <param name="severity">Loại log.</param>
        /// <param name="userMsg">Tiêu đề mô tả log.</param>
        /// <param name="sysMsg">Nội dung log (exception message).</param>
        /// <author>Nguyễn Tuấn Anh</author>
        /// <created>07/13/2017 - 10:56 AM</created>
        public static void WriteLog(ErrorSeverity severity, string userMsg, string sysMsg)
        {
            try
            {
                Logger.Instance.WriteLog((int)severity, userMsg, sysMsg, "", "", "");
            }
            catch (Exception)
            { }
        }

        /// <summary>
        /// Ghi log lỗi không sinh ra từ Exception
        /// </summary>
        /// <param name="severity">Loại log.</param>
        /// <param name="userMsg">Tiêu đề mô tả log.</param>
        /// <param name="sysMsg">Nội dung log (exception message).</param>
        /// <param name="userId">Mã người dùng.</param>
        /// <param name="userName">Tên người dùng.</param>
        /// <author>Nguyễn Tuấn Anh</author>
        /// <created>07/13/2017 - 10:57 AM</created>
        public static void WriteLog(ErrorSeverity severity, string userMsg, string sysMsg, string userId, string userName)
        {
            try
            {
                Logger.Instance.WriteLog((int)severity, userMsg, sysMsg, userId, userName, "");
            }
            catch (Exception)
            {
            }
        }
    }
}