using Microsoft.AspNetCore.Mvc.ModelBinding;
using PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList;
using PlanetCoreNative.Domain.Models.Database.Token.Get.GetList;

namespace PlanetCoreNative.Web.CodeBase.GatewayData
{
    internal static class Token
    {
        internal static async Task<Response?> GetAsync(HttpContext context, ModelStateDictionary modelState)
        {
            var response = await GetAsync(context, null, null, null, null, null, null, modelState);
            return response;
        }
        internal static async Task<Response?> GetExistsInATreasuryAsync(HttpContext context, ModelStateDictionary modelState)
        {
            var response = await GetAsync(context, null, null, null, null, null, true, modelState);
            return response;
        }
        internal static async Task<Response?> GetAsync(HttpContext context, bool? hasLiquidity, ModelStateDictionary modelState)
        {
            var response = await GetAsync(context, null, null, null, hasLiquidity, null, null, modelState);
            return response;
        }
        internal static async Task<Response?> GetByLiquidityPoolIdAsync(HttpContext context, Guid liquidityPoolId, ModelStateDictionary modelState)
        {
            var liquidityPoolsIds = new List<Guid>() { liquidityPoolId };
            var response = await GetAsync(context, null, liquidityPoolsIds, null, null, null, null, modelState);
            return response;
        }
        internal static async Task<Response?> GetAsync(HttpContext context, List<string> lpBadgesIds, ModelStateDictionary modelState)
        {
            var response = await GetAsync(context, null, null, null, null, lpBadgesIds, null, modelState);
            return response;
        }
        internal static async Task<Response?> GetAsync(HttpContext context, Guid id, ModelStateDictionary modelState)
        {
            var ids = new List<Guid>() { id };
            var response = await GetAsync(context, ids, null, null, null, null, null, modelState);
            return response;
        }
        internal static async Task<Response?> GetByLiquidityTokenIdAsync(HttpContext context, Guid liquidityTokenId, ModelStateDictionary modelState)
        {
            var liquidityTokensIds = new List<Guid>() { liquidityTokenId };
            var response = await GetAsync(context, null, null, liquidityTokensIds, null, null, null, modelState);
            return response;
        }
        internal static async Task<Response?> GetAsync(HttpContext context, List<Guid>? ids, List<Guid>? liquidityPoolsIds, List<Guid>? liquidityTokensIds, bool? hasLiquidity, List<string>? lpBadgesIds, bool? existsInATreasury, ModelStateDictionary modelState)
        {
            var apiRequest = new Domain.Models.Database.Token.Get.GetList.Request()
            {
                OrderFields = new List<OrderField>()
                {
                    new Domain.Models.BaseClasses.Get.GetList.OrderField() { FieldName = "Order", OrderType = "ASC" }
                },
                Skip = 0,
                Take = int.MaxValue,
                Ids = ids,
                LiquidityPoolsIds = liquidityPoolsIds,
                LiquidityTokensIds = liquidityTokensIds,
                HasLiquidity = hasLiquidity,
                LPBadgesIds = lpBadgesIds,
                ExistsInATreasury = existsInATreasury
            };
            var apiResponse = await CodeBase.RESTAPIClient.SendAPIRequestAsync<Response>(Shared.Keys.API.Token.Controller, Shared.Keys.API.Token.Actions.GetList, apiRequest);
            return apiResponse;
        }
    }
}
