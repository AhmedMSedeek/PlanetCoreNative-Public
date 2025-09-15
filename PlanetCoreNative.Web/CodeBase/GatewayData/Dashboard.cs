using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace PlanetCoreNative.Web.CodeBase.GatewayData
{
    internal static class Dashboard
    {
        internal static async Task<Domain.Models.Dashboard.Get.Response?> GetAsync(HttpContext context, ModelStateDictionary modelState)
        {
            var apiRequest = new Domain.Models.Dashboard.Get.Request()
            {
            };
            var apiResponse = await CodeBase.RESTAPIClient.SendAPIRequestAsync<Domain.Models.Dashboard.Get.Response>(Shared.Keys.API.Dashboard.Controller, Shared.Keys.API.Dashboard.Actions.Get, apiRequest);
            return apiResponse;
        }
    }
}
