using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Database.LiquidityPosition
{
    internal class Access
    {
        private DAL.ORM.PlanetCoreNativeDbContext dbContext;
        internal Access(DAL.ORM.PlanetCoreNativeDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task GetAsync(Models.Database.LiquidityPosition.Get.Request request, Models.Database.LiquidityPosition.Get.Response response)
        {
            var queryable = dbContext.LiquidityPositions.AsQueryable();
            queryable = await ApplyFilterFieldsAsync(queryable, request);
            var query = from item in queryable
                        select new Models.Database.LiquidityPosition.Get.LiquidityPosition()
                        {
                            Id = item.Id,
                            LiquidityPoolId = item.LiquidityPoolId,
                            LPBadgeId = item.LpbadgeId,
                            LPAmount = item.Lpamount,
                            Order = item.Order
                        };
            query = Logic.Helper.TryApplyOrderFields(query, request.OrderFields, response);
            if (query == null)
                return;
            response.TotalItemsCount = await query.CountAsync();
            query = query.Skip(request.Skip).Take(request.Take);
            response.LiquidityPositions = await query.ToListAsync();
            response.Success = true;
        }
        private async Task<IQueryable<DAL.ORM.LiquidityPosition>> ApplyFilterFieldsAsync(IQueryable<DAL.ORM.LiquidityPosition> queryable, Models.Database.LiquidityPosition.Get.Request request)
        {
            if (request.Ids != null)
                queryable = queryable.Where(i => request.Ids.Contains(i.Id));
            if (request.LPBadgesIds != null)
                queryable = queryable.Where(i => request.LPBadgesIds.Contains(i.LpbadgeId));
            if (request.LiquidityProvidersAddresses != null)
                queryable = queryable.Where(i => request.LiquidityProvidersAddresses.Contains(i.AccountAddress));
            if (request.LiquidityPoolsIds != null)
                queryable = queryable.Where(i => request.LiquidityPoolsIds.Contains(i.LiquidityPoolId));
            return queryable;
        }
    }
}
