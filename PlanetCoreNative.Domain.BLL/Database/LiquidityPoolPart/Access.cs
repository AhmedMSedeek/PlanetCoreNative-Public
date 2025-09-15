using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Database.LiquidityPoolPart
{
    internal class Access
    {
        private DAL.ORM.PlanetCoreNativeDbContext dbContext;
        internal Access(DAL.ORM.PlanetCoreNativeDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task GetAsync(Models.Database.LiquidityPoolPart.Get.Request request, Models.Database.LiquidityPoolPart.Get.Response response)
        {
            var queryable = dbContext.LiquidityPoolParts.AsQueryable();
            queryable = await ApplyFilterFieldsAsync(queryable, request);
            var query = from item in queryable
                        select new Models.Database.LiquidityPoolPart.Get.LiquidityPoolPart()
                        {
                            Id = item.Id,
                            LiquidityPoolId = item.LiquidityPoolId,
                            LiquidityPoolPartTypeId = item.LiquidityPoolPartTypeId,
                            TokenId = item.TokenId,
                            Amount = item.Amount,
                            Order = item.Order
                        };
            query = Logic.Helper.TryApplyOrderFields(query, request.OrderFields, response);
            if (query == null)
                return;
            response.TotalItemsCount = await query.CountAsync();
            query = query.Skip(request.Skip).Take(request.Take);
            response.LiquidityPoolParts = await query.ToListAsync();
            response.Success = true;
        }
        private async Task<IQueryable<DAL.ORM.LiquidityPoolPart>> ApplyFilterFieldsAsync(IQueryable<DAL.ORM.LiquidityPoolPart> queryable, Models.Database.LiquidityPoolPart.Get.Request request)
        {
            if (request.Ids != null)
                queryable = queryable.Where(i => request.Ids.Contains(i.Id));
            if (request.LiquidityPoolsIds != null)
                queryable = queryable.Where(i => request.LiquidityPoolsIds.Contains(i.LiquidityPoolId));
            if (request.LiquidityPoolPartTypesIds != null)
                queryable = queryable.Where(i => request.LiquidityPoolPartTypesIds.Contains(i.LiquidityPoolPartTypeId));
            if (request.LPBadgesIds != null)
                queryable = queryable.Where(i => i.LiquidityPool.LiquidityPositions.Any(p => request.LPBadgesIds.Contains(p.LpbadgeId)));
            if (request.TokensIds != null)
                queryable = queryable.Where(i => request.TokensIds.Contains(i.TokenId));
            return queryable;
        }
    }
}
