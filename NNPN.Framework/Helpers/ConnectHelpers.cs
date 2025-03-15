using System.ComponentModel;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net;
using System.Text;
using Newtonsoft.Json;
using NNPN.Framework.Helpers.Extensions;
using System.Xml.Serialization;

namespace NNPN.Framework.Helpers
{
    public enum AuthorizationType
    {
        [Description("Bearer")]
        Bearer,
        [Description("Basic")]
        Basic,
    }

    public class ConnectHelpers
    {
        protected async Task<Tuple<string, string, HttpStatusCode?, TimeSpan>> putAsync<TParams>(
            string urlAction, TParams model, string functionName, string transactionId,
            string token = "", List<string> ignores = null, string baseUrl = "", bool skipNull = false
        ) {
            var client = new HttpClient();
            var urlApi = $"{baseUrl}{urlAction}";
            if (urlApi.StartsWith("https://"))
            {
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            }
            AddAuthorizationHeader(client, token, AuthorizationType.Bearer);
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            var strRequest = GetContentJsonModel(model, ignores, skipNull);
            var data = new StringContent(strRequest, Encoding.UTF8, "application/json");
            Stopwatch sw = Stopwatch.StartNew();
            var response = await client.PutAsync(urlApi, data);
            sw.Stop();
            string strResponse = null;
            if (response != null && response.Content != null)
            {
                strResponse = await response.Content.ReadAsStringAsync();
            }
            return new Tuple<string, string, HttpStatusCode?, TimeSpan>(strRequest, strResponse, response?.StatusCode, sw.Elapsed);
        }

        protected async Task<Tuple<string, string, HttpStatusCode?, TimeSpan>> postAsync<TParams>(
            string urlAction, TParams model, string functionName, string transactionId,
            string token = "", List<string> ignores = null, string baseUrl = "", bool skipNull = false
        ) {
            var client = new HttpClient();
            var urlApi = $"{baseUrl}{urlAction}";
            if (urlApi.StartsWith("https://"))
            {
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            }
            AddAuthorizationHeader(client, token, AuthorizationType.Bearer);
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

        protected async Task<Tuple<string, string, HttpStatusCode?, TimeSpan>> postFormAsync(
            string urlAction, Dictionary<string, string> model, string functionName, string transactionId,
            string token = "", List<string> ignores = null, string baseUrl = "", bool skipNull = false
        ) {
            var client = new HttpClient();
            var urlApi = $"{baseUrl}{urlAction}";
            if (urlApi.StartsWith("https://"))
            {
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            }
            AddAuthorizationHeader(client, token, AuthorizationType.Bearer);
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var strRequest = JsonConvert.SerializeObject(model);
            //var data = new StringContent(strRequest, Encoding.UTF8, "application/json");
            Stopwatch sw = Stopwatch.StartNew();
            var response = await client.PostAsync(urlApi, new FormUrlEncodedContent(model));
            sw.Stop();
            string strResponse = null;
            if (response != null && response.Content != null)
            {
                strResponse = await response.Content.ReadAsStringAsync();
            }
            return new Tuple<string, string, HttpStatusCode?, TimeSpan>(strRequest, strResponse, response?.StatusCode, sw.Elapsed);
        }

        protected async Task<TResult> Post<TResult, TParams>(
            string requestUri, TParams model, string token, bool skipNull = false, AuthorizationType authenType = AuthorizationType.Bearer
        ) {
            var client = new HttpClient();
            var responseStr = "";
            if (requestUri.StartsWith("https://"))
            {
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            }
            try
            {
                AddAuthorizationHeader(client, token, authenType);
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

                var myContent = skipNull ? JsonConvert.SerializeObject(
                    model,
                    Formatting.Indented,
                    new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }
                ) : JsonConvert.SerializeObject(model);

                var data = new StringContent(myContent, Encoding.UTF8, "application/json");
                var response = await client.PostAsync(requestUri, data);
                if (response?.Content != null)
                {
                    responseStr = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<TResult>(responseStr);
                }
            } catch (Exception ex)
            {
                //FileLogger.WriteLog(ex.ToString(), nameof(Post) + "_Ex");
                return default;
            }

            return default;
        }

