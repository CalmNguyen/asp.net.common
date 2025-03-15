using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Framework.Models
{
    public class IdentityLoginModel
    {
        public string LoginUser { get; set; }

        public string Nonce { get; set; }

        public string EncryptedLoginPass { get; set; }
    }
}
