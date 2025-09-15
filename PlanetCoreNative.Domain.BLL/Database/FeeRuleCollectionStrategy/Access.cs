using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Database.FeeRuleCollectionStrategy
{
    internal class Access
    {
        private DAL.ORM.PlanetCoreNativeDbContext dbContext;
        internal Access(DAL.ORM.PlanetCoreNativeDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task GetAsync(Models.Database.FeeRuleCollectionStrategy.Get.Request request, Models.Database.FeeRuleCollectionStrategy.Get.Response response)
        {
            var queryable = dbContext.FeeRuleCollectionStrategies.AsQueryable();
            queryable = await ApplyFilterFieldsAsync(queryable, request);
            var query = from item in queryable
                        select new Models.Database.FeeRuleCollectionStrategy.Get.FeeRuleCollectionStrategy()
                        {
                            Id = item.Id,
                            Name = item.Name,
                            Value = item.Value,
                            Order = item.Order,
                            IsEnabled = item.IsEnabled,
                            IsDefaultSelection = item.IsDefaultSelection
                        };
            query = Logic.Helper.TryApplyOrderFields(query, request.OrderFields, response);
            if (query == null)
                return;
            response.TotalItemsCount = await query.CountAsync();
            query = query.Skip(request.Skip).Take(request.Take);
            response.FeeRuleCollectionStrategies = await query.ToListAsync();
            response.Success = true;
        }
        private async Task<IQueryable<DAL.ORM.FeeRuleCollectionStrategy>> ApplyFilterFieldsAsync(IQueryable<DAL.ORM.FeeRuleCollectionStrategy> queryable, Models.Database.FeeRuleCollectionStrategy.Get.Request request)
        {
            if (request.Ids != null)
                queryable = queryable.Where(i => request.Ids.Contains(i.Id));
            if (request.IsEnabled != null)
                queryable = queryable.Where(i => i.IsEnabled == request.IsEnabled);
            return queryable;
        }
    }
}
