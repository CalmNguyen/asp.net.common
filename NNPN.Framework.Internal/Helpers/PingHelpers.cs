using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace NNPN.Framework.Internal
{
    public static class PingHelpers
    {
        /// <summary>
        /// Kiểm tra kết nối mạng
        /// </summary>
        /// <param name="hostAddress">Địa chỉ IP máy chủ</param>
        /// <param name="portNumber">Mã port máy chủ</param>
        /// <returns></returns>
        /// <author>anhnguyen</author>
        /// <created>12/17/2015 11:49 AM</created>
        public static bool PingHost(string hostAddress, int portNumber)
        {
            bool pingable = false;
            try
            {
                TcpClient client = new TcpClient(hostAddress, portNumber);
                return client.Connected;
            }
            catch
            {
            }
            return pingable;
        }

        /// <summary>
        /// Kiểm tra kết nối mạng
        /// </summary>
        /// <param name="hostAddress">Địa chỉ IP máy chủ</param>
        /// <returns></returns>
        /// <author>anhnguyen</author>
        /// <created>12/17/2015 11:50 AM</created>
        public static bool PingHost(string hostAddress)
        {
            bool pingable = false;
            Ping pinger = new Ping();
            try
            {
                PingReply reply = pinger.Send(hostAddress);
                pingable = reply.Status == IPStatus.Success;
            }
            catch (PingException)
            {
                // Discard PingExceptions and return false;
            }
            return pingable;
        }
    }
}