using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlanetCoreNative.API.CodeBase;
using System;

namespace PlanetCoreNative.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class LiquidityPoolController : ControllerBase
    {
        private readonly ILogger<LiquidityPoolController> _logger;
        public LiquidityPoolController(ILogger<LiquidityPoolController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Domain.Models.Database.LiquidityPool.Get.GetList.Response> GetListAsync(Domain.Models.Database.LiquidityPool.Get.GetList.Request request)
        {
            var service = new Domain.BLL.Database.LiquidityPool.Service(BasicData.DBOptions);
            var response = await service.GetListAsync(request);
            return response;
        }
    }
}
