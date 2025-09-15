using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Database.PoolRule
{
    internal class Access
    {
        private DAL.ORM.PlanetCoreNativeDbContext dbContext;
        internal Access(DAL.ORM.PlanetCoreNativeDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task GetAsync(Models.Database.PoolRule.Get.Request request, Models.Database.PoolRule.Get.Response response)
        {
            var queryable = dbContext.PoolRules.AsQueryable();
            queryable = await ApplyFilterFieldsAsync(queryable, request);
            var query = from item in queryable
                        select new Models.Database.PoolRule.Get.PoolRule()
                        {
                            Id = item.Id,
                            LiquidityPoolId = item.LiquidityPoolId,
                            PoolRuleTypeId = item.PoolRuleTypeId,
                            PoolRuleTypeName = item.PoolRuleType.Name,
                            Order = item.Order,
                            FeeRule = item.FeeRule == null ? null : new Models.Database.PoolRule.Get.FeeRule()
                            {
                                Id = item.FeeRule.Id,
                                FeeRuleTypeId = item.FeeRule.FeeRuleTypeId,
                                FeeRuleTypeName = item.FeeRule.FeeRuleType.Name,
                                Value = item.FeeRule.Value,
                                TokenId = item.FeeRule.TokenId,
                                FeeRuleCollectionStrategyId = item.FeeRule.FeeRuleCollectionStrategyId,
                                FeeRuleCollectionStrategyName = item.FeeRule.FeeRuleCollectionStrategy.Name
                            }
                        };
            query = Logic.Helper.TryApplyOrderFields(query, request.OrderFields, response);
            if (query == null)
                return;
            response.TotalItemsCount = await query.CountAsync();
            query = query.Skip(request.Skip).Take(request.Take);
            response.PoolRules = await query.ToListAsync();
            response.Success = true;
        }
        private async Task<IQueryable<DAL.ORM.PoolRule>> ApplyFilterFieldsAsync(IQueryable<DAL.ORM.PoolRule> queryable, Models.Database.PoolRule.Get.Request request)
        {
            if (request.LiquidityPoolsIds != null)
                queryable = queryable.Where(i => request.LiquidityPoolsIds.Contains(i.LiquidityPoolId));
            if (request.FeeRuleTypeIds != null)
                queryable = queryable.Where(i => i.FeeRule != null && request.FeeRuleTypeIds.Contains(i.FeeRule.FeeRuleTypeId));
            if (request.FeeRuleCollectionStrategyIds != null)
                queryable = queryable.Where(i => i.FeeRule != null && request.FeeRuleCollectionStrategyIds.Contains(i.FeeRule.FeeRuleCollectionStrategyId));
            return queryable;
        }
    }
}
