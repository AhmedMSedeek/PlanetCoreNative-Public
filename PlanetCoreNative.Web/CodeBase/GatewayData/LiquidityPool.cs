using Microsoft.AspNetCore.Mvc.ModelBinding;
using PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList;

namespace PlanetCoreNative.Web.CodeBase.GatewayData
{
    internal static class LiquidityPool
    {
        internal static async Task<Domain.Models.Database.LiquidityPool.Get.GetList.Response?> GetAsync(HttpContext context, ModelStateDictionary modelState)
        {
            var response = await GetAsync(context, null, null, null, modelState);
            return response;
        }
        internal static async Task<Domain.Models.Database.LiquidityPool.Get.GetList.Response?> GetAsync(HttpContext context, List<string> lpBadgesIds, ModelStateDictionary modelState)
        {
            var response = await GetAsync(context, null, null, lpBadgesIds, modelState);
            return response;
        }
        internal static async Task<Domain.Models.Database.LiquidityPool.Get.GetList.Response?> GetAsync(HttpContext context, Guid id, ModelStateDictionary modelState)
        {
            var ids = new List<Guid>() { id };
            var response = await GetAsync(context, ids, null, null, modelState);
            return response;
        }
        internal static async Task<Domain.Models.Database.LiquidityPool.Get.GetList.Response?> GetByLiquidityTokenIdAsync(HttpContext context, Guid liquidityTokenid, ModelStateDictionary modelState)
        {
            var liquidityTokensids = new List<Guid>() { liquidityTokenid };
            var response = await GetAsync(context, null, liquidityTokensids, null, modelState);
            return response;
        }
        internal static async Task<Domain.Models.Database.LiquidityPool.Get.GetList.Response?> GetAsync(HttpContext context, List<Guid>? ids, List<Guid>? liquidityTokensIds, List<string>? lpBadgesIds, ModelStateDictionary modelState)
        {
            var apiRequest = new Domain.Models.Database.LiquidityPool.Get.GetList.Request()
            {
                OrderFields = new List<OrderField>()
                {
                    new Domain.Models.BaseClasses.Get.GetList.OrderField() { FieldName = "Order", OrderType = "ASC" }
                },
                Skip = 0,
                Take = int.MaxValue,
                Ids = ids,
                LiquidityTokensIds = liquidityTokensIds,
                LPBadgesIds = lpBadgesIds
            };
            var apiResponse = await CodeBase.RESTAPIClient.SendAPIRequestAsync<Domain.Models.Database.LiquidityPool.Get.GetList.Response>(Shared.Keys.API.LiquidityPool.Controller, Shared.Keys.API.LiquidityPool.Actions.GetList, apiRequest);
            return apiResponse;
        }
    }
}
