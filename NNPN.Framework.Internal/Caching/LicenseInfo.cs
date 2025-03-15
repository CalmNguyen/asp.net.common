using System;

namespace Enow.Framework.Internal.Caching
{
    [Serializable]
    public class LicenseInfo
    {
        public bool IsLicenseValid { get; set; }

        public string CheckMessage { get; set; }

        public string AppSecret { get; set; }

        public string PrivateKey { get; set; }
    }
}