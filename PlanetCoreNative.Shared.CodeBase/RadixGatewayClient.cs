using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Authentication;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PlanetCoreNative.Shared.CodeBase
{
    public class RadixGatewayClient
    {
        private HttpClient client = new HttpClient();
        public RadixGatewayClient(string gatewayUrl)
        {
            client.BaseAddress = new Uri(gatewayUrl);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            client.Timeout = new TimeSpan(1, 0, 0);
            var productValue = new ProductInfoHeaderValue("RadixPlanetDEX", "1.0");
            client.DefaultRequestHeaders.UserAgent.Add(productValue);
        }
        public RadixGatewayClient(string gatewayUrl, string username, string password) : this(gatewayUrl)
        {
            var authenticationHeader = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.ASCII.GetBytes(string.Format("{0}:{1}", username, password))));
            client.DefaultRequestHeaders.Authorization = authenticationHeader;
        }
        SemaphoreSlim RequestsSemaphore = new SemaphoreSlim(1, 1);
        public async Task<BaseResponse?> SendAPIRequestAsync<BaseResponse, SuccessResponse, ErrorResponse>(object? request, CancellationToken cancellationToken) where BaseResponse : class where SuccessResponse : class, BaseResponse where ErrorResponse : class, BaseResponse
        {
            string? requestUri = null;
            var response = await SendAPIRequestAsync<BaseResponse, SuccessResponse, ErrorResponse>(requestUri, request, cancellationToken);
            return response;
        }
        public async Task<BaseResponse?> SendAPIRequestAsync<BaseResponse, SuccessResponse, ErrorResponse>(string controller, string action, object? request, CancellationToken cancellationToken) where BaseResponse : class where SuccessResponse : class, BaseResponse where ErrorResponse : class, BaseResponse
        {
            //var signature = Cryptography.RSA.Provider.Sign(jsonRequest);
            var requestUri = string.Format("{0}/{1}", controller, action);
            //await RequestsSemaphore.WaitAsync();
            var response = await SendAPIRequestAsync<BaseResponse, SuccessResponse, ErrorResponse>(requestUri, request, cancellationToken);
            return response;
        }
        public async Task<BaseResponse?> SendAPIRequestAsync<BaseResponse, SuccessResponse, ErrorResponse>(string? requestUri, object? request, CancellationToken cancellationToken) where BaseResponse : class where SuccessResponse : class, BaseResponse where ErrorResponse : class, BaseResponse
        {
            // A: Base Response Class
            // B: Success Response
            // C: Error Response
            HttpResponseMessage response;
            if (request == null)
            {
                response = await client.GetAsync(requestUri, cancellationToken);
            }
            else
            {
            Retry:
                var jsonRequest = JsonConvert.SerializeObject(request);
                StringContent content = new StringContent(jsonRequest);
                content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                //content.Headers.Add("User-Agent", "Fiddler");
                try
                {
                    response = await client.PostAsync(requestUri, content);

                }
                catch (Exception ex)
                {
                    goto Retry;
                }
            }
            //// delay between every request because the API is rate-limiting
            //await Task.Delay(100);
            //RequestsSemaphore.Release();
            SuccessResponse? successResponse = null;
            ErrorResponse? errorResponse = null;
            var stringResponse = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                if (typeof(SuccessResponse) == stringResponse.GetType())
                {
                    successResponse = stringResponse as SuccessResponse;
                }
                else
                {
                    //successResponse = await response.Content.ReadAsAsync<B>();
                    successResponse = JsonConvert.DeserializeObject<SuccessResponse>(stringResponse);
                }
                return successResponse;
            }
            else
            {
                try
                {
                    if (typeof(ErrorResponse) == stringResponse.GetType())
                    {
                        errorResponse = stringResponse as ErrorResponse;
                    }
                    else
                    {
                        //errorResponse = await response.Content.ReadAsAsync<C>();
                        errorResponse = JsonConvert.DeserializeObject<ErrorResponse>(stringResponse);
                    }
                    return errorResponse;
                }
                catch (Exception ex)
                {
                    ex.Data.Add("stringResponse", stringResponse);
                    await Logger.LogErrorAsync(ex);
                    return null;
                }
            }
        }
    }
}
