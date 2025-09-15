using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Database.LiquidityPoolParticipant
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
        public async Task<Models.Database.LiquidityPoolParticipant.Get.GetList.Response> GetListAsync(Models.Database.LiquidityPoolParticipant.Get.GetList.Request request)
        {
            var response = new Models.Database.LiquidityPoolParticipant.Get.GetList.Response();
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
    }
}
