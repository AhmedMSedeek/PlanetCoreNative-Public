using Microsoft.EntityFrameworkCore;
using PlanetCoreNative.DAL.ORM;
using Singulink.Numerics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Database.Token
{
    internal class Access
    {
        private DAL.ORM.PlanetCoreNativeDbContext dbContext;
        internal Access(DAL.ORM.PlanetCoreNativeDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task GetListAsync(Models.Database.Token.Get.GetList.Request request, Models.Database.Token.Get.GetList.Response response)
        {
            var queryable = dbContext.Tokens.AsQueryable();
            queryable = await ApplyFilterFieldsAsync(queryable, request);
            var query = from item in queryable
                        select new Models.Database.Token.Get.GetList.Token()
                        {
                            Id = item.Id,
                            ResourceAddress = item.ResourceAddress,
                            Order = item.Order,
                            Name = item.Name,
                            Symbol = item.Symbol,
                            IconURL = item.IconUrl
                        };
            query = Logic.Helper.TryApplyOrderFields(query, request.OrderFields, response);
            if (query == null)
                return;
            response.TotalItemsCount = await query.CountAsync();
            query = query.Skip(request.Skip).Take(request.Take);
            response.Tokens = await query.ToListAsync();
            var tokensLiquidity = await dbContext.LiquidityPoolParts
                                                    .Where(i => i.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity)
                                                    .Select(part => new
                                                    {
                                                        TokenId = part.TokenId,
                                                        LiquididtyAmount = part.Amount
                                                    })
                                                    .ToListAsync();
            foreach (var token in response.Tokens)
            {
                BigDecimal liquidityAmount = 0;
                var tokenLiquidity = tokensLiquidity.Where(i => i.TokenId == token.Id).ToList();
                foreach (var item in tokenLiquidity)
                {
                    liquidityAmount += BigDecimal.Parse(item.LiquididtyAmount);
                }
                token.TotalLiquidity = liquidityAmount.ToString();
            }
            response.Success = true;
        }
        private async Task<IQueryable<DAL.ORM.Token>> ApplyFilterFieldsAsync(IQueryable<DAL.ORM.Token> queryable, Models.Database.Token.Get.Request request)
        {
            if (request.Ids != null)
                queryable = queryable.Where(i => request.Ids.Contains(i.Id));
            if (request.LiquidityPoolsIds != null)
            {
                queryable = queryable.Where(i =>
                                                i.LiquidityPoolParts.Any(p => request.LiquidityPoolsIds.Contains(p.LiquidityPoolId))
                                                || i.FeeRules.Any(f => request.LiquidityPoolsIds.Contains(f.IdNavigation.LiquidityPoolId))
                                            );
            }
            if (request.HasLiquidity.HasValue)
            {
                if (request.HasLiquidity.Value)
                    queryable = queryable.Where(i => i.LiquidityPoolParts.Any(p => p.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity && p.LiquidityPoolId != new Guid("BDBC0377-BAA9-4F2C-A01F-99EFD4044618")));
                else
                    queryable = queryable.Where(i => !i.LiquidityPoolParts.Any(p => p.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity && p.LiquidityPoolId != new Guid("BDBC0377-BAA9-4F2C-A01F-99EFD4044618")));
            }
            if (request.ExistsInATreasury.HasValue)
            {
                if (request.ExistsInATreasury.Value)
                    queryable = queryable.Where(i => i.TreasuryTokens.Any());
                else
                    queryable = queryable.Where(i => !i.TreasuryTokens.Any());
            }
            if(request.LPBadgesIds != null)
                queryable = queryable.Where(i => i.LiquidityPoolParts.Any(p => p.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity && p.LiquidityPool.LiquidityPositions.Any(pos => request.LPBadgesIds.Contains(pos.LpbadgeId))));
            if (request.LiquidityTokensIds != null)
                queryable = queryable.Where(i => i.LiquidityPoolParts.Any(p => p.LiquidityPool.LiquidityPoolParts.Any(part => part.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity && request.LiquidityTokensIds.Contains(part.TokenId))));
            return queryable;
        }
        public async Task GetCountAsync(Models.Database.Token.Get.GetCount.Request request, Models.Database.Token.Get.GetCount.Response response)
        {
            var queryable = dbContext.Tokens.AsQueryable();
            queryable = await ApplyFilterFieldsAsync(queryable, request);
            response.TokensCount = await queryable.CountAsync();
            response.Success = true;
        }
    }
}
