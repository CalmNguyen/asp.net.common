using Microsoft.Extensions.Configuration;
using System.Configuration;

namespace NNPN.Framework.Helpers
{
    public sealed partial class AppHelpers
    {
        private static IConfiguration _configuration;

        public static void Initialize(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public static string GetAppSetting(string keySetting)
        {
            return _configuration[keySetting];
        }

        public static string GetConnectString(string connectKey)
        {
            return _configuration.GetConnectionString(connectKey);
        }

    }
}