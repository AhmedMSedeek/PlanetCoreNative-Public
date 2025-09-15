using Microsoft.AspNetCore.Mvc.ModelBinding;
using PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList;

namespace PlanetCoreNative.Web.CodeBase.GatewayData
{
    internal static class LiquidityPosition
    {
        internal static async Task<Domain.Models.Database.LiquidityPosition.Get.Response?> GetAsync(HttpContext context, string lpBadgeId, ModelStateDictionary modelState)
        {
            var lpBadgesIds = new List<string>() { lpBadgeId };
            var response = await GetAsync(context, lpBadgesIds, modelState);
            return response;
        }
        internal static async Task<Domain.Models.Database.LiquidityPosition.Get.Response?> GetAsync(HttpContext context, List<string>? lpBadgesIds, ModelStateDictionary modelState)
        {
            var apiRequest = new Domain.Models.Database.LiquidityPosition.Get.Request()
            {
                OrderFields = new List<OrderField>()
                {
                    new Domain.Models.BaseClasses.Get.GetList.OrderField() { FieldName = "Order", OrderType = "ASC" }
                },
                Skip = 0,
                Take = int.MaxValue,
                LPBadgesIds = lpBadgesIds
            };
            var apiResponse = await CodeBase.RESTAPIClient.SendAPIRequestAsync<Domain.Models.Database.LiquidityPosition.Get.Response>(Shared.Keys.API.LiquidityPosition.Controller, Shared.Keys.API.LiquidityPosition.Actions.Get, apiRequest);
            return apiResponse;
        }
    }
}
