using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace NNPN.Framework.Extensions
{
    public static class ClientExtention
    {
        private static void AddAuthorBearerTokenHeader(HttpClient client, string token)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public static async Task<TResult> Post<TResult, TParams>(string requestUri, TParams model, string partnerId = "")
        {
            try
            {
                using (var client = new HttpClient())
                {
                    try
                    {
                        //AddCOMBHeader(client, partnerId);
                        if (requestUri.StartsWith("https://"))
                        {
                            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                        }
                        AddAuthorBearerTokenHeader(client, "CommonUtils.OCB_BEARER_AUTH_TOKEN");

                        var myContent = JsonConvert.SerializeObject(model);
                        var data = new StringContent(myContent, Encoding.UTF8, "application/json");
                        var response = await client.PostAsync(requestUri, data);
                        if (response != null && response.Content != null)
                        {
                            var responseStr = await response.Content.ReadAsStringAsync();
                            return JsonConvert.DeserializeObject<TResult>(responseStr);
                        }
                    }
                    catch (System.Exception ex)
                    {
                        return default(TResult);
                    }
                };
            }
            catch (Exception ex)
            {
                throw;
            }

            return default(TResult);
        }
    }
}