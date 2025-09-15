using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Dashboard
{
    public class Access
    {
        private DAL.ORM.PlanetCoreNativeDbContext dbContext;
        internal Access(DAL.ORM.PlanetCoreNativeDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task GetAsync(Models.Dashboard.Get.Request request, Models.Dashboard.Get.Response response)
        {
            var dashboard = new Models.Dashboard.Get.Dashboard();
            dashboard.LiquidityPoolsCount = await dbContext.LiquidityPools.CountAsync();
            dashboard.LiquidityTokensCount = await dbContext.Tokens
                                                                .Where(i => i.LiquidityPoolParts.Any(p => p.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity))
                                                                .CountAsync();
            response.Dashboard = dashboard;
            response.Success = true;
        }
    }
}
