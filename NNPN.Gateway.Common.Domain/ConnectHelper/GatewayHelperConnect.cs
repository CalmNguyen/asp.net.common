using Newtonsoft.Json;
using NNPN.Framework.Helpers.Extensions;
using NNPN.Framework.Helpers;
using System.Diagnostics;
using System.Net;
using System.Text;
using NNPN.Gateway.Common.Domain.Models.Logs;

namespace NNPN.Framework.ConnectHelper
{
    public class GatewayHelperConnect
    {
        private const int TRY_COUNT_MAX_DEFAULT = 1;
        protected virtual async Task<Tuple<List<TLog>, TResponse>> CallApiAsync<TRequest, TLog,TResponse>(string method, TRequest request, string actionUrl, string baseUrl, string transactionId = "", int tryCountMax = TRY_COUNT_MAX_DEFAULT, List<string> ignores = null, bool skipNull = false) where TLog : LogRequestBase, new()
        {
            var resultTuple = await SendAsync<TResponse, TLog, TRequest>(
                method,
                actionUrl,
                baseUrl,
                request,
                transactionId,
                tryCountMax,
                ignores,
                skipNull
            );

            return resultTuple;
        }
        protected virtual bool IsSuccessfulStatusCode(HttpStatusCode? statusCode)
        {
            return statusCode == HttpStatusCode.OK;
        }
        protected virtual bool IsRetryAllowed(HttpStatusCode? statusCode)
        {
            return statusCode == HttpStatusCode.Unauthorized;
        }
        protected virtual void AddToListLog<TLog>(List<TLog> listResultLog,
                                          string transactionId,
                                          Tuple<string, string, HttpStatusCode?, TimeSpan> resultTuple) where TLog : LogRequestBase, new()
        {
            listResultLog.Add(new TLog
            {
                TransactionId = transactionId,
                RequestData = resultTuple?.Item1,
                ResponseData = resultTuple?.Item2,
                ResponseCode = resultTuple?.Item3?.ToInt32() ?? 500,
                Message = resultTuple?.Item3?.ToString(),
                Duration = resultTuple?.Item4 ?? TimeSpan.Zero
            });
        }

