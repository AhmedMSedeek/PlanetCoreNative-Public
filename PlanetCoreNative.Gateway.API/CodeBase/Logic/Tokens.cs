using PlanetCoreNative.Gateway.Models.LiquidityPools.Get.GetList;

namespace PlanetCoreNative.Gateway.API.CodeBase.Logic
{
    internal static class Tokens
    {
        internal static async Task<Models.Tokens.Get.TokenSummary> ConstructTokenSummaryAsync(PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Token token)
        {
            var tokenSummary = new Models.Tokens.Get.TokenSummary()
            {
                Id = token.Id,
                Name = token.Name,
                Symbol = token.Symbol,
                ResourceAddress = token.ResourceAddress,
                IconURL = token.IconURL
            };
            return tokenSummary;
        }
        private static async Task<Models.Tokens.Get.GetList.TokenListItem> ConstructGetListTokenAsync(PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Token token)
        {
            var getListToken = new Models.Tokens.Get.GetList.TokenListItem()
            {
                Id = token.Id,
                Name = token.Name,
                Symbol = token.Symbol,
                ResourceAddress = token.ResourceAddress,
                IconURL = token.IconURL
            };
            return getListToken;
        }
        private static async Task<Models.Tokens.Get.GetDetails.TokenDetails> ConstructGetDetailsTokenAsync(PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Token token)
        {
            var getListToken = new Models.Tokens.Get.GetDetails.TokenDetails()
            {
                Id = token.Id,
                Name = token.Name,
                Symbol = token.Symbol,
                ResourceAddress = token.ResourceAddress,
                IconURL = token.IconURL,
                Volume24Hours = null,
                Volume7Days = null,
                PriceChangePercentage24Hours = null,
                PriceChangePercentage7Days = null
            };
            return getListToken;
        }
        internal static async Task<Models.Tokens.Get.GetList.Response> GetListAsync(Models.Tokens.Get.GetList.Request request)
        {
            var response = new Models.Tokens.Get.GetList.Response();
            var tokensTask = CodeBase.Domain.Token.GetListAsync(request.Ids, true, request.Skip, request.Take, response);

            var tokensResponse = await tokensTask;
            if (tokensResponse == null || !tokensResponse.Success)
                return response;

            var getListTokens = new List<Models.Tokens.Get.GetList.TokenListItem>();
            foreach (var responseToken in tokensResponse.Tokens)
            {
                var getListToken = await ConstructGetListTokenAsync(responseToken);
                getListTokens.Add(getListToken);
            }

            response.Tokens = getListTokens;
            response.TotalItemsCount = tokensResponse.TotalItemsCount;
            response.Success = true;
            response.Timestamp = DateTime.Now;
            return response;
        }
        internal static async Task<Models.Tokens.Get.GetDetails.Response> GetDetailsAsync(Models.Tokens.Get.GetDetails.Request request)
        {
            var response = new Models.Tokens.Get.GetDetails.Response();

            var tokensTask = CodeBase.Domain.Token.GetListAsync(request.Ids, true, 0, int.MaxValue, response);
            Task<PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetList.Response?> poolsTask = null;
            Task<PlanetCoreNative.Domain.Models.Database.LiquidityPoolPart.Get.Response?> poolsPartsTask = null;
            Task<PlanetCoreNative.Domain.Models.Database.PoolRule.Get.Response?> poolsRulesTask = null;
            Task<PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Response?> poolsTokensTask = null;
            var followingTask = tokensTask.ContinueWith(async previousTask =>
            {
                var previousTaskResponse = await previousTask;
                if (previousTaskResponse == null)
                    return false;
                var tokensIds = previousTaskResponse.Tokens.Select(i => i.Id).ToList();
                poolsTask = CodeBase.Domain.LiquidityPool.GetListAsync(null, tokensIds, response);
                var poolsFollowingTask = poolsTask.ContinueWith(async previousTask =>
                {
                    var previousTaskResponse = await previousTask;
                    if (previousTaskResponse == null)
                        return false;
                    var poolsIds = previousTaskResponse.LiquidityPools.Select(i => i.Id).ToList();
                    poolsPartsTask = CodeBase.Domain.LiquidityPoolPart.GetAsync(poolsIds, new List<Guid> { Shared.Keys.Database.LiquidityPoolPartType.Liquidity }, 0, int.MaxValue, response);
                    poolsRulesTask = CodeBase.Domain.PoolRule.GetAsync(poolsIds, 0, int.MaxValue, response);
                    poolsTokensTask = CodeBase.Domain.Token.GetListAsync(poolsIds, true, response);
                    await Task.WhenAll(poolsPartsTask, poolsRulesTask, poolsTokensTask);
                    return true;
                });
                await Task.WhenAll(poolsTask, poolsFollowingTask.Unwrap());
                return true;
            });
            await followingTask.Unwrap();

            var tokensResponse = await tokensTask;
            if (tokensResponse == null)
                return response;

            var poolsResponse = await poolsTask;
            if (poolsResponse == null)
                return response;

            var poolsPartsResponse = await poolsPartsTask;
            if (poolsPartsResponse == null)
                return response;

            var poolsRulesResponse = await poolsRulesTask;
            if (poolsRulesResponse == null)
                return response;

            var poolsTokensResponse = await poolsTokensTask;
            if (poolsTokensResponse == null)
                return response;

            var tokensDetails = new List<Models.Tokens.Get.GetDetails.TokenDetails>();
            foreach (var token in tokensResponse.Tokens)
            {
                var tokenDetails = await ConstructGetDetailsTokenAsync(token);
                tokensDetails.Add(tokenDetails);
                var tokenParts = poolsPartsResponse.LiquidityPoolParts.Where(i => i.TokenId == token.Id).ToList();
                var tokenPools = poolsResponse.LiquidityPools.Where(i => tokenParts.Any(p => p.LiquidityPoolId == i.Id)).ToList();
                var poolsSummaries = new List<Models.LiquidityPools.Get.LiquidityPoolSummary>();
                foreach (var pool in tokenPools)
                {
                    var poolSummary = await LiquidityPools.ConstructLiquidityPoolSummaryAsync(pool, poolsRulesResponse.PoolRules, poolsPartsResponse.LiquidityPoolParts, poolsTokensResponse.Tokens, null);
                    poolsSummaries.Add(poolSummary);
                }
                tokenDetails.LiquidityPools = poolsSummaries;
            }
            response.Tokens = tokensDetails;
            response.Success = true;
            response.Timestamp = DateTime.Now;
            return response;
        }
    }
}
