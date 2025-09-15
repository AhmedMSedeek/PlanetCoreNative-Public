using System.Net.Http.Headers;

namespace PlanetCoreNative.Domain.BLL
{
    internal class RESTAPIClient
    {

        internal HttpClient Client = new HttpClient();
        internal RESTAPIClient(string apiUri)
        {
            Client.BaseAddress = new Uri(apiUri);
            Client.DefaultRequestHeaders.Accept.Clear();
            Client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            Client.Timeout = new TimeSpan(1, 0, 0);
        }
        internal async Task<T?> SendAPIRequestAsync<T>(string controller, string action, object request) where T : class
        {
            try
            {
                var requestUri = string.Format("{0}/{1}", controller, action);
                HttpResponseMessage? response = null;
                T? apiResponse;

                try
                {
                    if (request == null)
                    {
                        response = await Client.GetAsync(requestUri);
                    }
                    else
                    {
                        var jsonRequest = System.Text.Json.JsonSerializer.Serialize(request);
                        StringContent content = new StringContent(jsonRequest);
                        content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                        content.Headers.ContentLanguage.Add(Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName);
                        response = await Client.PostAsync(requestUri, content);
                    }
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
