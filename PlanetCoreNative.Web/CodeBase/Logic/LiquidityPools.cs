using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace PlanetCoreNative.Web.CodeBase.Logic
{
    internal static class LiquidityPools
    {
        //private static async Task<List<Web.Models.Pools.Create.Token>> GetTokensAsync()
        //{
        //    var tokens = new List<Web.Models.Pools.Create.Token>
        //    {
        //        new Web.Models.Pools.Create.Token()
        //        {
        //            Name = "Radix",
        //            Symbol = "XRD",
        //            TokenIdentifier = "xrd_dssgdsfgfdg"
        //        },
        //        new Web.Models.Pools.Create.Token()
        //        {
        //            Name = "RadixPlanet",
        //            Symbol = "PLANET",
        //            TokenIdentifier = "planet_dssgdsfgfdg"
        //        },
        //        new Web.Models.Pools.Create.Token()
        //        {
        //            Name = "Caviar",
        //            Symbol = "CAVIAR",
        //            TokenIdentifier = "caviar_dssgdsfgfdg"
        //        }
        //    };
        //    return tokens;
        //}
        internal static async Task FillCreateModelDataAsync(Models.Pools.Create.Model model)
        {
            //var tokens = await GetTokensAsync();
            //await FillTokenLiquidityAmountsDataAsync(model.Input.InitialLiquidity, tokens);
            await FillTokenLiquidityAmountsDataAsync(model.Input.InitialLiquidity);
            //await FillFeeRulesDataAsync(model.Input.FeeRules, tokens);
        }
        internal static async Task FillTokenLiquidityAmountsDataAsync(List<Models.Pools.Create.TokenLiquidityAmount> tokenLiquidityAmounts)
        {
            //var tokens = await GetTokensAsync();
            foreach (var item in tokenLiquidityAmounts)
            {
                //item.Tokens = tokens;
            }
        }
        //internal static async Task FillTokenLiquidityAmountsDataAsync(List<Web.Models.Pools.Create.TokenLiquidityAmount> tokenLiquidityAmounts, List<Web.Models.Pools.Create.Token> tokens)
        //{
        //    foreach (var item in tokenLiquidityAmounts)
        //    {
        //        item.Tokens = tokens;
        //    }
        //}
        internal static async Task FillFeeRulesDataAsync(List<Models.Pools.Create.FeeRule> feeRules)
        {
            //var tokens = await GetTokensAsync();
            foreach (var item in feeRules)
            {
                //item.Tokens = tokens;
            }
        }
        //internal static async Task FillFeeRulesDataAsync(List<Web.Models.Pools.Create.FeeRule> feeRules, List<Web.Models.Pools.Create.Token> tokens)
        //{
        //    foreach (var item in feeRules)
        //    {
        //        item.Tokens = tokens;
        //    }
        //}
        internal static async Task FillFeeRuleDataAsync(Models.Pools.Create.FeeRule feeRule)
        {
            //var tokens = await GetTokensAsync();
            //feeRule.Tokens = tokens;
        }
        ////internal static async Task FillTokenLiquidityAmountDataAsync(Web.Models.Pools.Create.TokenLiquidityAmount tokenLiquidityAmount)
        ////{
        ////    var tokens = await GetTokensAsync();
        ////    await FillTokenLiquidityAmountDataAsync(tokenLiquidityAmount, tokens);
        ////}
        ////internal static async Task FillTokenLiquidityAmountDataAsync(Web.Models.Pools.Create.TokenLiquidityAmount tokenLiquidityAmount, List<Web.Models.Pools.Create.Token> tokens)
        ////{
        ////    tokenLiquidityAmount.Tokens = tokens;
        ////}
        ///
        //private static async Task<IQueryable<Models.Pools.Details.LiquidityPool>> GetPoolsQueryableAsync(PlanetCoreNativeDbContext planetCoreNativeDbContext)
        //{
        //    var queryable = planetCoreNativeDbContext
        //                        .LiquidityPools
        //                        .OrderBy(i => i.Order)
        //                        .Select(pool =>
        //                            new Models.Pools.Details.LiquidityPool()
        //                            {
        //                                Id = pool.Id,
        //                                Name = pool.Name,
        //                                ComponentAddress = pool.ComponentAddress,
        //                                LiquidityTypeId = pool.PoolLiquidityTypeId,
        //                                LiquidityTypeName = pool.PoolLiquidityType == null ? null : pool.PoolLiquidityType.Name,
        //                                PoolManagerBadgeAddress = pool.PoolManagerBadgeAddress,
        //                                PoolMemberBadgeAddress = pool.PoolMemberBadgeAddress,
        //                                LPBadgeAddress = pool.LpbadgeAddress,
        //                                LiquidityMiningTokenAddress = pool.LiquidityMiningTokenAddress,
        //                                PackageId = pool.Package.Id,
        //                                PackageName = pool.Package.Name,
        //                                PackageAddress = pool.Package.Address,
        //                                TotalLPAmount = pool.TotalLpamount,
        //                                LiquidityTokens = pool.LiquidityPoolParts
        //                                                            .Where(i => i.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity)
        //                                                            .OrderBy(i => i.Order)
        //                                                            .Select(part =>
        //                                    new Models.Pools.Details.LiquidityPoolLiquidityToken()
        //                                    {
        //                                        TokenId = part.Token.Id,
        //                                        TokenResourceAddress = part.Token.ResourceAddress,
        //                                        TokenName = part.Token.Name,
        //                                        TokenSymbol = part.Token.Symbol,
        //                                        TokenIconURL = part.Token.IconUrl,
        //                                        TotalLiquidityAmount = part.Amount
        //                                    }
        //                                ).ToList(),

        //                                WithdrawableFees = pool.PoolRules.Any(i => i.PoolRuleTypeId == Shared.Keys.Database.PoolRuleType.FeeRule && i.FeeRule != null && i.FeeRule.FeeRuleCollectionStrategyId == Shared.Keys.Database.FeeRuleCollectionStrategy.AddToWithdrawableProfits)
        //                            }
        //                        );
        //    return queryable;
        //}
        //internal static async Task<List<Models.Pools.Details.LiquidityPool>> GetPoolsListAsync(PlanetCoreNativeDbContext planetCoreNativeDbContext)
        //{
        //    var queryable = await GetPoolsQueryableAsync(planetCoreNativeDbContext);
        //    var list = await queryable.ToListAsync();
        //    return list;
        //}
        //internal static async Task<Models.Pools.Details.LiquidityPool?> GetPoolDetailsAsync(PlanetCoreNativeDbContext planetCoreNativeDbContext, Guid liquidityPoolId)
        //{
        //    var queryable = await GetPoolsQueryableAsync(planetCoreNativeDbContext);
        //    var pool = await queryable
        //                        .Where(i => i.Id == liquidityPoolId)
        //                        .FirstOrDefaultAsync();
        //    return pool;
        //}


        internal static async Task FillIndexModelDataAsync(HttpContext context, Models.Pools.Index.Model model, ModelStateDictionary modelState)
        {
            var tasks = new List<Task<bool>>();
            var liquidityPoolsTask = GatewayData.LiquidityPool.GetAsync(context, modelState);
            var liquidityPoolsPartsTask = GatewayData.LiquidityPoolPart.GetAsync(context, modelState);
            var tokensTask = GatewayData.Token.GetAsync(context, modelState);
            var dataFillTask = liquidityPoolsTask.ContinueWith(async previousTask =>
            {
                var response = await previousTask;
                if (response == null)
                    return false;
                model.LiquidityPools = response.LiquidityPools;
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
        internal static async Task FillDetailsModelDataAsync(HttpContext context, Models.Pools.Details.Model model, Guid liquidityPoolId, ModelStateDictionary modelState)
        {
            var tasks = new List<Task<bool>>();
            var liquidityPoolTask = GatewayData.LiquidityPool.GetAsync(context, liquidityPoolId, modelState);
            var liquidityPoolsPartsTask = GatewayData.LiquidityPoolPart.GetAsync(context, liquidityPoolId, modelState);
            var tokensTask = GatewayData.Token.GetByLiquidityPoolIdAsync(context, liquidityPoolId, modelState);
            var poolRulesTask = GatewayData.PoolRule.GetAsync(context, liquidityPoolId, modelState);
            var dataFillTask = liquidityPoolTask.ContinueWith(async previousTask =>
            {
                var response = await previousTask;
                if (response == null)
                    return false;
                model.LiquidityPool = response.LiquidityPools.FirstOrDefault();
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
            dataFillTask = poolRulesTask.ContinueWith(async previousTask =>
            {
                var response = await previousTask;
                if (response == null)
                    return false;
                model.PoolRules = response.PoolRules;
                return true;
            });
            tasks.Add(dataFillTask.Unwrap());
            await Task.WhenAll(tasks);
        }
    }
}
