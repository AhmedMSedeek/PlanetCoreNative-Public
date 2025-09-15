using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace PlanetCoreNative.Web.CodeBase.Logic
{
    internal static class Tokens
    {
        internal static async Task FillIndexModelDataAsync(HttpContext context, Models.Tokens.Index.Model model, ModelStateDictionary modelState)
        {
            var tasks = new List<Task<bool>>();
            var tokensTask = GatewayData.Token.GetAsync(context, true, modelState);
            var dataFillTask = tokensTask.ContinueWith(async previousTask =>
            {
                var response = await previousTask;
                if (response == null)
                    return false;
                model.Tokens = response.Tokens;
                return true;
            });
            tasks.Add(dataFillTask.Unwrap());
            await Task.WhenAll(tasks);
        }
        internal static async Task FillDetailsModelDataAsync(HttpContext context, Guid tokenId, Models.Tokens.Details.Model model, ModelStateDictionary modelState)
        {
            model.TokenId = tokenId;
            var tasks = new List<Task<bool>>();
            var tokenTask = GatewayData.Token.GetByLiquidityTokenIdAsync(context, tokenId, modelState);
            var liquidityPoolsTask = GatewayData.LiquidityPool.GetByLiquidityTokenIdAsync(context, tokenId, modelState);
            var dataFillTask = tokenTask.ContinueWith(async previousTask =>
            {
                var response = await previousTask;
                if (response == null)
                    return false;
                model.Tokens = response.Tokens;
                return true;
            });
            tasks.Add(dataFillTask.Unwrap());
            dataFillTask = liquidityPoolsTask.ContinueWith(async previousTask =>
            {
                var response = await previousTask;
                if (response == null)
                    return false;
                model.LiquidityPools = response.LiquidityPools;
                var liquidityPoolsIds = response.LiquidityPools.Select(i => i.Id).ToList();
                var liquidityPoolsPartsTask = GatewayData.LiquidityPoolPart.GetAsync(context, liquidityPoolsIds, Shared.Keys.Database.LiquidityPoolPartType.Liquidity, modelState);
                var internalDataFillTask = liquidityPoolsPartsTask.ContinueWith(async previousTask =>
                {
                    var response = await previousTask;
                    if (response == null)
                        return false;
                    model.LiquidityPoolsParts = response.LiquidityPoolParts;
                    return true;
                });
                await internalDataFillTask.Unwrap();
                return true;
            });
            tasks.Add(dataFillTask.Unwrap());
            await Task.WhenAll(tasks);
        }
    }
}
