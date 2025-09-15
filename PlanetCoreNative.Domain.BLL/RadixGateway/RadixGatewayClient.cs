using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.RadixGateway
{
    public partial class RadixGatewayClient
    {
        partial void PrepareRequest(System.Net.Http.HttpClient client, System.Net.Http.HttpRequestMessage request, string url)
        {
            //var jsonRequest = System.Text.Json.JsonSerializer.Serialize(request);
            //Shared.CodeBase.Logger.LogErrorAsync($"Request: {jsonRequest}").Wait();
            //var jsonContent = System.Text.Json.JsonSerializer.Serialize(request.Content);
            //Shared.CodeBase.Logger.LogErrorAsync($"Content: {jsonContent}").Wait();
            //var stringContent = request.Content.ReadAsStringAsync().Result;
            //Shared.CodeBase.Logger.LogErrorAsync($"String Content: {stringContent}").Wait();
        }
    }
}
