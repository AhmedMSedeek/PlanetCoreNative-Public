using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Database.PoolLiquidityType
{
    internal class Access
    {
        private DAL.ORM.PlanetCoreNativeDbContext dbContext;
        internal Access(DAL.ORM.PlanetCoreNativeDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task GetAsync(Models.Database.PoolLiquidityType.Get.Request request, Models.Database.PoolLiquidityType.Get.Response response)
        {
            var queryable = dbContext.PoolLiquidityTypes.AsQueryable();
            queryable = await ApplyFilterFieldsAsync(queryable, request);
            var query = from item in queryable
                        select new Models.Database.PoolLiquidityType.Get.PoolLiquidityType()
                        {
                            Id = item.Id,
                            Name = item.Name,
                            Value = item.Value,
                            Order = item.Order,
                            IsDefaultSelection = item.IsDefaultSelection
                        };
            query = Logic.Helper.TryApplyOrderFields(query, request.OrderFields, response);
            if (query == null)
                return;
            response.TotalItemsCount = await query.CountAsync();
            query = query.Skip(request.Skip).Take(request.Take);
            response.PoolLiquidityTypes = await query.ToListAsync();
            response.Success = true;
        }
        private async Task<IQueryable<DAL.ORM.PoolLiquidityType>> ApplyFilterFieldsAsync(IQueryable<DAL.ORM.PoolLiquidityType> queryable, Models.Database.PoolLiquidityType.Get.Request request)
        {
            if (request.Ids != null)
                queryable = queryable.Where(i => request.Ids.Contains(i.Id));
            return queryable;
        }
    }
}
