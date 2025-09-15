using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Database.TokenPrice
{
    internal class Access
    {
        private DAL.ORM.PlanetCoreNativeDbContext dbContext;
        internal Access(DAL.ORM.PlanetCoreNativeDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task GetListAsync(Models.Database.TokenPrice.Get.GetList.Request request, Models.Database.TokenPrice.Get.GetList.Response response)
        {
            var queryable = dbContext.TokenPrices.AsQueryable();
            queryable = await ApplyFilterFieldsAsync(queryable, request);
            var query = from item in queryable
                        select new Models.Database.TokenPrice.Get.GetList.TokenPrice()
                        {
                            Id = item.Id,
                            TokenId = item.TokenId,
                            ReferenceTokenId = item.ReferenceTokenId,
                            PriceSourceId = item.PriceSourceId,
                            LiquidityPoolId = item.LiquidityPoolId,
                            TokenPriceCalculationMethodId = item.TokenPriceCalculationMethodId,
                            Price = item.Price,
                            UpdateDate = item.UpdateDate
                        };
            query = Logic.Helper.TryApplyOrderFields(query, request.OrderFields, response);
            if (query == null)
                return;
            response.TotalItemsCount = await query.CountAsync();
            query = query.Skip(request.Skip).Take(request.Take);
            response.TokensPrices = await query.ToListAsync();
            response.Success = true;
        }
        private async Task<IQueryable<DAL.ORM.TokenPrice>> ApplyFilterFieldsAsync(IQueryable<DAL.ORM.TokenPrice> queryable, Models.Database.TokenPrice.Get.Request request)
        {
            if (request.Ids != null)
                queryable = queryable.Where(i => request.Ids.Contains(i.Id));
            if (request.TokensIds != null)
                queryable = queryable.Where(i => request.TokensIds.Contains(i.TokenId));
            if (request.ReferenceTokensIds != null)
                queryable = queryable.Where(i => request.ReferenceTokensIds.Contains(i.ReferenceTokenId));
            if (request.PriceSourcesIds != null)
                queryable = queryable.Where(i => request.PriceSourcesIds.Contains(i.PriceSourceId));
            if (request.LiquidityPoolsIds != null)
                queryable = queryable.Where(i => request.LiquidityPoolsIds.Contains(i.LiquidityPoolId));
            if (request.TokenPriceCalculationMethodsIds != null)
                queryable = queryable.Where(i => request.TokenPriceCalculationMethodsIds.Contains(i.TokenPriceCalculationMethodId));
            return queryable;
        }
    }
}
