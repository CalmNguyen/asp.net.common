using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models
{
    public class SaveReqBase
    {
        #region Get action user Info, Use in save booking order

        /// <summary>
        /// with CreatedBy
        /// </summary>
        public int? UserId { get; set; }

        /// <summary>
        /// with CreatedByCode
        /// </summary>
        public string? UserCode { get; set; }

        /// <summary>
        /// with CreatedByName
        /// </summary>
        public string? UserFullName { get; set; }

        #endregion Get action user Info, Use in save booking order

        public string? TransactionId { get; set; }
    }
}