using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlanetCoreNative.API.CodeBase;

namespace PlanetCoreNative.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class PoolLiquidityTypeController : ControllerBase
    {
        private readonly ILogger<PoolLiquidityTypeController> _logger;
        public PoolLiquidityTypeController(ILogger<PoolLiquidityTypeController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Domain.Models.Database.PoolLiquidityType.Get.Response> GetAsync(Domain.Models.Database.PoolLiquidityType.Get.Request request)
        {
            var service = new Domain.BLL.Database.PoolLiquidityType.Service(BasicData.DBOptions);
            var response = await service.GetAsync(request);
            return response;
        }
    }
}
