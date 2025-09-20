using AzureServiceProject.Common.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace AzureServiceProject.Common.CommonExternalAPI
{
    public class ApiRequestHandler
    {
        public static async Task<APIResponse> CallApiAsync(string url, HttpMethod method, string? body = default, Dictionary<string, string>? header = default, string? authType = null, Dictionary<string, string>? queryParams = null, bool IsSoapRequest = false)
        {
            APIResponse apiresponse = new APIResponse();

            var httpClientHandler = new HttpClientHandler();
            httpClientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;

            using HttpClient _client = new HttpClient(httpClientHandler);
            _client.Timeout = TimeSpan.FromMinutes(40);

            var request = new HttpRequestMessage
            {
                Method = method
            };
            if (queryParams != null && queryParams.Count > 0)
            {
                var uriBuilder = new UriBuilder(url);
                var query = HttpUtility.ParseQueryString(uriBuilder.Query);
                foreach (var kvp in queryParams)
                {
                    query[kvp.Key] = kvp.Value;
                }
                uriBuilder.Query = query.ToString();
                request.RequestUri = uriBuilder.Uri;
            }
            else
                request.RequestUri = new Uri(url);

            if (header != null)
            {
                foreach (var kvp in header)
                {
                    request.Headers.Add(kvp.Key, kvp.Value);
                }
            }

            if (method != HttpMethod.Get && !string.IsNullOrEmpty(body) && !IsSoapRequest)
            {
                request.Content = new StringContent(body, Encoding.UTF8, "application/json");
            }

            if (method != HttpMethod.Get && !string.IsNullOrEmpty(body) && IsSoapRequest)
            {
                request.Content = new StringContent(body, Encoding.UTF8, "application/soap+xml");
            }
            var response = await _client.SendAsync(request);

            apiresponse.StatusCode = response.StatusCode;
            if (response.IsSuccessStatusCode)
            {
                apiresponse.StatusMsg = "SUCCESS";
                // Read the content as a string
                string responseContent = await response.Content.ReadAsStringAsync();
                apiresponse.Response = responseContent;
            }
            else
            {
                apiresponse.StatusMsg = "FAILURE";

                if (response?.Content != null)
                {
                    apiresponse.ErrorMsg = response.ReasonPhrase;
                    string? contentEncoding = response.Content.Headers.ContentEncoding.FirstOrDefault();
                    string? contentType = response.Content.Headers.ContentType?.MediaType;

                    if (!string.IsNullOrEmpty(contentEncoding) && contentEncoding.Contains("gzip", StringComparison.OrdinalIgnoreCase))
                    {
                        // Decompress GZIP content
                        using var responseStream = await response.Content.ReadAsStreamAsync();
                        using var decompressionStream = new System.IO.Compression.GZipStream(responseStream, System.IO.Compression.CompressionMode.Decompress);
                        using var reader = new StreamReader(decompressionStream, Encoding.UTF8);
                        apiresponse.Response = await reader.ReadToEndAsync();
                    }
                    else
                    {
                        apiresponse.Response = await response.Content.ReadAsStringAsync();
                    }

                }
                else
                {
                    apiresponse.ErrorMsg = "something went wrong in API call";

                }

            }
            return apiresponse;


        }
    }
}
