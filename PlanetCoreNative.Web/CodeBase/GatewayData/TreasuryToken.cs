using Microsoft.AspNetCore.Mvc.ModelBinding;
using PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList;
using PlanetCoreNative.Domain.Models.Database.TreasuryToken.Get.GetList;

namespace PlanetCoreNative.Web.CodeBase.GatewayData
{
    public static class TreasuryToken
    {
        internal static async Task<Response?> GetAsync(HttpContext context, ModelStateDictionary modelState)
        {
            var response = await GetAsync(context, null, modelState);
            return response;
        }
        internal static async Task<Response?> GetAsync(HttpContext context, List<Guid>? treasuriesIds, ModelStateDictionary modelState)
        {
            var apiRequest = new Domain.Models.Database.TreasuryToken.Get.GetList.Request()
            {
                OrderFields = new List<OrderField>()
                {
                    new Domain.Models.BaseClasses.Get.GetList.OrderField() { FieldName = "Order", OrderType = "ASC" }
                },
                Skip = 0,
                Take = int.MaxValue,
                TreasuriesIds = treasuriesIds
            };
            var apiResponse = await CodeBase.RESTAPIClient.SendAPIRequestAsync<Response>(Shared.Keys.API.TreasuryToken.Controller, Shared.Keys.API.TreasuryToken.Actions.GetList, apiRequest);
            return apiResponse;
        }
    }
}
