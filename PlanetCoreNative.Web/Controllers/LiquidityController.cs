using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlanetCoreNative.Web.CodeBase.Logic;
using Singulink.Numerics;
using System.Threading;

namespace PlanetCoreNative.Web.Controllers
{
    public class LiquidityController : Controller
    {
        private readonly ILogger<LiquidityController> _logger;
        public LiquidityController(ILogger<LiquidityController> logger)
        {
            _logger = logger;
        }
        public async Task<IActionResult> MyLiquidityAsync()
        {
            return View();
        }
        public async Task<IActionResult> MyLiquidityPartialAsync(List<string> UserAddresses)
        {
            //var model = new Models.Liquidity.MyLiquidityPartial.Model();
            //var nftsData = await CodeBase.RadixGateway.GetUserNFTsDataAsync(UserAddresses);
            //if (nftsData == null)
            //    return new EmptyResult();
            //var nftsIds = nftsData.SelectMany(i => i.NFIds).ToList();
            //var liquidityPools = await _planetCoreNativeDbContext
            //                    .LiquidityPools
            //                        .Where(i => i.LiquidityPositions.Any(p => nftsIds.Contains(p.LpbadgeId)))
            //                        .OrderBy(i => i.Order)
            //                        .Select(pool =>
            //                            new Models.Liquidity.MyLiquidityPartial.LiquidityPool()
            //                            {
            //                                Id = pool.Id,
            //                                ComponentAddress = pool.ComponentAddress,
            //                                Name = pool.Name,
            //                                PoolManagerBadgeAddress = pool.PoolManagerBadgeAddress,
            //                                PoolMemberBadgeAddress = pool.PoolMemberBadgeAddress,
            //                                LiquidityTypeId = pool.PoolLiquidityTypeId,
            //                                LiquidityTypeName = pool.PoolLiquidityType == null ? null : pool.PoolLiquidityType.Name,
            //                                LPBadgeAddress = pool.LpbadgeAddress,
            //                                TotalLPAmount = pool.TotalLpamount,
            //                                LiquidityPositions = pool
            //                                                        .LiquidityPositions
            //                                                        .Where(p => nftsIds.Contains(p.LpbadgeId))
            //                                                        .OrderBy(i => i.Order)
            //                                                        .Select(position =>
            //                                                            new Models.Liquidity.MyLiquidityPartial.LiquidityPosition()
            //                                                            {
            //                                                                LPBadgeId = position.LpbadgeId,
            //                                                                LPAmount = position.Lpamount,
            //                                                                LiquidityPositionTokens = pool
            //                                                                                            .LiquidityPoolParts
            //                                                                                            .OrderBy(i => i.Order)
            //                                                                                            .Where(i => i.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity)
            //                                                                                            .Select(part =>
            //                                                                                                new Models.Liquidity.MyLiquidityPartial.LiquidityPositionToken()
            //                                                                                                {
            //                                                                                                    TokenId = part.Token.Id,
            //                                                                                                    TokenResourceAddress = part.Token.ResourceAddress,
            //                                                                                                    TokenName = part.Token.Name,
            //                                                                                                    TokenSymbol = part.Token.Symbol,
            //                                                                                                    TokenIconURL = part.Token.IconUrl,
            //                                                                                                    TotalLiquidityAmount = part.Amount
            //                                                                                                }
            //                                                                                            )
            //                                                                                            .ToList()
            //                                                            }
            //                                                        )
            //                                                        .ToList(),

            //                                WithdrawableFees = pool.PoolRules.Any(i => i.PoolRuleTypeId == Shared.Keys.Database.PoolRuleType.FeeRule && i.FeeRule != null && i.FeeRule.FeeRuleCollectionStrategyId == Shared.Keys.Database.FeeRuleCollectionStrategy.AddToWithdrawableProfits)
            //                            }
            //                        )
            //                        .ToListAsync();
            //if (liquidityPools == null)
            //    return NotFound();
            //model.LiquidityPools_Old = liquidityPools;
            //foreach (var pool in model.LiquidityPools_Old)
            //{
            //    var managerBadge = nftsData.FirstOrDefault(i => pool.PoolManagerBadgeAddress == i.ResourceAddress);
            //    var memberBadge = nftsData.FirstOrDefault(i => pool.PoolMemberBadgeAddress == i.ResourceAddress);
            //    pool.ManagerBadgeId = managerBadge.ResourceAddress != null ? managerBadge.NFIds.FirstOrDefault() : null;
            //    pool.MemberBadgeId = memberBadge.ResourceAddress != null ? memberBadge.NFIds.FirstOrDefault() : null;

            //    if (pool.TotalLPAmount == null)
            //        continue;
            //    var totalLPAmount = BigDecimal.Parse(pool.TotalLPAmount);
            //    foreach (var position in pool.LiquidityPositions)
            //    {
            //        var positionLPAmount = BigDecimal.Parse(position.LPAmount);
            //        foreach (var token in position.LiquidityPositionTokens)
            //        {
            //            var totalTokenLiquidityAmount = BigDecimal.Parse(token.TotalLiquidityAmount);
            //            var tokenLiquidityAmount = totalTokenLiquidityAmount * positionLPAmount / totalLPAmount;
            //            tokenLiquidityAmount = BigDecimal.Truncate(tokenLiquidityAmount * (decimal)Math.Pow(10, 18)) / (decimal)Math.Pow(10, 18);
            //            token.LiquidityAmount = tokenLiquidityAmount.ToString();
            //        }
            //    }
            //}
            var model = new Models.Liquidity.MyLiquidityPartial.Model();
            await CodeBase.Logic.Liquidity.FillMyLiquidityPartialModelDataAsync(HttpContext, UserAddresses, model, ModelState);
            return View("~/Views/Liquidity/_MyLiquidityPartial.cshtml", model);
        }
        [HttpGet]
        public async Task<IActionResult> AddAsync(Guid liquidityPoolId, string? lpBadgeId)
        {
            var model = new Models.Liquidity.Add.Model();
            //var pool = await LiquidityPools.GetPoolDetailsAsync(_planetCoreNativeDbContext, liquidityPoolId);
            //if (pool == null)
            //    return NotFound();
            await CodeBase.Logic.Liquidity.FillAddModelDataAsync(HttpContext, model, liquidityPoolId, ModelState);
            model.LPBadgeId = lpBadgeId;
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> RemoveAsync(Guid liquidityPoolId, string? lpBadgeId)
        {
            var model = new Models.Liquidity.Remove.Model();
            await CodeBase.Logic.Liquidity.FillRemoveModelDataAsync(HttpContext, model, liquidityPoolId, lpBadgeId, ModelState);
            model.LPBadgeId = lpBadgeId;
            model.RemovePercentage = 100;



            //var pool = await LiquidityPools.GetPoolDetailsAsync(_planetCoreNativeDbContext, liquidityPoolId);
            //if (pool == null)
            //    return NotFound();
            //model.LiquidityPool = pool;
            //model.LPBadgeId = lpBadgeId;
            //model.RemovePercentage = 100;
            //var dbPool = 
            //model.LiquidityPosition = await _planetCoreNativeDbContext
            //                                .LiquidityPositions
            //                                .Where(i => i.LiquidityPoolId == liquidityPoolId && i.LpbadgeId == lpBadgeId)
            //                                .OrderBy(i => i.Order)
            //                                .Select(position =>
            //                                    new Models.Liquidity.MyLiquidityPartial.LiquidityPosition()
            //                                    {
            //                                        LPBadgeId = position.LpbadgeId,
            //                                        LPAmount = position.Lpamount,
            //                                        LiquidityPositionTokens = position.LiquidityPool
            //                                                                    .LiquidityPoolParts
            //                                                                    .OrderBy(i => i.Order)
            //                                                                    .Where(i => i.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity)
            //                                                                    .Select(part =>
            //                                                                        new Models.Liquidity.MyLiquidityPartial.LiquidityPositionToken()
            //                                                                        {
            //                                                                            TokenId = part.Token.Id,
            //                                                                            TokenResourceAddress = part.Token.ResourceAddress,
            //                                                                            TokenName = part.Token.Name,
            //                                                                            TokenSymbol = part.Token.Symbol,
            //                                                                            TokenIconURL = part.Token.IconUrl,
            //                                                                            TotalLiquidityAmount = part.Amount
            //                                                                        }
            //                                                                    )
            //                                                                    .ToList()
            //                                    }
            //                                )
            //                                .SingleOrDefaultAsync();
            //var totalLPAmount = BigDecimal.Parse(model.LiquidityPool.TotalLPAmount);
            //var positionLPAmount = BigDecimal.Parse(model.LiquidityPosition.LPAmount);
            //var poolLiquidityTokens = model.Tokens.Where(i => model.LiquidityPoolParts.Any(p => p.TokenId == i.Id)).ToList();
            //foreach (var token in poolLiquidityTokens)
            //{
            //    var totalTokenLiquidityAmount = BigDecimal.Parse(token.TotalLiquidity);
            //    var tokenLiquidityAmount = totalTokenLiquidityAmount * positionLPAmount / totalLPAmount;
            //    tokenLiquidityAmount = BigDecimal.Truncate(tokenLiquidityAmount * (decimal)Math.Pow(10, 18)) / (decimal)Math.Pow(10, 18);
            //    token.TotalLiquidity = tokenLiquidityAmount.ToString();
            //}
            return View(model);
        }
        [HttpPost]
        public async Task<Models.Liquidity.GetLiquidityAmounts.Model> GetLiquidityAmountsAsync(Guid liquidityPoolId, string tokenResourceAddress, string amount)
        {
            var model = new Models.Liquidity.GetLiquidityAmounts.Model();
            await CodeBase.Logic.Liquidity.FillLiquidityAmountsModelDataAsync(HttpContext, liquidityPoolId, tokenResourceAddress, amount, model, ModelState);
            return model;
        }
    }
}
