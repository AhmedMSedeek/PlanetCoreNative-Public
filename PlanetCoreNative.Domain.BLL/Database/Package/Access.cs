using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Database.Package
{
    internal class Access
    {
        private DAL.ORM.PlanetCoreNativeDbContext dbContext;
        internal Access(DAL.ORM.PlanetCoreNativeDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task GetListAsync(Models.Database.Package.Get.GetList.Request request, Models.Database.Package.Get.GetList.Response response)
        {
            var queryable = dbContext.Packages.AsQueryable();
            queryable = await ApplyFilterFieldsAsync(queryable, request);
            var query = from item in queryable
                        select new Models.Database.Package.Get.GetList.Package()
                        {
                            Id = item.Id,
                            Name = item.Name,
                            Address = item.Address,
                            Order = item.Order,
                            PackageTypeId = item.PackageTypeId,
                            LastSyncTimestamp = item.LastSyncTimestamp,
                            LastSyncTxId = item.LastSyncTxId,
                            CreationDate = item.CreationDate,
                            Version = item.Version
                        };
            query = Logic.Helper.TryApplyOrderFields(query, request.OrderFields, response);
            if (query == null)
                return;
            response.TotalItemsCount = await query.CountAsync();
            query = query.Skip(request.Skip).Take(request.Take);
            response.Packages = await query.ToListAsync();
            response.Success = true;
        }
        private async Task<IQueryable<DAL.ORM.Package>> ApplyFilterFieldsAsync(IQueryable<DAL.ORM.Package> queryable, Models.Database.Package.Get.Request request)
        {
            if (request.Ids != null)
                queryable = queryable.Where(i => request.Ids.Contains(i.Id));
            if (request.PackageTypeIds != null)
                queryable = queryable.Where(i => request.PackageTypeIds.Contains(i.PackageTypeId));
            return queryable;
        }
    }
}
