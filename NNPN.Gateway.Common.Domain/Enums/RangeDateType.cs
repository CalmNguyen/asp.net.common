using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Enums
{
    public enum RangeDateType
    {
        [Description("wholemonth")]
        WholeMonth, //1 tháng cố định
        [Description("daysnext")]
        DaysNext, // 30 ngày tiếp theo
        [Description("nearday")]
        NearDay // 3 ngày trước và 3 ngày sau theo ngày chọn
    }
}
