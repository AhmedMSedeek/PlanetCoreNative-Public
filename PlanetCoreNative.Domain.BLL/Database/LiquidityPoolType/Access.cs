using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Database.LiquidityPoolType
{
    internal class Access
    {
        private DAL.ORM.PlanetCoreNativeDbContext dbContext;
        internal Access(DAL.ORM.PlanetCoreNativeDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task GetListAsync(Models.Database.LiquidityPoolType.Get.GetList.Request request, Models.Database.LiquidityPoolType.Get.GetList.Response response)
        {
            var queryable = dbContext.LiquidityPoolTypes.AsQueryable();
            queryable = await ApplyFilterFieldsAsync(queryable, request);
            var query = from item in queryable
                        select new Models.Database.LiquidityPoolType.Get.GetList.LiquidityPoolType()
                        {
                            Id = item.Id,
                            Name = item.Name
                        };
            query = Logic.Helper.TryApplyOrderFields(query, request.OrderFields, response);
            if (query == null)
                return;
            response.TotalItemsCount = await query.CountAsync();
            query = query.Skip(request.Skip).Take(request.Take);
            response.LiquidityPoolTypes = await query.ToListAsync();
            response.Success = true;
        }
        private async Task<IQueryable<DAL.ORM.LiquidityPoolType>> ApplyFilterFieldsAsync(IQueryable<DAL.ORM.LiquidityPoolType> queryable, Models.Database.LiquidityPoolType.Get.Request request)
        {
            if (request.Ids != null)
                queryable = queryable.Where(i => request.Ids.Contains(i.Id));
            return queryable;
        }
    }
}
