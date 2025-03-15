using NNPN.Framework.Helpers;

//using Enow.Framework.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Security;
using System.Xml.Serialization;
using System.IO;
using NNPN.Framework.Extensions;
using Microsoft.Practices.EnterpriseLibrary.Data;
using NNPN.Framework.Logging;
using NNPN.Framework.Helpers.Extensions;

namespace Enow.Framework.Internal.Data
{
    public class BaseSqlExecute
    {
        private Database dbConnect;
        protected readonly string appId;
        protected readonly string userId;
        protected readonly bool IsEnableWriteLog;

        #region Constructor

        public BaseSqlExecute(string connStr, string appid, string uid)
        {
            try
            {
                dbConnect = new DatabaseProviderFactory().Create(connStr);
                appId = appid;
                userId = uid;
                var systemLogEnable = "1"; //AppHelpers.GetAppSetting("Enow.LogSystem.IsLogDatabase");
                if (systemLogEnable != null)
                {
                    IsEnableWriteLog = systemLogEnable.ToLower().Equals("1");
                }
                else
                {
                    IsEnableWriteLog = false;
                }
            }
            catch (Exception ex)
            {
                CommonLogger.WriteLog(ex, SystemLogSource.DatabaseConnection);

                throw new NNPNException(ErrorSeverity.Error, ErrorCode.CouldNotOpenDBConnection,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message, ex.StackTrace);
            }
        }

        #endregion Constructor

        #region Base Exec StoredProc

