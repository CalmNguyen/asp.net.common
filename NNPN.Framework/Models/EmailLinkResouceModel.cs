using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Framework.Models
{
    public class EmailLinkResouceModel
    {
        public MemoryStream ImageStream { get; set; }
        public string FullPath { get; set; }
        public string ContentId { get; set; }
    }
}
