using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Singulink.Numerics;

namespace PlanetCoreNative.Web.CodeBase.Logic
{
    internal static class Liquidity
    {
        internal static async Task FillLiquidityAmountsModelDataAsync(HttpContext context, Guid liquidityPoolId, string providedTokenResourceAddress, string providedAmount, Models.Liquidity.GetLiquidityAmounts.Model model, ModelStateDictionary modelState)
        {
            var tasks = new List<Task<bool>>();
            var poolPartsTask = GatewayData.LiquidityPoolPart.GetAsync(context, liquidityPoolId, Shared.Keys.Database.LiquidityPoolPartType.Liquidity, modelState);
            var tokensTask = GatewayData.Token.GetByLiquidityPoolIdAsync(context, liquidityPoolId, modelState);
            var decProvidedAmount = BigDecimal.Parse(providedAmount);
            var dataFillTask = Task.WhenAll(poolPartsTask, tokensTask).ContinueWith(async previousTask =>
            {
                await previousTask;
                var poolPartsResponse = await poolPartsTask;
                if (poolPartsResponse == null || poolPartsResponse.LiquidityPoolParts == null)
                    return false;
                var tokensResponse = await tokensTask;
                if (tokensResponse == null || tokensResponse.Tokens == null)
                    return false;
                var providedToken = tokensResponse.Tokens.FirstOrDefault(i => i.ResourceAddress == providedTokenResourceAddress);
                if (providedToken == null)
                    return false;
                var providedTokenLiquidityPart = poolPartsResponse.LiquidityPoolParts.FirstOrDefault(i => i.TokenId == providedToken.Id);
                if (providedTokenLiquidityPart == null)
                    return false;
                var providedTokenLiquidityAmount = BigDecimal.Parse(providedTokenLiquidityPart.Amount);
                var tokensAmounts = new List<Models.Liquidity.GetLiquidityAmounts.TokenAmount>();
                foreach (var part in poolPartsResponse.LiquidityPoolParts)
                {
                    var tokenLiquidityAmount = BigDecimal.Parse(part.Amount);
                    var requiredAmount = tokenLiquidityAmount * decProvidedAmount / providedTokenLiquidityAmount;
                    var modifiedRequiredAmount = BigDecimal.Truncate(requiredAmount * (decimal)Math.Pow(10, 18)) / (decimal)Math.Pow(10, 18);
                    var partToken = tokensResponse.Tokens.FirstOrDefault(i => i.Id == part.TokenId);
                    if (partToken == null)
                        return false;
                    var tokenAmount = new Models.Liquidity.GetLiquidityAmounts.TokenAmount()
                    {
                        TokenResourceAddress = partToken.ResourceAddress,
                        Amount = modifiedRequiredAmount.ToString()
                    };
                    tokensAmounts.Add(tokenAmount);
                }
                model.TokensAmounts = tokensAmounts;
                return true;
            });
            tasks.Add(dataFillTask.Unwrap());
            await Task.WhenAll(tasks);
        }
        internal static async Task FillMyLiquidityPartialModelDataAsync(HttpContext context, List<string> UserAddresses, Models.Liquidity.MyLiquidityPartial.Model model, ModelStateDictionary modelState)
        {
            var tasks = new List<Task>();
            var nftsDataTask = CodeBase.RadixGateway.GetUserNFTsDataAsync(UserAddresses);
            var nftsData = await nftsDataTask;
            if (nftsData == null)
                return;
            var nftsIds = nftsData.SelectMany(i => i.NFIds).ToList();
            var liquidityPoolsTask = CodeBase.GatewayData.LiquidityPool.GetAsync(context, nftsIds, modelState);
            var liquidityPoolsPartsTask = CodeBase.GatewayData.LiquidityPoolPart.GetAsync(context, Shared.Keys.Database.LiquidityPoolPartType.Liquidity, nftsIds, modelState);
            var liquidityPositionsTask = CodeBase.GatewayData.LiquidityPosition.GetAsync(context, nftsIds, modelState);
            var tokensTask = CodeBase.GatewayData.Token.GetAsync(context, nftsIds, modelState);
            var dataFillTask = liquidityPoolsTask.ContinueWith(async previousTask =>
            {
                var response = await previousTask;
                if (response == null)
                    return false;
                model.LiquidityPools = response.LiquidityPools;
                model.UserBadges = new List<Models.Liquidity.MyLiquidityPartial.UserBadge>();
                foreach (var liquidityPool in model.LiquidityPools)
                {
                    var managerBadge = nftsData.FirstOrDefault(i => liquidityPool.PoolManagerBadgeAddress == i.ResourceAddress);
                    if(managerBadge.ResourceAddress != null)
                    {
                        var badgeId = managerBadge.NFIds.FirstOrDefault();
                        if (badgeId != null)
                        {
                            var badgeItem = new Models.Liquidity.MyLiquidityPartial.UserBadge()
                            {
                                LiquidityPoolId = liquidityPool.Id,
                                BadgeType = Models.Liquidity.MyLiquidityPartial.UserBadge.UserBadgeType.ManagerBadge,
                                BadgeId = badgeId
                            };
                            model.UserBadges.Add(badgeItem);
                        }
                    }
                    var memberBadge = nftsData.FirstOrDefault(i => liquidityPool.PoolMemberBadgeAddress == i.ResourceAddress);
                    if (memberBadge.ResourceAddress != null)
                    {
                        var badgeId = memberBadge.NFIds.FirstOrDefault();
                        if (badgeId != null)
                        {
                            var badgeItem = new Models.Liquidity.MyLiquidityPartial.UserBadge()
                            {
                                LiquidityPoolId = liquidityPool.Id,
                                BadgeType = Models.Liquidity.MyLiquidityPartial.UserBadge.UserBadgeType.MemberBadge,
                                BadgeId = badgeId
                            };
                            model.UserBadges.Add(badgeItem);
                        }
                    }
                }
                return true;
            });
            tasks.Add(dataFillTask.Unwrap());
            dataFillTask = liquidityPoolsPartsTask.ContinueWith(async previousTask =>
            {
                var response = await previousTask;
                if (response == null)
                    return false;
                model.LiquidityPoolsParts = response.LiquidityPoolParts;
                return true;
            });
            tasks.Add(dataFillTask.Unwrap());
            dataFillTask = liquidityPositionsTask.ContinueWith(async previousTask =>
            {
                var response = await previousTask;
                if (response == null)
                    return false;
                model.LiquidityPositions = response.LiquidityPositions;
                return true;
            });
            tasks.Add(dataFillTask.Unwrap());
            dataFillTask = tokensTask.ContinueWith(async previousTask =>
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
        internal static async Task FillAddModelDataAsync(HttpContext context, Models.Liquidity.Add.Model model, Guid liquidityPoolId, ModelStateDictionary modelState)
        {
            var tasks = new List<Task<bool>>();
            var liquidityPoolTask = GatewayData.LiquidityPool.GetAsync(context, liquidityPoolId, modelState);
            var liquidityPoolsPartsTask = GatewayData.LiquidityPoolPart.GetAsync(context, liquidityPoolId, modelState);
            var tokensTask = GatewayData.Token.GetByLiquidityPoolIdAsync(context, liquidityPoolId, modelState);
            var dataFillTask = liquidityPoolTask.ContinueWith(async previousTask =>
            {
                var response = await previousTask;
                if (response == null || response.LiquidityPools == null || !response.LiquidityPools.Any())
                    return false;
                model.LiquidityPool = response.LiquidityPools.First();
                return true;
            });
            tasks.Add(dataFillTask.Unwrap());
            dataFillTask = liquidityPoolsPartsTask.ContinueWith(async previousTask =>
            {
                var response = await previousTask;
                if (response == null)
                    return false;
                model.LiquidityPoolParts = response.LiquidityPoolParts;
                return true;
            });
            tasks.Add(dataFillTask.Unwrap());
            dataFillTask = tokensTask.ContinueWith(async previousTask =>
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
        internal static async Task FillRemoveModelDataAsync(HttpContext context, Models.Liquidity.Remove.Model model, Guid liquidityPoolId, string lpBadgeId, ModelStateDictionary modelState)
        {
            var tasks = new List<Task<bool>>();
            var liquidityPoolTask = GatewayData.LiquidityPool.GetAsync(context, liquidityPoolId, modelState);
            var liquidityPoolsPartsTask = GatewayData.LiquidityPoolPart.GetAsync(context, liquidityPoolId, Shared.Keys.Database.LiquidityPoolPartType.Liquidity, modelState);
            var tokensTask = GatewayData.Token.GetByLiquidityPoolIdAsync(context, liquidityPoolId, modelState);
            var liquidityPositionTask = GatewayData.LiquidityPosition.GetAsync(context, lpBadgeId, modelState);
            
            var dataFillTask = liquidityPoolTask.ContinueWith(async previousTask =>
            {
                var response = await previousTask;
                if (response == null || response.LiquidityPools == null || !response.LiquidityPools.Any())
                    return false;
                model.LiquidityPool = response.LiquidityPools.First();
                return true;
            });
            tasks.Add(dataFillTask.Unwrap());
            dataFillTask = liquidityPoolsPartsTask.ContinueWith(async previousTask =>
            {
                var response = await previousTask;
                if (response == null)
                    return false;
                model.LiquidityPoolParts = response.LiquidityPoolParts;
                return true;
            });
            tasks.Add(dataFillTask.Unwrap());
            dataFillTask = tokensTask.ContinueWith(async previousTask =>
            {
                var response = await previousTask;
                if (response == null)
                    return false;
                model.Tokens = response.Tokens;
                return true;
            });
            tasks.Add(dataFillTask.Unwrap());
            dataFillTask = liquidityPositionTask.ContinueWith(async previousTask =>
            {
                var response = await previousTask;
                if (response == null || response.LiquidityPositions == null || !response.LiquidityPositions.Any())
                    return false;
                model.LiquidityPosition = response.LiquidityPositions.First();
                return true;
            });
            tasks.Add(dataFillTask.Unwrap());
            await Task.WhenAll(tasks);
        }
    }
}