        protected async Task<Tuple<string, string, HttpStatusCode?, TimeSpan>> postXmlAsync(
            string urlAction, string strRequest, string token = "", string baseUrl = "", bool isHeaderAction = false, string headerAction = ""
        ) {
            var client = new HttpClient();
            var urlApi = $"{baseUrl}{urlAction}";
            if (urlApi.StartsWith("https://"))
            {
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            }
            if (!isHeaderAction)
            {
                AddAuthorizationHeader(client, token, AuthorizationType.Bearer);
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            }

            var data = new StringContent(strRequest, Encoding.UTF8, "text/xml");
            if (isHeaderAction && headerAction.IsNotNullAndNotEmpty())
            {
                AddHeaderAction(data, headerAction);
            }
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

        protected string GetQueryString(object obj) {
            if (obj.IsNull())
                return "";

            var properties = from p in obj.GetType().GetProperties()
                             where p.GetValue(obj, null) != null
                             select p.Name + "=" + WebUtility.UrlEncode(p.GetValue(obj, null).ToString());

            return string.Join("&", properties.ToArray());
        }

        protected string GetContentJsonModel<TParams>(TParams model, List<string> ignores, bool skipNull) {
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
                    return JsonConvert.SerializeObject(model, serializerRequestSettings);
                }
                if (skipNull)
                {
                    return JsonConvert.SerializeObject(
                        model, Formatting.Indented, new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore
                        }
                    );
                }
                return JsonConvert.SerializeObject(model);
            }
            return myContent;
        }

        protected string GetContentXmlModel<TParams>(TParams model, XmlSerializerNamespaces namespaces) {
            var myContent = string.Empty;
            if (model?.IsNotNull() == true)
            {
                if (namespaces == null)
                    namespaces = new XmlSerializerNamespaces();

                XmlSerializer ser = new XmlSerializer(typeof(TParams));

                string result = string.Empty;

                using (MemoryStream memStm = new MemoryStream())
                {
                    ser.Serialize(memStm, model, namespaces);

                    memStm.Position = 0;
                    result = new StreamReader(memStm).ReadToEnd();
                }

                return result;
            }

            return myContent;
        }

        protected async Task<Tuple<string, string, HttpStatusCode?, TimeSpan>> getAsync<TParams>(string urlAction, TParams model, string functionName, string transactionId, string token = "", List<string> ignores = null, string baseUrl = "", bool skipNull = false) {
            var client = new HttpClient();
            var urlApi = $"{baseUrl}{urlAction}";
            if (urlApi.StartsWith("https://"))
            {
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            }
            AddAuthorizationHeader(client, token, AuthorizationType.Bearer);

            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            var myContent = GetQueryString(model);
            Stopwatch sw = Stopwatch.StartNew();
            var response = await client.GetAsync($"{baseUrl}{urlAction}?{myContent}");
            sw.Stop();
            string strResponse = null;
            if (response != null && response.Content != null)
            {
                strResponse = await response.Content.ReadAsStringAsync();
            }
            return new Tuple<string, string, HttpStatusCode?, TimeSpan>(myContent, strResponse, response?.StatusCode, sw.Elapsed);
        }

        protected async Task<TResult> Get<TResult, TResultMessage, TParams>(
            string urlAction, TParams model, string functionName, string transactionId,
            string token = "", List<string> ignores = null, string baseUrl = ""
        ) {
            var client = new HttpClient();
            var myContent = GetQueryString(model);
            var urlApi = $"{baseUrl}{urlAction}?{myContent}";
            if (urlApi.StartsWith("https://"))
            {
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                ServicePointManager.SecurityProtocol =
                    SecurityProtocolType.Ssl3
                    | SecurityProtocolType.Tls
                    | SecurityProtocolType.Tls11
                    | SecurityProtocolType.Tls12;
            }
            AddAuthorizationHeader(client, token, AuthorizationType.Bearer);
            try
            {
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                Stopwatch sw = Stopwatch.StartNew();
                var response = await client.GetAsync(urlApi);
                if (response?.Content != null)
                {
                    var responseStr = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<TResult>(responseStr);
                }
            } catch (Exception ex)
            {
                return default;
            }
            return default;
        }

        /// <summary>
        /// add header
        /// </summary>
        /// <param name="client">current http client</param>
        /// <param name="authorization">Token or UserName:Password</param>
        /// <param name="authenType">AuthorizationHeaderType</param>
        protected virtual void AddAuthorizationHeader(HttpClient client, string authorization, AuthorizationType authenType) {
            switch (authenType)
            {
                case AuthorizationType.Bearer:
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                            AuthorizationType.Bearer.GetDescription(), authorization
                        );
                        break;
                    }
                case AuthorizationType.Basic:
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                            AuthorizationType.Basic.GetDescription(), Convert.ToBase64String(authorization.ToBytes())
                        );
                        break;
                    }
                default:
                    break;
            }
        }
        protected virtual void AddHeaderAction(StringContent httpContent, string headerAction) {
            httpContent.Headers.Add("SOAPAction", headerAction);
        }

    }
}
