using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Database.LiquidityPoolParticipant
{
    public class Access
    {
        private DAL.ORM.PlanetCoreNativeDbContext dbContext;
        internal Access(DAL.ORM.PlanetCoreNativeDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task GetListAsync(Models.Database.LiquidityPoolParticipant.Get.GetList.Request request, Models.Database.LiquidityPoolParticipant.Get.GetList.Response response)
        {
            var queryable = dbContext.LiquidityPoolParticipants.AsQueryable();
            queryable = await ApplyFilterFieldsAsync(queryable, request);
            var query = from item in queryable
                        select new Models.Database.LiquidityPoolParticipant.Get.GetList.LiquidityPoolParticipant()
                        {
                            Id = item.Id,
                            LiquidityPoolId = item.LiquidityPoolId,
                            LiquidityPoolParticipantRoleId = item.LiquidityPoolParticipantRoleId,
                            BadgeId = item.BadgeId,
                            AccountAddress = item.AccountAddress
                        };
            query = Logic.Helper.TryApplyOrderFields(query, request.OrderFields, response);
            if (query == null)
                return;
            response.TotalItemsCount = await query.CountAsync();
            query = query.Skip(request.Skip).Take(request.Take);
            response.LiquidityPoolParticipants = await query.ToListAsync();
            response.Success = true;
        }
        private async Task<IQueryable<DAL.ORM.LiquidityPoolParticipant>> ApplyFilterFieldsAsync(IQueryable<DAL.ORM.LiquidityPoolParticipant> queryable, Models.Database.LiquidityPoolParticipant.Get.Request request)
        {
            if (request.Ids != null)
                queryable = queryable.Where(i => request.Ids.Contains(i.Id));
            if (request.LiquidityPoolsIds != null)
                queryable = queryable.Where(i => request.LiquidityPoolsIds.Contains(i.LiquidityPoolId));
            if (request.LiquidityPoolParticipantRolesIds != null)
                queryable = queryable.Where(i => request.LiquidityPoolParticipantRolesIds.Contains(i.LiquidityPoolParticipantRoleId));
            if (request.BadgesIds != null)
                queryable = queryable.Where(i => request.BadgesIds.Contains(i.BadgeId));
            if (request.AccountsAddresses != null)
                queryable = queryable.Where(i => request.AccountsAddresses.Contains(i.AccountAddress));

            return queryable;
        }
    }
}
