using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Database.Setting
{
    internal class Access
    {
        private DAL.ORM.PlanetCoreNativeDbContext dbContext;
        internal Access(DAL.ORM.PlanetCoreNativeDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task GetAsync(Models.Database.Setting.Get.GetList.Request request, Models.Database.Setting.Get.GetList.Response response)
        {
            var queryable = dbContext.Settings.AsQueryable();
            queryable = await ApplyFilterFieldsAsync(queryable, request);
            var query = from item in queryable
                        select new Models.Database.Setting.Get.Setting()
                        {
                            Id = item.Id,
                            Name = item.Name,
                            Value = item.Value
                        };
            query = Logic.Helper.TryApplyOrderFields(query, request.OrderFields, response);
            if (query == null)
                return;
            response.TotalItemsCount = await query.CountAsync();
            query = query.Skip(request.Skip).Take(request.Take);
            response.Settings = await query.ToListAsync();
            response.Success = true;
        }
        private async Task<IQueryable<DAL.ORM.Setting>> ApplyFilterFieldsAsync(IQueryable<DAL.ORM.Setting> queryable, Models.Database.Setting.Get.GetList.Request request)
        {
            if (request.Ids != null)
                queryable = queryable.Where(i => request.Ids.Contains(i.Id));
            return queryable;
        }
    }
}
