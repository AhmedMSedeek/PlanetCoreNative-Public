using Microsoft.EntityFrameworkCore;
using PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetCount;
using PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Database.LiquidityPool
{
    internal class Access
    {
        private DAL.ORM.PlanetCoreNativeDbContext dbContext;
        internal Access(DAL.ORM.PlanetCoreNativeDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task GetListAsync(Models.Database.LiquidityPool.Get.GetList.Request request, Models.Database.LiquidityPool.Get.GetList.Response response)
        {
            var queryable = dbContext.LiquidityPools.AsQueryable();
            queryable = await ApplyFilterFieldsAsync(queryable, request);
            var query = from item in queryable
                        select new Models.Database.LiquidityPool.Get.GetList.LiquidityPool()
                        {
                            Id = item.Id,
                            Name = item.Name,
                            ComponentAddress = item.ComponentAddress,
                            Order = item.Order,
                            LiquidityTypeId = item.PoolLiquidityTypeId,
                            LiquidityTypeName = item.PoolLiquidityType == null ? null : item.PoolLiquidityType.Name,
                            PoolManagerBadgeAddress = item.PoolManagerBadgeAddress,
                            PoolMemberBadgeAddress = item.PoolMemberBadgeAddress,
                            LPBadgeAddress = item.LpbadgeAddress,
                            LiquidityMiningTokenAddress = item.LiquidityMiningTokenAddress,
                            PackageId = item.Package.Id,
                            PackageName = item.Package.Name,
                            PackageAddress = item.Package.Address,
                            PackageVersion = item.Package.Version,
                            LiquidityPoolTypeId = item.LiquidityPoolTypeId,
                            LiquidityPoolTypeName = item.LiquidityPoolType.Name,


                            TotalLPAmount = item.TotalLpamount,

                            WithdrawableFees = item.PoolRules.Any(i => i.PoolRuleTypeId == Shared.Keys.Database.PoolRuleType.FeeRule && i.FeeRule != null && i.FeeRule.FeeRuleCollectionStrategyId == Shared.Keys.Database.FeeRuleCollectionStrategy.AddToWithdrawableProfits)
                        };
            query = Logic.Helper.TryApplyOrderFields(query, request.OrderFields, response);
            if (query == null)
                return;
            response.TotalItemsCount = await query.CountAsync();
            query = query.Skip(request.Skip).Take(request.Take);
            response.LiquidityPools = await query.ToListAsync();
            response.Success = true;
        }
        private async Task<IQueryable<DAL.ORM.LiquidityPool>> ApplyFilterFieldsAsync(IQueryable<DAL.ORM.LiquidityPool> queryable, Models.Database.LiquidityPool.Get.Request request)
        {
            if (request.Ids != null)
                queryable = queryable.Where(i => request.Ids.Contains(i.Id));
            if (request.LiquidityTokensIds != null)
                queryable = queryable.Where(i => i.LiquidityPoolParts.Any(p => p.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity && request.LiquidityTokensIds.Contains(p.TokenId)));
            if (request.LPBadgesIds != null)
                queryable = queryable.Where(i => i.LiquidityPositions.Any(p => request.LPBadgesIds.Contains(p.LpbadgeId)));
            if (request.LiquidityProvidersAddresses != null)
                queryable = queryable.Where(i => i.LiquidityPositions.Any(p => request.LiquidityProvidersAddresses.Contains(p.AccountAddress)));

            queryable = queryable.Where(i => i.Id != new Guid("BDBC0377-BAA9-4F2C-A01F-99EFD4044618"));
            queryable = queryable.Where(i => i.LiquidityPoolStatusId == Shared.Keys.Database.LiquidityPoolStatus.Active);
            return queryable;
        }
        public async Task GetCountAsync(Models.Database.LiquidityPool.Get.GetCount.Request request, Models.Database.LiquidityPool.Get.GetCount.Response response)
        {
            var queryable = dbContext.LiquidityPools.AsQueryable();
            queryable = await ApplyFilterFieldsAsync(queryable, request);
            response.LiquidityPoolsCount = await queryable.CountAsync();
            response.Success = true;
        }
        public async Task GetTotalValueLockedAsync(Models.Database.LiquidityPool.Get.GetTotalValueLocked.Request request, Models.Database.LiquidityPool.Get.GetTotalValueLocked.Response response)
        {
            var xrdQuery = from poolPart in dbContext.LiquidityPoolParts
                           join tokenPrice in dbContext.VModifiedTokenPrices on poolPart.TokenId equals tokenPrice.TokenId
                           where
                                poolPart.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity
                                && tokenPrice.ReferenceTokenId == Shared.Keys.Database.Token.Radix
                           select
                                new { poolPart.Amount, tokenPrice.Price };
            var usdQuery = from poolPart in dbContext.LiquidityPoolParts
                           join tokenPrice in dbContext.VModifiedTokenPrices on poolPart.TokenId equals tokenPrice.TokenId
                           where
                                poolPart.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity
                                && tokenPrice.ReferenceTokenId == Shared.Keys.Database.Token.UnitedStatesDollar
                           select
                                new { poolPart.Amount, tokenPrice.Price };

            response.TotalValueLockedXRD = (await xrdQuery
                                                    .ToListAsync())
                                                    .Sum(i => decimal.Parse(i.Amount) * decimal.Parse(i.Price));
            response.TotalValueLockedUSD = (await usdQuery
                                                    .ToListAsync())
                                                    .Sum(i => decimal.Parse(i.Amount) * decimal.Parse(i.Price));
            response.Success = true;
        }
    }
}
