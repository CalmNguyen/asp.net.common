using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Data.Common;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Transactions;
using Dapper;
using NNPN.Framework.Extensions;
using NNPN.Framework.Helpers;
using NNPN.Framework.Helpers.Extensions;
using static Dapper.SqlMapper;
using NNPN.Framework.Models.DataBaseUdt;
using NNPN.Framework.Models;

namespace NNPN.Framework.Internal.Data
{
    /// <summary>
    /// Service dùng chung cho kết nối với SqlServer
    /// </summary>
    /// <created>18/02/2018</created>
    public class BaseSqlAsyncExecute
    {
        private string _connStr { get; set; }

        private string _combConnIdentityStr { get; set; }

        private string _combToken { get; set; }

        public SqlConnection Connection => new SqlConnection(_connStr);

        public SqlConnection ConnectionIdentity => new SqlConnection(_combConnIdentityStr);

        public BaseSqlAsyncExecute(string connKey)
        {
            _connStr = AppHelpers.GetConnectString(connKey);
        }

        public BaseSqlAsyncExecute(string destConnKey, string connIdentityKey, string tokenKey)
        {
            _connStr = AppHelpers.GetConnectString(destConnKey);
            _combConnIdentityStr = AppHelpers.GetConnectString(connIdentityKey);
            _combToken = AppHelpers.GetAppSetting(tokenKey);
        }

