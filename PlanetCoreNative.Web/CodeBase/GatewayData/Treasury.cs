using Microsoft.AspNetCore.Mvc.ModelBinding;
using PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList;

namespace PlanetCoreNative.Web.CodeBase.GatewayData
{
    public static class Treasury
    {
        internal static async Task<Domain.Models.Database.Treasury.Get.GetList.Response?> GetAsync(HttpContext context, ModelStateDictionary modelState)
        {
            var response = await GetAsync(context, null, modelState);
            return response;
        }
        internal static async Task<Domain.Models.Database.Treasury.Get.GetList.Response?> GetAsync(HttpContext context, List<Guid>? ids, ModelStateDictionary modelState)
        {
            var apiRequest = new Domain.Models.Database.Treasury.Get.GetList.Request()
            {
                OrderFields = new List<OrderField>()
                {
                    new Domain.Models.BaseClasses.Get.GetList.OrderField() { FieldName = "Order", OrderType = "ASC" }
                },
                Skip = 0,
                Take = int.MaxValue,
                Ids = ids
            };
            var apiResponse = await CodeBase.RESTAPIClient.SendAPIRequestAsync<Domain.Models.Database.Treasury.Get.GetList.Response>(Shared.Keys.API.Treasury.Controller, Shared.Keys.API.Treasury.Actions.GetList, apiRequest);
            return apiResponse;
        }
    }
}
