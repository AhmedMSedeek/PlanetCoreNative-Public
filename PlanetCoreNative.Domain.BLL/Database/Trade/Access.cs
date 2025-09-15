using Microsoft.EntityFrameworkCore;
using PlanetCoreNative.DAL.ORM;
using Singulink.Numerics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Database.Trade
{
    internal class Access
    {
        private DAL.ORM.PlanetCoreNativeDbContext dbContext;
        internal Access(DAL.ORM.PlanetCoreNativeDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task GetListAsync(Models.Database.Trade.Get.GetList.Request request, Models.Database.Trade.Get.GetList.Response response)
        {
            var queryable = dbContext.Trades.AsQueryable();
            queryable = await ApplyFilterFieldsAsync(queryable, request);
            var query = from item in queryable
                        select new Models.Database.Trade.Get.GetList.Trade()
                        {
                            Id = item.Id,
                            LiquidityPoolId = item.LiquidityPoolId,
                            LiquidityPoolName = item.LiquidityPool.Name,
                            LiquidityPoolComponentAddress = item.LiquidityPool.ComponentAddress,
                            FromTokenId = item.FromTokenId,
                            FromTokenName = item.FromToken.Name,
                            FromTokenSymbol = item.FromToken.Symbol,
                            FromTokenIconURL = item.FromToken.IconUrl,
                            FromTokenResourceAddress = item.FromToken.ResourceAddress,
                            FromAmount = item.FromAmount,
                            ToTokenId = item.ToTokenId,
                            ToTokenName = item.ToToken.Name,
                            ToTokenSymbol = item.ToToken.Symbol,
                            ToTokenIconURL = item.ToToken.IconUrl,
                            ToTokenResourceAddress = item.ToToken.ResourceAddress,
                            ToAmount = item.ToAmount,
                            TransactionHash = item.TransactionHash,
                            Timestamp = item.TimeStamp
                        };
            query = Logic.Helper.TryApplyOrderFields(query, request.OrderFields, response);
            if (query == null)
                return;
            response.TotalItemsCount = await query.CountAsync();
            query = query.Skip(request.Skip).Take(request.Take);
            response.Trades = await query.ToListAsync();
            response.Success = true;
        }
        private async Task<IQueryable<DAL.ORM.Trade>> ApplyFilterFieldsAsync(IQueryable<DAL.ORM.Trade> queryable, Models.Database.Trade.Get.Request request)
        {
            if (request.Ids != null)
                queryable = queryable.Where(i => request.Ids.Contains(i.Id));
            if (request.LiquidityPoolsIds != null)
                queryable = queryable.Where(i => request.LiquidityPoolsIds.Contains(i.LiquidityPoolId));
            if (request.TokensIds != null)
                queryable = queryable.Where(i => request.TokensIds.Contains(i.FromTokenId) || request.TokensIds.Contains(i.ToTokenId));
            return queryable;
        }
        public async Task GetCountAsync(Models.Database.Trade.Get.GetCount.Request request, Models.Database.Trade.Get.GetCount.Response response)
        {
            var queryable = dbContext.Trades.AsQueryable();
            queryable = await ApplyFilterFieldsAsync(queryable, request);
            response.TradesCount = await queryable.CountAsync();
            response.Success = true;
        }
    }
}
