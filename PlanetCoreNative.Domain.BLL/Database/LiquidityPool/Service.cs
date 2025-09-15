using Microsoft.EntityFrameworkCore;
using PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetCount;
using PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Database.LiquidityPool
{
    public class Service
    {
        private DAL.ORM.PlanetCoreNativeDbContext dbContext;
        public Service(DbContextOptions<DAL.ORM.PlanetCoreNativeDbContext> dbOptions) : this(new DAL.ORM.PlanetCoreNativeDbContext(dbOptions))
        { }
        public Service(DAL.ORM.PlanetCoreNativeDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<Models.Database.LiquidityPool.Get.GetList.Response> GetListAsync(Models.Database.LiquidityPool.Get.GetList.Request request)
        {
            var response = new Models.Database.LiquidityPool.Get.GetList.Response();
            try
            {
                var layer = new Access(dbContext);
                await layer.GetListAsync(request, response);
            }
            catch (Exception ex)
            {
                await Logic.Helper.HandleRequestExceptionAsync(ex, response);
            }
            response.Timestamp = DateTime.UtcNow;
            return response;
        }
        public async Task<Models.Database.LiquidityPool.Get.GetCount.Response> GetCountAsync(Models.Database.LiquidityPool.Get.GetCount.Request request)
        {
            var response = new Models.Database.LiquidityPool.Get.GetCount.Response();
            try
            {
                var layer = new Access(dbContext);
                await layer.GetCountAsync(request, response);
            }
            catch (Exception ex)
            {
                await Logic.Helper.HandleRequestExceptionAsync(ex, response);
            }
            response.Timestamp = DateTime.UtcNow;
            return response;
        }
        public async Task<Models.Database.LiquidityPool.Get.GetTotalValueLocked.Response> GetTotalValueLockedAsync(Models.Database.LiquidityPool.Get.GetTotalValueLocked.Request request)
        {
            var response = new Models.Database.LiquidityPool.Get.GetTotalValueLocked.Response();
            try
            {
                var layer = new Access(dbContext);
                await layer.GetTotalValueLockedAsync(request, response);
            }
            catch (Exception ex)
            {
                await Logic.Helper.HandleRequestExceptionAsync(ex, response);
            }
            response.Timestamp = DateTime.UtcNow;
            return response;
        }
    }
}
