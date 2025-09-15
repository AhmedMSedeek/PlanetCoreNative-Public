using Microsoft.AspNetCore.Mvc.ModelBinding;
using PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList;

namespace PlanetCoreNative.Web.CodeBase.GatewayData
{
    internal static class PoolRule
    {
        internal static async Task<Domain.Models.Database.PoolRule.Get.Response?> GetAsync(HttpContext context, Guid liquidityPoolId, ModelStateDictionary modelState)
        {
            var liquidityPoolsIds = new List<Guid>() { liquidityPoolId };
            var response = await GetAsync(context, liquidityPoolsIds, modelState);
            return response;
        }
        internal static async Task<Domain.Models.Database.PoolRule.Get.Response?> GetAsync(HttpContext context, List<Guid>? liquidityPoolsIds, ModelStateDictionary modelState)
        {
            var apiRequest = new Domain.Models.Database.PoolRule.Get.Request()
            {
                OrderFields = new List<OrderField>()
                {
                    new Domain.Models.BaseClasses.Get.GetList.OrderField() { FieldName = "Order", OrderType = "ASC" }
                },
                Skip = 0,
                Take = int.MaxValue,
                LiquidityPoolsIds = liquidityPoolsIds,
            };
            var apiResponse = await CodeBase.RESTAPIClient.SendAPIRequestAsync<Domain.Models.Database.PoolRule.Get.Response>(Shared.Keys.API.PoolRule.Controller, Shared.Keys.API.PoolRule.Actions.Get, apiRequest);
            return apiResponse;
        }
    }
}
