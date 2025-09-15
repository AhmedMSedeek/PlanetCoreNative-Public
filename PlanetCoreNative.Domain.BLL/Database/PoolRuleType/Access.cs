using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Database.PoolRuleType
{
    internal class Access
    {
        private DAL.ORM.PlanetCoreNativeDbContext dbContext;
        internal Access(DAL.ORM.PlanetCoreNativeDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task GetAsync(Models.Database.PoolRuleType.Get.Request request, Models.Database.PoolRuleType.Get.Response response)
        {
            var queryable = dbContext.PoolRuleTypes.AsQueryable();
            queryable = await ApplyFilterFieldsAsync(queryable, request);
            var query = from item in queryable
                        select new Models.Database.PoolRuleType.Get.PoolRuleType()
                        {
                            Id = item.Id,
                            Name = item.Name
                        };
            query = Logic.Helper.TryApplyOrderFields(query, request.OrderFields, response);
            if (query == null)
                return;
            response.TotalItemsCount = await query.CountAsync();
            query = query.Skip(request.Skip).Take(request.Take);
            response.PoolRuleTypes = await query.ToListAsync();
            response.Success = true;
        }
        private async Task<IQueryable<DAL.ORM.PoolRuleType>> ApplyFilterFieldsAsync(IQueryable<DAL.ORM.PoolRuleType> queryable, Models.Database.PoolRuleType.Get.Request request)
        {
            return queryable;
        }
    }
}
