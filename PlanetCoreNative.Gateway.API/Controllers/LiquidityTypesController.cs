using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PlanetCoreNative.Gateway.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class LiquidityTypesController : ControllerBase
    {
        private readonly ILogger<LiquidityTypesController> _logger;

        public LiquidityTypesController(ILogger<LiquidityTypesController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Models.LiquidityTypes.Get.GetList.Response> GetListAsync(Models.LiquidityTypes.Get.GetList.Request request)
        {
            var response = await CodeBase.Logic.LiquidityTypes.GetListAsync(request);
            return response;
        }
    }
}