        private IEnumerable<T> ExecStoredProc<T>(string appId, string uid, string storeName, params object[] paramObj)
            where T : new()
        {
            try
            {
                return dbConnect.ExecuteSprocAccessor(storeName, MapBuilder<T>.MapAllProperties().Build(), paramObj);
            }
            catch (ArgumentException ex)
            {
                string message = ExceptionToMessage(ex);
                InsertRuntimeLogging(appId, uid, message);

                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.CouldNotExecuteQuery,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
            catch (UnauthorizedAccessException ex)
            {
                string message = ExceptionToMessage(ex);
                InsertRuntimeLogging(appId, uid, message);

                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.CouldNotExecuteQuery,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
            catch (SecurityException ex)
            {
                string message = ExceptionToMessage(ex);
                InsertRuntimeLogging(appId, uid, message);

                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.CouldNotExecuteQuery,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
            catch (NotSupportedException ex)
            {
                string message = ExceptionToMessage(ex);
                InsertRuntimeLogging(appId, uid, message);

                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.CouldNotExecuteQuery,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
            catch (SqlException ex)
            {
                string message = ExceptionToMessage(ex);
                InsertRuntimeLogging(appId, uid, message);

                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.CouldNotExecuteQuery,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
            catch (Exception ex)
            {
                string message = ExceptionToMessage(ex);
                InsertRuntimeLogging(appId, uid, message);

                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.UnknownError,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
        }

        private IEnumerable<T> ExecStoredProc<T>(string appId, string uid, string storeName,
            object[] paramObj, IRowMapper<T> rowMapper) where T : new()
        {
            try
            {
                return dbConnect.ExecuteSprocAccessor(storeName, rowMapper, paramObj);
            }
            catch (ArgumentException ex)
            {
                string message = ExceptionToMessage(ex);
                InsertRuntimeLogging(appId, uid, message);

                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.CouldNotExecuteQuery,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
            catch (UnauthorizedAccessException ex)
            {
                string message = ExceptionToMessage(ex);
                InsertRuntimeLogging(appId, uid, message);

                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.CouldNotExecuteQuery,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
            catch (SecurityException ex)
            {
                string message = ExceptionToMessage(ex);
                InsertRuntimeLogging(appId, uid, message);

                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.CouldNotExecuteQuery,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
            catch (NotSupportedException ex)
            {
                string message = ExceptionToMessage(ex);
                InsertRuntimeLogging(appId, uid, message);

                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.CouldNotExecuteQuery,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
            catch (SqlException ex)
            {
                string message = ExceptionToMessage(ex);
                InsertRuntimeLogging(appId, uid, message);

                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.CouldNotExecuteQuery,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
            catch (Exception ex)
            {
                string message = ExceptionToMessage(ex);
                InsertRuntimeLogging(appId, uid, message);

                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.UnknownError,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
        }

        private IEnumerable<T> ExecStoredProc<T>(string appId, string uid, string storeName, object[] paramObj,
            IResultSetMapper<T> resultMapper) where T : new()
        {
            try
            {
                return dbConnect.ExecuteSprocAccessor(storeName, resultMapper, paramObj).ToList();
            }
            catch (ArgumentException ex)
            {
                string message = ExceptionToMessage(ex);
                InsertRuntimeLogging(appId, uid, message);

                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.CouldNotExecuteQuery,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
            catch (UnauthorizedAccessException ex)
            {
                string message = ExceptionToMessage(ex);
                InsertRuntimeLogging(appId, uid, message);

                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.CouldNotExecuteQuery,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
            catch (SecurityException ex)
            {
                string message = ExceptionToMessage(ex);
                InsertRuntimeLogging(appId, uid, message);

                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.CouldNotExecuteQuery,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
            catch (NotSupportedException ex)
            {
                string message = ExceptionToMessage(ex);
                InsertRuntimeLogging(appId, uid, message);

                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.CouldNotExecuteQuery,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
            catch (SqlException ex)
            {
                string message = ExceptionToMessage(ex);
                InsertRuntimeLogging(appId, uid, message);

                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.CouldNotExecuteQuery,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
            catch (Exception ex)
            {
                string message = ExceptionToMessage(ex);
                InsertRuntimeLogging(appId, uid, message);

                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.UnknownError,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
        }

        public IEnumerable<T> ExecStoredProc<T, U>(string storeName, Dictionary<string, object> paramObj) where T : new()
        {
            try
            {
                using (var connection = new SqlConnection(dbConnect.ConnectionString))
                {
                    if (connection.State != ConnectionState.Open)
                    {
                        connection.Open();
                    }

                    using (var command = new SqlCommand(storeName, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        SqlParameter param = null;
                        Type typeTemp = null;

                        foreach (var item in paramObj)
                        {
                            param = new SqlParameter();

                            typeTemp = item.Value.IsNotNull() ? item.Value.GetType() : typeof(string);

                            param.ParameterName = item.Key;

                            if (typeTemp == typeof(List<U>))
                            {
                                param.SqlDbType = SqlDbType.Structured;
                                param.Value = (item.Value as List<U>).ToDataTable<U>();
                            }
                            else
                            {
                                //param.SqlDbType = GetDbType(typeTemp);
                                param.Value = item.Value;
                            }

                            command.Parameters.Add(param);
                        }

                        DataTable dt = new DataTable();
                        dt.Load(command.ExecuteReader());
                        var data = dt.ConvertToIEnumerable<T>();

                        connection.Close();

                        return data;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion Base Exec StoredProc

        #region Lack Error Log Info

        /// <summary>
        /// Kiểm tra có kết nối được đến Database hay không
        /// </summary>
        /// <returns></returns>
        public bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(dbConnect.ConnectionString))
                {
                    conn.Open(); // throws if invalid
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Do not implement this method into new Involker
        /// </summary>
        public IEnumerable<T> ExecStoredProc<T>(string storeName) where T : new()
        {
            try
            {
                return ExecStoredProc<T>(appId, userId, storeName, new object[] { });
            }
            catch (NNPNException ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Do not implement this method into new Involker
        /// </summary>
        public IEnumerable<T> ExecStoredProc<T>(string storeName, object[] paramObj) where T : new()
        {
            try
            {
                return ExecStoredProc<T>(appId, userId, storeName, paramObj);
            }
            catch (NNPNException ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Do not implement this method into new Involker
        /// </summary>
        public IEnumerable<T> ExecStoredProc<T>(string storeName, object[] paramObj, IRowMapper<T> rowMapper) where T : new()
        {
            try
            {
                return ExecStoredProc<T>(appId, userId, storeName, paramObj, rowMapper);
            }
            catch (NNPNException ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Do not implement this method into new Involker
        /// </summary>
        public IEnumerable<T> ExecStoredProc<T>(string storeName, IRowMapper<T> rowMapper) where T : new()
        {
            try
            {
                return ExecStoredProc<T>(appId, userId, storeName, new object[] { }, rowMapper);
            }
            catch (NNPNException ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Do not implement this method into new Involker
        /// </summary>
        public IEnumerable<T> ExecStoredProc<T>(string storeName, object[] paramObj, IResultSetMapper<T> resultMapper) where T : new()
        {
            try
            {
                return ExecStoredProc<T>(appId, userId, storeName, paramObj, resultMapper);
            }
            catch (NNPNException ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Do not implement this method into new Involker
        /// </summary>
        public IEnumerable<T> ExecStoredProc<T>(string storeName, IResultSetMapper<T> resultMapper) where T : new()
        {
            try
            {
                return ExecStoredProc<T>(appId, userId, storeName, new object[] { }, resultMapper);
            }
            catch (NNPNException ex)
            {
                throw ex;
            }
        }

        #endregion Lack Error Log Info

        #region GenerateRowMapper

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TReturn">Store return object</typeparam>
        /// <typeparam name="TChild">Store return child object</typeparam>
        /// <param name="strMappedColumn">Column name with xml as child object</param>
        /// <param name="childType">Child object type</param>
        /// <returns></returns>
        protected IRowMapper<TReturn> GenerateRowMapper<TReturn, TChild>
            (string strMappedColumn, PropertyInfo childType)
            where TReturn : new()
            where TChild : new()
        {
            try
            {
                return MapBuilder<TReturn>.MapAllProperties()
                    .Map(childType)
                    .WithFunc(n => XMLHelpers.XMLToObject<TChild>(n, strMappedColumn))
                    .Build();
            }
            catch (InvalidOperationException ex)
            {
                throw new NNPNException(ErrorSeverity.Error,
                       ErrorCode.CouldNotExecuteQuery,
                       string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                       ex.Message,
                       ex.StackTrace);
            }
            catch (Exception ex)
            {
                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.UnknownError,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
        }

        /// <summary>
        /// Generate row mapper for 2 columns
        /// </summary>
        /// <typeparam name="TReturn"></typeparam>
        /// <typeparam name="TChild1">First mapped type of TReturn property</typeparam>
        /// <typeparam name="TChild2">Second mapped type of TReturn property</typeparam>
        /// <param name="strMappedColumn1">First type mapping column</param>
        /// <param name="childType1">First TReturn mapping property</param>
        /// <param name="strMappedColumn2">Second type mapping column</param>
        /// <param name="childType2">Second TReturn mapping property</param>
        /// <returns></returns>
        protected IRowMapper<TReturn> GenerateRowMapper<TReturn, TChild1, TChild2>
            (string strMappedColumn1, PropertyInfo childType1,
            string strMappedColumn2, PropertyInfo childType2)
            where TReturn : new()
            where TChild1 : new()
            where TChild2 : new()
        {
            try
            {
                return MapBuilder<TReturn>.MapAllProperties()
                    .Map(childType1)
                    .WithFunc(n => XMLHelpers.XMLToObject<TChild1>(n, strMappedColumn1))
                    .Map(childType2)
                    .WithFunc(n => XMLHelpers.XMLToObject<TChild2>(n, strMappedColumn2))
                    .Build();
            }
            catch (InvalidOperationException ex)
            {
                throw new NNPNException(ErrorSeverity.Error,
                       ErrorCode.CouldNotExecuteQuery,
                       string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                       ex.Message,
                       ex.StackTrace);
            }
            catch (Exception ex)
            {
                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.UnknownError,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
        }

        /// <summary>
        /// Generate row mapper for 3 columns
        /// </summary>
        /// <typeparam name="TReturn">Type that map to row result</typeparam>
        /// <typeparam name="TChild1">First mapped type of TReturn property</typeparam>
        /// <typeparam name="TChild2">Second mapped type of TReturn property</typeparam>
        /// <typeparam name="TChild3">Third mapped type of TReturn property</typeparam>
        /// <param name="strMappedColumn1">First type mapping column</param>
        /// <param name="childType1">First TReturn mapping property</param>
        /// <param name="strMappedColumn2">Second type mapping column</param>
        /// <param name="childType2">Second TReturn mapping property</param>
        /// <param name="strMappedColumn3">Third type mapping column</param>
        /// <param name="childType3">Third TReturn mapping property</param>
        /// <returns></returns>
        protected IRowMapper<TReturn> GenerateRowMapper<TReturn, TChild1, TChild2, TChild3>
          (string strMappedColumn1, PropertyInfo childType1,
          string strMappedColumn2, PropertyInfo childType2,
          string strMappedColumn3, PropertyInfo childType3)
            where TReturn : new()
            where TChild1 : new()
            where TChild2 : new()
            where TChild3 : new()
        {
            try
            {
                return MapBuilder<TReturn>.MapAllProperties()
                    .Map(childType1)
                    .WithFunc(n => XMLHelpers.XMLToObject<TChild1>(n, strMappedColumn1))
                    .Map(childType2)
                    .WithFunc(n => XMLHelpers.XMLToObject<TChild2>(n, strMappedColumn2))
                    .Map(childType3)
                    .WithFunc(n => XMLHelpers.XMLToObject<TChild3>(n, strMappedColumn3))
                    .Build();
            }
            catch (InvalidOperationException ex)
            {
                throw new NNPNException(ErrorSeverity.Error,
                       ErrorCode.CouldNotExecuteQuery,
                       string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                       ex.Message,
                       ex.StackTrace);
            }
            catch (Exception ex)
            {
                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.UnknownError,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
        }

        /// <summary>
        /// Generate row mapper for 4 columns
        /// </summary>
        /// <typeparam name="TReturn">The type of the return.</typeparam>
        /// <typeparam name="TChild1">The type of the child1.</typeparam>
        /// <typeparam name="TChild2">The type of the child2.</typeparam>
        /// <typeparam name="TChild3">The type of the child3.</typeparam>
        /// <typeparam name="TChild4">The type of the child4.</typeparam>
        /// <param name="strMappedColumn1">The string mapped column1.</param>
        /// <param name="childType1">The child type1.</param>
        /// <param name="strMappedColumn2">The string mapped column2.</param>
        /// <param name="childType2">The child type2.</param>
        /// <param name="strMappedColumn3">The string mapped column3.</param>
        /// <param name="childType3">The child type3.</param>
        /// <param name="strMappedColumn4">The string mapped column4.</param>
        /// <param name="childType4">The child type4.</param>
        /// <returns></returns>
        /// <created>12/8/2014 3:50 PM</created>
        protected IRowMapper<TReturn> GenerateRowMapper<TReturn, TChild1, TChild2, TChild3, TChild4>
          (string strMappedColumn1, PropertyInfo childType1,
          string strMappedColumn2, PropertyInfo childType2,
          string strMappedColumn3, PropertyInfo childType3,
          string strMappedColumn4, PropertyInfo childType4)
            where TReturn : new()
            where TChild1 : new()
            where TChild2 : new()
            where TChild3 : new()
            where TChild4 : new()
        {
            try
            {
                return MapBuilder<TReturn>.MapAllProperties()
                    .Map(childType1)
                    .WithFunc(n => XMLHelpers.XMLToObject<TChild1>(n, strMappedColumn1))
                    .Map(childType2)
                    .WithFunc(n => XMLHelpers.XMLToObject<TChild2>(n, strMappedColumn2))
                    .Map(childType3)
                    .WithFunc(n => XMLHelpers.XMLToObject<TChild3>(n, strMappedColumn3))
                    .Map(childType4)
                    .WithFunc(n => XMLHelpers.XMLToObject<TChild4>(n, strMappedColumn4))
                    .Build();
            }
            catch (InvalidOperationException ex)
            {
                throw new NNPNException(ErrorSeverity.Error,
                       ErrorCode.CouldNotExecuteQuery,
                       string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                       ex.Message,
                       ex.StackTrace);
            }
            catch (Exception ex)
            {
                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.UnknownError,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
        }

        protected IRowMapper<TReturn> GenerateRowMapper<TReturn, TChild1, TChild2, TChild3, TChild4, TChild5>
        (string strMappedColumn1, PropertyInfo childType1,
         string strMappedColumn2, PropertyInfo childType2,
         string strMappedColumn3, PropertyInfo childType3,
         string strMappedColumn4, PropertyInfo childType4,
         string strMappedColumn5, PropertyInfo childType5)
            where TReturn : new()
            where TChild1 : new()
            where TChild2 : new()
            where TChild3 : new()
            where TChild4 : new()
            where TChild5 : new()
        {
            try
            {
                return MapBuilder<TReturn>.MapAllProperties()
                    .Map(childType1)
                    .WithFunc(n => XMLHelpers.XMLToObject<TChild1>(n, strMappedColumn1))
                    .Map(childType2)
                    .WithFunc(n => XMLHelpers.XMLToObject<TChild2>(n, strMappedColumn2))
                    .Map(childType3)
                    .WithFunc(n => XMLHelpers.XMLToObject<TChild3>(n, strMappedColumn3))
                    .Map(childType4)
                    .WithFunc(n => XMLHelpers.XMLToObject<TChild4>(n, strMappedColumn4))
                    .Map(childType5)
                    .WithFunc(n => XMLHelpers.XMLToObject<TChild5>(n, strMappedColumn5))
                    .Build();
            }
            catch (InvalidOperationException ex)
            {
                throw new NNPNException(ErrorSeverity.Error,
                       ErrorCode.CouldNotExecuteQuery,
                       string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                       ex.Message,
                       ex.StackTrace);
            }
            catch (Exception ex)
            {
                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.UnknownError,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
        }

        protected IRowMapper<TReturn> GenerateRowMapper<TReturn, TChild1, TChild2, TChild3, TChild4, TChild5, TChild6>
               (string strMappedColumn1, PropertyInfo childType1,
                string strMappedColumn2, PropertyInfo childType2,
                string strMappedColumn3, PropertyInfo childType3,
                string strMappedColumn4, PropertyInfo childType4,
                string strMappedColumn5, PropertyInfo childType5,
                string strMappedColumn6, PropertyInfo childType6)
            where TReturn : new()
            where TChild1 : new()
            where TChild2 : new()
            where TChild3 : new()
            where TChild4 : new()
            where TChild5 : new()
            where TChild6 : new()
        {
            try
            {
                return MapBuilder<TReturn>.MapAllProperties()
                .Map(childType1)
                .WithFunc(n => XMLHelpers.XMLToObject<TChild1>(n, strMappedColumn1))
                .Map(childType2)
                .WithFunc(n => XMLHelpers.XMLToObject<TChild2>(n, strMappedColumn2))
                .Map(childType3)
                .WithFunc(n => XMLHelpers.XMLToObject<TChild3>(n, strMappedColumn3))
                .Map(childType4)
                .WithFunc(n => XMLHelpers.XMLToObject<TChild4>(n, strMappedColumn4))
                .Map(childType5)
                .WithFunc(n => XMLHelpers.XMLToObject<TChild5>(n, strMappedColumn5))
                .Map(childType6)
                .WithFunc(n => XMLHelpers.XMLToObject<TChild6>(n, strMappedColumn6))
                .Build();
            }
            catch (InvalidOperationException ex)
            {
                throw new NNPNException(ErrorSeverity.Error,
                       ErrorCode.CouldNotExecuteQuery,
                       string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                       ex.Message,
                       ex.StackTrace);
            }
            catch (Exception ex)
            {
                throw new NNPNException(ErrorSeverity.Error,
                    ErrorCode.UnknownError,
                    string.Format(ConstValue.ErrorSourceFormat, GetType().Name, MethodBase.GetCurrentMethod().Name),
                    ex.Message,
                    ex.StackTrace);
            }
        }

        /// <summary>
        /// Get property info of any type
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="lambda"></param>
        /// <returns></returns>
        protected PropertyInfo GetPropertyInfo<T>(Expression<Func<T, object>> lambda)
        {
            var member = lambda.Body as MemberExpression;
            return member.Member as PropertyInfo;
        }

        /// <summary>
        /// Get data from a IDataReader returned from ExecStoreProc to List object
        /// </summary>
        /// <typeparam name="TResult">Type that return after converting</typeparam>
        /// <param name="reader"></param>
        /// <returns></returns>
        private IEnumerable<TResult> MapSet<TResult>(IDataReader reader) where TResult : new()
        {
            PropertyInfo[] propertyInfos = typeof(TResult).GetProperties();

            while (reader.Read())
            {
                TResult tres = new TResult();
                foreach (var propertyInfo in propertyInfos)
                {
                    propertyInfo.SetValue(tres, reader.GetValue(reader.GetOrdinal(propertyInfo.Name)));
                }
                yield return tres;
            }
        }

        #endregion GenerateRowMapper

        #region Log Exception

        /// <summary>
        /// Insert error content into db
        /// </summary>
        /// <param name="param">string log message</param>
        public void InsertRuntimeLogging(string appId, string userId, string content)
        {
            if (IsEnableWriteLog)
            {
                try
                {
                    dbConnect.ExecuteNonQuery("WebAd_Shared_InsertRuntimeErrorLog", new object[] { content, appId, userId });
                }
                catch (Exception ex)
                {
                    ex.Source = "Source Error: \r\n" + content + "\r\n" + ex.Source;
                    CommonLogger.WriteLog(ex, SystemLogSource.DatabaseConnection);
                }
            }
        }

        /// <summary>
        /// Insert error content into db
        /// </summary>
        /// <param name="storeName"></param>
        /// <param name="paramObj"></param>
        /// <param name="errorMessage"></param>
        public void InsertRuntimeErrorBDLog(string storeName, object[] paramObj, string errorMessage)
        {
            if (IsEnableWriteLog)
            {
                try
                {
                    string strParams = string.Empty;
                    foreach (var item in paramObj)
                    {
                        if (string.IsNullOrEmpty(strParams))
                        {
                            strParams = ConvertParamToString(item);
                        }
                        else
                        {
                            strParams += ", " + ConvertParamToString(item);
                        }
                    }

                    var param = new object[] { "Lỗi stored procedure: " + storeName, storeName + " " + strParams + "" + errorMessage };
                    dbConnect.ExecuteNonQuery("WebAd_Shared_InsertRuntimeErrorBDLog", param);
                }
                catch (Exception ex)
                {
                    ex.Source = "Source Error: \r\n" + errorMessage + "\r\n" + ex.Source;
                    CommonLogger.WriteLog(ex, SystemLogSource.DatabaseConnection);
                }
            }
        }

        /// <summary>
        /// Convert store param to string
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private string ConvertParamToString(object item)
        {
            if (item == null)
                return "NULL";
            else
                return "N'" + item.ToString() + "'";
        }

        /// <summary>
        /// Build message string from a exception
        /// </summary>
        /// <param name="ex">Exception</param>
        /// <returns></returns>
        public static string ExceptionToMessage(Exception ex)
        {
            return DateTime.Now.ToString()
                + "\r\n Message: \r\n\t" + ex.Message
                + "\r\n StackTrace: \r\n\t" + ex.StackTrace
                + "\r\n Source: \r\n\t" + ex.Source;
        }

        /// <summary>
        /// Build message string from a RedisSystemException
        /// </summary>
        /// <param name="ex">RedisSystemException</param>
        /// <returns></returns>
        public static string ExceptionToMessage(NNPNException aex)
        {
            return DateTime.Now.ToString()
                + "\r\n UserMessage: \r\n\t" + aex.UserMessage
                + "\r\n Message: \r\n\t" + aex.Message
                + "\r\n ErrorDescription: \r\n\t" + aex.ErrorDescription
                + "\r\n StackTrace: \r\n\t" + aex.StackTrace
                + "\r\n ErrorStackTrace: \r\n\t" + aex.ErrorStackTrace
                + "\r\n Source: \r\n\t" + aex.ErrorSource;
        }

        #endregion Log Exception

        protected T XmlToObject<T>(IDataRecord data, string colName) where T : new()
        {
            try
            {
                string xmlStr = data.GetString(data.GetOrdinal(colName));
                XmlSerializer serializer = new XmlSerializer(typeof(T));
                StringReader rdr = new StringReader(xmlStr);
                T ret = (T)serializer.Deserialize(rdr);

                return ret;
            }
            catch
            {
                return default(T);
            }
        }
    }
}