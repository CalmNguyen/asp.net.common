using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Gateway.Common.Domain.Models
{
    public class PaymentLogRequest
    {
public string TransactionId{get;set;}
public string RequestData  {get;set;}
public string ResponseData {get;set;}
public int ResponseCode {get;set;}
public string Message      {get;set;}
public TimeSpan Duration     { get; set; }

    }
}
