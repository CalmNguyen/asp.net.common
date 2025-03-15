namespace NNPN.Framework.Logging
{
    public interface ILog
    {
        // write a log request to a given output device

        void Log(LogEventArgs e);
    }
}