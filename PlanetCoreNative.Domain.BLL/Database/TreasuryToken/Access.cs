using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Database.TreasuryToken
{
    internal class Access
    {
        private DAL.ORM.PlanetCoreNativeDbContext dbContext;
        internal Access(DAL.ORM.PlanetCoreNativeDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task GetListAsync(Models.Database.TreasuryToken.Get.GetList.Request request, Models.Database.TreasuryToken.Get.GetList.Response response)
        {
            var queryable = dbContext.TreasuryTokens.AsQueryable();
            queryable = await ApplyFilterFieldsAsync(queryable, request);
            var query = from item in queryable
                        select new Models.Database.TreasuryToken.Get.GetList.TreasuryToken()
                        {
                            Id = item.Id,
                            TreasuryId = item.TreasuryId,
                            TokenId = item.TokenId,
                            Amount = item.Amount,
                            Order = item.Order
                        };
            query = Logic.Helper.TryApplyOrderFields(query, request.OrderFields, response);
            if (query == null)
                return;
            response.TotalItemsCount = await query.CountAsync();
            query = query.Skip(request.Skip).Take(request.Take);
            response.TreasuryTokens = await query.ToListAsync();
            response.Success = true;
        }
        private async Task<IQueryable<DAL.ORM.TreasuryToken>> ApplyFilterFieldsAsync(IQueryable<DAL.ORM.TreasuryToken> queryable, Models.Database.TreasuryToken.Get.Request request)
        {
            if (request.TreasuriesIds != null)
                queryable = queryable.Where(i => request.TreasuriesIds.Contains(i.TreasuryId));
            return queryable;
        }
    }
}
