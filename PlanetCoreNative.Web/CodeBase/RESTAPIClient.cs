using System.Net.Http.Headers;

namespace PlanetCoreNative.Web.CodeBase
{
    internal static class RESTAPIClient
    {

        internal static HttpClient Client = new HttpClient();
        internal static void Configure(string apiUri)
        {
            Client.BaseAddress = new Uri(apiUri);
            Client.DefaultRequestHeaders.Accept.Clear();
            Client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            Client.Timeout = new TimeSpan(1, 0, 0);
        }
        private static async Task SetRequestChannelDataAsync(Domain.Models.BaseClasses.Request request)
        {
            request.Timestamp = DateTime.UtcNow;
        }
        internal static async Task<T?> SendAPIRequestAsync<T>(string controller, string action, object request) where T : Domain.Models.BaseClasses.Response
        {
            try
            {
                if (request is Domain.Models.BaseClasses.Request)
                    await SetRequestChannelDataAsync((Domain.Models.BaseClasses.Request)request);
                var jsonRequest = System.Text.Json.JsonSerializer.Serialize(request);
                StringContent content = new StringContent(jsonRequest);
                content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                content.Headers.ContentLanguage.Add(Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName);
                var requestUri = string.Format("{0}/{1}", controller, action);

                HttpResponseMessage? response = null;
                T? apiResponse;

                try
                {
                    response = await Client.PostAsync(requestUri, content);
                }
                catch (Exception ex)
                {
                    await Shared.CodeBase.Logger.LogErrorAsync(ex);
                }
                    
                if (response!= null && response.IsSuccessStatusCode)
                {
                    apiResponse = await response.Content.ReadAsAsync<T>();
                }
                else
                {
                    if (response != null)
                    {
                        // log error
                        var responseString = System.Text.Json.JsonSerializer.Serialize(response);
                        await Shared.CodeBase.Logger.LogErrorAsync(responseString);
                    }
                    apiResponse = null;
                }

                return apiResponse;
            }
            catch (Exception ex)
            {
                await Shared.CodeBase.Logger.LogErrorAsync(ex);
                return null;
            }
        }
    }
}
