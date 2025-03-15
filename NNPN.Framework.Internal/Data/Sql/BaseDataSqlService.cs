using Enow.Framework.Internal.Data;
using NNPN.Framework.Internal.Resources;
using NNPN.Framework.Logging;
using NNPN.Framework.Models;
using System;
using System.Linq;
using System.Reflection;

namespace NNPN.Framework.Internal.Data
{
    public class BaseDataSqlService : BaseSqlExecute
    {
        public BaseDataSqlService(string appid, string uid, int awid)
            : base("DatabaseConnStr", appid, uid)
        {
        }

        public ReturnMessage ExecStoredLoggingError(string storeName, object[] paramObj)
        {
            try
            {
                var result = base.ExecStoredProc<ReturnMessage>(storeName, paramObj).FirstOrDefault();

                if (result.ID == -999)
                {
                    base.InsertRuntimeErrorBDLog(storeName, paramObj, result.Message);

                    return new ReturnMessage(-1, InternalResources.Shared_ExecuteStoreFailed);
                }
                else
                {
                    return result;
                }
            }
            catch (NNPNException ex)
            {
                ex.AddSource(String.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name));
                throw ex;
            }
            catch (Exception ex)
            {
                return null;
                throw new NNPNException(ErrorSeverity.Error, ErrorCode.CouldNotExecuteQuery,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message, ex.StackTrace);
            }
        }
    }
}