using Microsoft.AspNetCore.Mvc.ModelBinding;
using PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList;

namespace PlanetCoreNative.Web.CodeBase.GatewayData
{
    internal static class LiquidityPoolPart
    {
        internal static async Task<Domain.Models.Database.LiquidityPoolPart.Get.Response?> GetAsync(HttpContext context, ModelStateDictionary modelState)
        {
            var response = await GetAsync(context, null, null, null, null, modelState);
            return response;
        }
        internal static async Task<Domain.Models.Database.LiquidityPoolPart.Get.Response?> GetAsync(HttpContext context, Guid liquidityPoolPartTypeId, List<string> lpBadgesIds, ModelStateDictionary modelState)
        {
            var liquidityPoolPartTypesIds = new List<Guid>() { liquidityPoolPartTypeId };
            var response = await GetAsync(context, null, liquidityPoolPartTypesIds, null, lpBadgesIds, modelState);
            return response;
        }
        internal static async Task<Domain.Models.Database.LiquidityPoolPart.Get.Response?> GetAsync(HttpContext context, Guid liquidityPoolId, ModelStateDictionary modelState)
        {
            var liquidityPoolsIds = new List<Guid>() { liquidityPoolId };
            var response = await GetAsync(context, liquidityPoolsIds, null, null, null, modelState);
            return response;
        }
        internal static async Task<Domain.Models.Database.LiquidityPoolPart.Get.Response?> GetAsync(HttpContext context, List<Guid> liquidityPoolsIds, Guid liquidityPoolPartTypeId, ModelStateDictionary modelState)
        {
            var liquidityPoolPartTypesIds = new List<Guid>() { liquidityPoolPartTypeId };
            var response = await GetAsync(context, liquidityPoolsIds, liquidityPoolPartTypesIds, null, null, modelState);
            return response;
        }
        internal static async Task<Domain.Models.Database.LiquidityPoolPart.Get.Response?> GetAsync(HttpContext context, Guid liquidityPoolId, Guid liquidityPoolPartTypeId, ModelStateDictionary modelState)
        {
            var liquidityPoolsIds = new List<Guid>() { liquidityPoolId };
            var liquidityPoolPartTypesIds = new List<Guid>() { liquidityPoolPartTypeId };
            var response = await GetAsync(context, liquidityPoolsIds, liquidityPoolPartTypesIds, null, null, modelState);
            return response;
        }
        internal static async Task<Domain.Models.Database.LiquidityPoolPart.Get.Response?> GetByTokenIdAsync(HttpContext context, Guid TokenId, ModelStateDictionary modelState)
        {
            var TokensIds = new List<Guid>() { TokenId };
            var response = await GetAsync(context, null, null, TokensIds, null, modelState);
            return response;
        }
        internal static async Task<Domain.Models.Database.LiquidityPoolPart.Get.Response?> GetAsync(HttpContext context, List<Guid>? liquidityPoolsIds, List<Guid>? liquidityPoolPartTypesIds, List<Guid>? TokensIds, List<string>? lpBadgesIds, ModelStateDictionary modelState)
        {
            var apiRequest = new Domain.Models.Database.LiquidityPoolPart.Get.Request()
            {
                OrderFields = new List<OrderField>()
                {
                    new Domain.Models.BaseClasses.Get.GetList.OrderField() { FieldName = "Order", OrderType = "ASC" }
                },
                Skip = 0,
                Take = int.MaxValue,
                LiquidityPoolsIds = liquidityPoolsIds,
                LiquidityPoolPartTypesIds = liquidityPoolPartTypesIds,
                TokensIds = TokensIds,
                LPBadgesIds = lpBadgesIds
            };
            var apiResponse = await CodeBase.RESTAPIClient.SendAPIRequestAsync<Domain.Models.Database.LiquidityPoolPart.Get.Response>(Shared.Keys.API.LiquidityPoolPart.Controller, Shared.Keys.API.LiquidityPoolPart.Actions.Get, apiRequest);
            return apiResponse;
        }
    }
}