        private async Task<Tuple<List<TLog>, TResponse>> SendAsync<TResponse, TLog, TRequest>(
            string method,
            string urlAction,
            string baseUrl,
            TRequest model,
            string transactionId,
            int tryCountMax = TRY_COUNT_MAX_DEFAULT,
            List<string> ignores = null,
            bool skipNull = false) where TLog : LogRequestBase, new()
        {
            var result = default(TResponse);
            var listResultLog = new List<TLog>();
            for (int i = 0; i < tryCountMax; i++)
            {
                var resultTuple = default(Tuple<string, string, HttpStatusCode?, TimeSpan>);
                try
                {
                    switch (method.ToUpper())
                    {
                        case "GET":
                            resultTuple = await getAsync(urlAction, model, ignores, baseUrl, skipNull);
                            break;

                        case "POST":
                            resultTuple = await postAsync(urlAction, model, ignores, baseUrl, skipNull);
                            break;
                        default:
                            break;
                    }

                    AddToListLog(listResultLog, transactionId, resultTuple);

                    if (resultTuple.IsNotNull())
                    {
                        string strResponse = resultTuple.Item2;
                        if (strResponse.IsNotNullAndNotEmpty() && IsSuccessfulStatusCode(resultTuple.Item3))
                        {
                            result = JsonConvert.DeserializeObject<TResponse>(strResponse);
                            return new Tuple<List<TLog>, TResponse>(listResultLog, result);
                        }
                    }
                }
                catch (Exception ex)
                {
                    listResultLog.Add(new TLog
                    {
                        TransactionId = transactionId,
                        RequestData = resultTuple?.Item1,
                        ResponseData = resultTuple?.Item2,
                        ResponseCode = resultTuple?.Item3?.ToInt32() ?? 500,
                        Message = ex.Message,
                        Duration = resultTuple?.Item4 ?? TimeSpan.Zero
                    });
                }

                if (IsRetryAllowed(resultTuple?.Item3))
                    break;
            }
            return new Tuple<List<TLog>, TResponse>(listResultLog, result);
        }
        private async Task<Tuple<string, string, HttpStatusCode?, TimeSpan>> postAsync<TParams>(string urlAction, TParams model, List<string> ignores = null, string baseUrl = "", bool skipNull = false)
        {
            var client = new HttpClient();
            var urlApi = $"{baseUrl}{urlAction}";
            if (urlApi.StartsWith("https://"))
            {
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                ServicePointManager.SecurityProtocol = SecurityProtocolType.SystemDefault;
            }
            BuildHeader(client);
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            var strRequest = GetContentJsonModel(model, ignores, skipNull);
            var data = new StringContent(strRequest, Encoding.UTF8, "application/json");
            Stopwatch sw = Stopwatch.StartNew();
            var response = await client.PostAsync(urlApi, data);
            sw.Stop();
            string strResponse = null;
            if (response != null && response.Content != null)
            {
                strResponse = await response.Content.ReadAsStringAsync();
            }
            return new Tuple<string, string, HttpStatusCode?, TimeSpan>(strRequest, strResponse, response?.StatusCode, sw.Elapsed);
        }
        private string GetQueryString(object obj)
        {
            if (obj.IsNull())
                return "";

            var properties = from p in obj.GetType().GetProperties()
                             where p.GetValue(obj, null) != null
                             select p.Name + "=" + WebUtility.UrlEncode(p.GetValue(obj, null).ToString());

            return string.Join("&", properties.ToArray());
        }
        private string GetContentJsonModel<TParams>(TParams model, List<string> ignores, bool skipNull)
        {
            var myContent = string.Empty;
            if (model?.IsNotNull() == true)
            {
                if (ignores.IsNotNullAndNotEmpty())
                {
                    var jsonRequestResolver = new PropertyRenameAndIgnoreSerializerContractResolver();
                    ignores.ForEach(ignor =>
                    {
                        jsonRequestResolver.IgnoreProperty(typeof(TParams), ignor);
                    });

                    var serializerRequestSettings = new JsonSerializerSettings
                    {
                        ContractResolver = jsonRequestResolver
                    };
                    myContent = JsonConvert.SerializeObject(model, serializerRequestSettings);
                }
                if (skipNull)
                {
                    myContent = JsonConvert.SerializeObject(
                        model, Formatting.Indented, new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore
                        }
                    );
                }
                myContent = JsonConvert.SerializeObject(model);
            }
            return myContent;
        }
        private async Task<Tuple<string, string, HttpStatusCode?, TimeSpan>> getAsync<TParams>(string urlAction, TParams model, List<string> ignores = null, string baseUrl = "", bool skipNull = false)
        {
            var client = new HttpClient();
            var urlApi = $"{baseUrl}{urlAction}";
            if (urlApi.StartsWith("https://"))
            {
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                ServicePointManager.SecurityProtocol = SecurityProtocolType.SystemDefault;
            }
            BuildHeader(client);
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            var myContent = GetQueryString(model);
            Stopwatch sw = Stopwatch.StartNew();
            string fullUrl = "";
            if (myContent.IsNotNullAndNotEmpty())
            {
                fullUrl = $"{baseUrl}{urlAction}?{myContent}";
            }
            else
            {
                fullUrl = $"{baseUrl}{urlAction}";
            }
            var response = await client.GetAsync(fullUrl);
            sw.Stop();
            string strResponse = null;
            if (response != null && response.Content != null)
            {
                strResponse = await response.Content.ReadAsStringAsync();
            }
            return new Tuple<string, string, HttpStatusCode?, TimeSpan>(myContent, strResponse, response?.StatusCode, sw.Elapsed);
        }
        protected virtual void BuildHeader(HttpClient client)
        {
        }
    }
}
