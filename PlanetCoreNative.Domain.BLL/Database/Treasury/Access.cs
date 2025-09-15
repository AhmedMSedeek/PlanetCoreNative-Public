using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Database.Treasury
{
    internal class Access
    {
        private DAL.ORM.PlanetCoreNativeDbContext dbContext;
        internal Access(DAL.ORM.PlanetCoreNativeDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task GetAsync(Domain.Models.Database.Treasury.Get.GetList.Request request, Domain.Models.Database.Treasury.Get.GetList.Response response)
        {
            var queryable = dbContext.Treasuries.AsQueryable();
            queryable = await ApplyFilterFieldsAsync(queryable, request);
            var query = from item in queryable
                        select new Models.Database.Treasury.Get.GetList.Treasury()
                        {
                            Id = item.Id,
                            PackageId = item.PackageId,
                            PackageName = item.Package.Name,
                            PackageAddress = item.Package.Address,
                            ComponentAddress = item.ComponentAddress,
                            Order = item.Order,
                            CreationDate = item.CreationDate
                        };
            query = Logic.Helper.TryApplyOrderFields(query, request.OrderFields, response);
            if (query == null)
                return;
            response.TotalItemsCount = await query.CountAsync();
            query = query.Skip(request.Skip).Take(request.Take);
            response.Treasuries = await query.ToListAsync();
            response.Success = true;
        }
        private async Task<IQueryable<DAL.ORM.Treasury>> ApplyFilterFieldsAsync(IQueryable<DAL.ORM.Treasury> queryable, Domain.Models.Database.Treasury.Get.GetList.Request request)
        {
            if (request.Ids != null)
                queryable = queryable.Where(i => request.Ids.Contains(i.Id));
            return queryable;
        }
    }
}
