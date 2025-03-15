using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Framework.Models.AppSetting
{
    public class RedisSettingModel
    {
        public string CachePrefix { get; set; }
        public string HostSlaver { get; set; }
        public string PortSlaver { get; set; }
        public string PasswordSlaver { get; set; }
        public string HostMaster { get; set; }
        public string PortMaster { get; set; }
        public string PasswordMaster { get; set; }
    }
}