        public bool TestConnection()
        {
            try
            {
                using (IDbConnection dbConnection = Connection)
                {
                    dbConnection.Open();
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<T>> ExecStoredProcAsync<T>(string storeName) where T : new()
        {
            return await ExecStoredProcAsync<T>(storeName, new { });
        }

        public async Task<List<T>> ExecStoredProcAsync<T>(string storeName, object paramObj, int commandTimeOut = 120) where T : new()
        {
                using SqlConnection conn = Connection;
                SqlConnection sqlConnection = conn;
                sqlConnection.Credential = await GetCombCredential();
                conn.Open();
            if (Transaction.Current != null)
                {
                    conn.EnlistTransaction(Transaction.Current);
                }

            IEnumerable<T?> enumerable = await SqlMapper.QueryAsync<T?>(conn, storeName, paramObj.ToLowerProperties(), null, null, (CommandType?)CommandType.StoredProcedure);
                return enumerable.IsNotNullAndNotEmpty() ? enumerable.ToList() : new List<T>();
            }

        public async Task<T?> ExecStoredProcFirstOrDefaultAsync<T>(string storeName, object paramObj, int commandTimeOut = 120) where T : new()
        {
                using SqlConnection conn = Connection;
                SqlConnection sqlConnection = conn;
                sqlConnection.Credential = await GetCombCredential();
                conn.Open();
            if (Transaction.Current != null)
                {
                    conn.EnlistTransaction(Transaction.Current);
                }
            T? result = await SqlMapper.QueryFirstOrDefaultAsync<T?>(conn, storeName, paramObj.ToLowerProperties(), null, null, (CommandType?)CommandType.StoredProcedure);
            return result == null ? default : result;
            }

        public async Task<List<T>> ExecStoredProcListChildAsync<T, TListChild>(string storeName, object paramObj, int commandTimeOut = 120) where T : new()
        {
            SqlMapper.AddTypeHandler(typeof(TListChild), (ITypeHandler)(object)new JsonTypeHandler());
            return await ExecStoredProcAsync<T>(storeName, paramObj, commandTimeOut);
        }

        public async Task<List<T>> ExecStoredProcListChildAsync<T, TListChild, TListChild2>(string storeName, object paramObj, int commandTimeOut = 120) where T : new()
        {
            SqlMapper.AddTypeHandler(typeof(TListChild), (ITypeHandler)(object)new JsonTypeHandler());
            SqlMapper.AddTypeHandler(typeof(TListChild2), (ITypeHandler)(object)new JsonTypeHandler());
            return await ExecStoredProcAsync<T>(storeName, paramObj, commandTimeOut);
        }

        public async Task<List<T>> ExecStoredProcListChildAsync<T, TListChild, TListChild2, TListChild3>(string storeName, object paramObj, int commandTimeOut = 120) where T : new()
        {
            SqlMapper.AddTypeHandler(typeof(TListChild), (ITypeHandler)(object)new JsonTypeHandler());
            SqlMapper.AddTypeHandler(typeof(TListChild2), (ITypeHandler)(object)new JsonTypeHandler());
            SqlMapper.AddTypeHandler(typeof(TListChild3), (ITypeHandler)(object)new JsonTypeHandler());
            return await ExecStoredProcAsync<T>(storeName, paramObj, commandTimeOut);
        }

        public async Task<List<T>> ExecStoredProcListChildAsync<T, TListChild, TListChild2, TListChild3, TListChild4>(string storeName, object paramObj, int commandTimeOut = 120) where T : new()
        {
            SqlMapper.AddTypeHandler(typeof(TListChild), (ITypeHandler)(object)new JsonTypeHandler());
            SqlMapper.AddTypeHandler(typeof(TListChild2), (ITypeHandler)(object)new JsonTypeHandler());
            SqlMapper.AddTypeHandler(typeof(TListChild3), (ITypeHandler)(object)new JsonTypeHandler());
            SqlMapper.AddTypeHandler(typeof(TListChild4), (ITypeHandler)(object)new JsonTypeHandler());
            return await ExecStoredProcAsync<T>(storeName, paramObj, commandTimeOut);
        }

        public async Task<T> ExecScalarAsync<T>(string storeName)
        {
            return await ExecScalarAsync<T>(storeName, new { });
        }

        public async Task<T> ExecScalarAsync<T>(string storeName, object paramObj)
        {
            try
            {
                using SqlConnection conn = Connection;
                conn.Open();
                if (Transaction.Current != (Transaction)null)
                {
                    conn.EnlistTransaction(Transaction.Current);
                }

                return await SqlMapper.ExecuteScalarAsync<T>((IDbConnection)conn, storeName, paramObj.ToLowerProperties(), (IDbTransaction)null, (int?)null, (CommandType?)CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<T> ExecStoredProc<T, U>(string storeName, Dictionary<string, object> paramObj) where T : new()
        {
            try
            {
                using SqlConnection sqlConnection = new SqlConnection(Connection.ConnectionString);
                if (sqlConnection.State != ConnectionState.Open)
                {
                    sqlConnection.Open();
                }

                using SqlCommand sqlCommand = new SqlCommand(storeName, sqlConnection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter = null;
                Type type = null;
                foreach (KeyValuePair<string, object> item in paramObj)
                {
                    sqlParameter = new SqlParameter();
                    type = (item.Value.IsNotNull() ? item.Value.GetType() : typeof(string));
                    sqlParameter.ParameterName = item.Key;
                    if (type == typeof(List<udtId>))
                    {
                        sqlParameter.SqlDbType = SqlDbType.Structured;
                        sqlParameter.Value = (item.Value as List<udtId>).ToDataTable();
                    }
                    else if (type == typeof(List<udtString>))
                    {
                        sqlParameter.SqlDbType = SqlDbType.Structured;
                        sqlParameter.Value = (item.Value as List<udtString>).ToDataTable();
                    }
                    else if (type == typeof(List<U>))
                    {
                        sqlParameter.SqlDbType = SqlDbType.Structured;
                        sqlParameter.Value = (item.Value as List<U>).ToDataTable();
                    }
                    else
                    {
                        sqlParameter.Value = item.Value;
                    }

                    sqlCommand.Parameters.Add(sqlParameter);
                }

                DataTable dataTable = new DataTable();
                dataTable.Load(sqlCommand.ExecuteReader());
                IEnumerable<T> result = dataTable.ConvertToIEnumerable<T>();
                sqlConnection.Close();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private async Task<SqlCredential> GetCombCredential()
        {
            if (!string.IsNullOrEmpty(_combConnIdentityStr))
            {
                try
                {
                    using SqlConnection conn = ConnectionIdentity;
                    conn.Open();
                    if (Transaction.Current != (Transaction)null)
                    {
                        conn.EnlistTransaction(Transaction.Current);
                    }

                    var obj = new
                    {
                        Token = _combToken
                    };
                    IdentityLoginModel identityLoginModel = await SqlMapper.QueryFirstOrDefaultAsync<IdentityLoginModel>((IDbConnection)conn, "get_identity_login_v2", obj.ToLowerProperties(), (IDbTransaction)null, (int?)null, (CommandType?)CommandType.StoredProcedure);
                    if (identityLoginModel != null)
                    {
                        string text = DecryptCombined(identityLoginModel.EncryptedLoginPass, Hash(_combToken.ToString()) + identityLoginModel.Nonce);
                        SecureString securePass = new SecureString();
                        text.ToCharArray().ToList().ForEach(delegate (char c)
                        {
                            securePass.AppendChar(c);
                        });
                        securePass.MakeReadOnly();
                        return new SqlCredential(identityLoginModel.LoginUser, securePass);
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return null;
        }

        private string Hash(string input)
        {
            using SHA1Managed sHA1Managed = new SHA1Managed();
            byte[] array = sHA1Managed.ComputeHash(Encoding.UTF8.GetBytes(input));
            StringBuilder stringBuilder = new StringBuilder(array.Length * 2);
            byte[] array2 = array;
            foreach (byte b in array2)
            {
                stringBuilder.Append(b.ToString("X2"));
            }

            return stringBuilder.ToString();
        }

        private string DecryptCombined(string FromSql, string Password)
        {
            byte[] bytes = Encoding.Unicode.GetBytes(Password);
            FromSql = FromSql.Substring(2);
            int num = BitConverter.ToInt32(StringToByteArray(FromSql.Substring(0, 8)), 0);
            byte[] array = null;
            HashAlgorithm hashAlgorithm = null;
            SymmetricAlgorithm symmetricAlgorithm = null;
            int count = ((num == 1) ? 16 : 32);
            switch (num)
            {
                case 1:
                    hashAlgorithm = SHA1.Create();
                    symmetricAlgorithm = TripleDES.Create();
                    symmetricAlgorithm.IV = StringToByteArray(FromSql.Substring(8, 16));
                    array = StringToByteArray(FromSql.Substring(24));
                    break;
                case 2:
                    hashAlgorithm = SHA256.Create();
                    symmetricAlgorithm = Aes.Create();
                    symmetricAlgorithm.IV = StringToByteArray(FromSql.Substring(8, 32));
                    array = StringToByteArray(FromSql.Substring(40));
                    break;
                default:
                    throw new Exception("Unsupported encryption");
            }

            symmetricAlgorithm.Padding = PaddingMode.PKCS7;
            symmetricAlgorithm.Mode = CipherMode.CBC;
            hashAlgorithm.TransformFinalBlock(bytes, 0, bytes.Length);
            symmetricAlgorithm.Key = hashAlgorithm.Hash.Take(count).ToArray();
            byte[] array2 = symmetricAlgorithm.CreateDecryptor().TransformFinalBlock(array, 0, array.Length);
            BitConverter.ToInt16(array2, 6);
            if (BitConverter.ToUInt32(array2, 0) != 3131961357u)
            {
                throw new Exception("Decrypt failed");
            }

            byte[] array3 = array2.Skip(8).ToArray();
            if (Array.IndexOf(array3, (byte)0) == -1)
            {
                return Encoding.UTF8.GetString(array3);
            }

            return Encoding.Unicode.GetString(array3);
        }

        private byte[] StringToByteArray(string hex)
        {
            return (from x in Enumerable.Range(0, hex.Length)
                    where x % 2 == 0
                    select Convert.ToByte(hex.Substring(x, 2), 16)).ToArray();
        }


    }
}