using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlanetCoreNative.Web.CodeBase;
using Singulink.Numerics;

namespace PlanetCoreNative.Web.Controllers
{
    public class TokensController : Controller
    {
        private readonly ILogger<TokensController> _logger;

        public TokensController(ILogger<TokensController> logger)
        {
            _logger = logger;
        }
        [HttpGet]
        public async Task<IActionResult> IndexAsync()
        {
            var model = new Models.Tokens.Index.Model();
            //model.Tokens = await _planetCoreNativeDbContext.Tokens
            //                            .Where(i => i.LiquidityPoolParts.Any(i => i.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity))
            //                            .OrderBy(i => i.Order)
            //                            .Select(token => new Models.Tokens.Index.Token()
            //                            {
            //                                Id = token.Id,
            //                                ResourceAddress = token.ResourceAddress,
            //                                Name = token.Name,
            //                                Symbol = token.Symbol,
            //                                IconURL = token.IconUrl
            //                            })
            //                            .ToListAsync();
            //var tokensLiquidity = await _planetCoreNativeDbContext.LiquidityPoolParts
            //                                                            .Where(i => i.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity)
            //                                                            .Select(part => new
            //                                                            {
            //                                                                TokenId = part.TokenId,
            //                                                                LiquididtyAmount = part.Amount
            //                                                            })
            //                                                            .ToListAsync();
            //foreach (var token in model.Tokens)
            //{
            //    BigDecimal liquidityAmount = 0;
            //    var tokenLiquidity = tokensLiquidity.Where(i => i.TokenId == token.Id).ToList();
            //    foreach (var item in tokenLiquidity)
            //    {
            //        liquidityAmount += BigDecimal.Parse(item.LiquididtyAmount);
            //    }
            //    token.TotalLiquidity = liquidityAmount.ToString();
            //}
            await CodeBase.Logic.Tokens.FillIndexModelDataAsync(HttpContext, model, ModelState);
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> DetailsAsync(Guid tokenId)
        {
            var model = new Models.Tokens.Details.Model();
            //var token_old = await _planetCoreNativeDbContext
            //                        .Tokens
            //                        .Where(i => i.Id == tokenId)
            //                        .Select(token => new Models.Tokens.Details.Token()
            //                        {
            //                            Id = token.Id,
            //                            Name = token.Name,
            //                            Symbol = token.Symbol,
            //                            IconURL = token.IconUrl,
            //                            ResourceAddress = token.ResourceAddress,
            //                            LiquidityPools = token
            //                                                .LiquidityPoolParts
            //                                                .Where(i => i.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity)
            //                                                .OrderBy(i => i.LiquidityPool.Order)
            //                                                .Select(poolPart => new Models.Tokens.Details.LiquidityPool()
            //                                                {
            //                                                    Id = poolPart.LiquidityPool.Id,
            //                                                    Name = poolPart.LiquidityPool.Name,
            //                                                    ComponentAddress = poolPart.LiquidityPool.ComponentAddress,
            //                                                    LiquidityTypeId = poolPart.LiquidityPool.PoolLiquidityTypeId,
            //                                                    LiquidityTypeName = poolPart.LiquidityPool.PoolLiquidityType == null ? null : poolPart.LiquidityPool.PoolLiquidityType.Name,
            //                                                    LiquidityTokens = poolPart
            //                                                                        .LiquidityPool
            //                                                                        .LiquidityPoolParts
            //                                                                        .Where(i => i.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity)
            //                                                                        .OrderBy(i => i.Order)
            //                                                                        .Select(tokenPoolPart => new Models.Tokens.Details.LiquidityPoolLiquidityToken()
            //                                                                        {
            //                                                                            TokenId = tokenPoolPart.Token.Id,
            //                                                                            TokenName = tokenPoolPart.Token.Name,
            //                                                                            TokenSymbol = tokenPoolPart.Token.Symbol,
            //                                                                            TokenIconURL = tokenPoolPart.Token.IconUrl,
            //                                                                            LiquidityAmount = tokenPoolPart.Amount
            //                                                                        })
            //                                                                        .ToList(),

            //                                                    WithdrawableFees = poolPart.LiquidityPool.PoolRules.Any(i => i.PoolRuleTypeId == Shared.Keys.Database.PoolRuleType.FeeRule && i.FeeRule != null && i.FeeRule.FeeRuleCollectionStrategyId == Shared.Keys.Database.FeeRuleCollectionStrategy.AddToWithdrawableProfits)
            //                                                })
            //                                                .ToList()
            //                        })
            //                        .FirstOrDefaultAsync();

            //model.Token = token;
            //model.Token.LiquidityPools = model.Token.LiquidityPools.Distinct().ToList();
            await CodeBase.Logic.Tokens.FillDetailsModelDataAsync(HttpContext, tokenId, model, ModelState);
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> SwapAsync()
        {
            return View();
        }
    }
}
