using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlanetCoreNative.API.CodeBase;

namespace PlanetCoreNative.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class LiquidityPoolPartController : ControllerBase
    {
        private readonly ILogger<LiquidityPoolPartController> _logger;
        public LiquidityPoolPartController(ILogger<LiquidityPoolPartController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Domain.Models.Database.LiquidityPoolPart.Get.Response> GetAsync(Domain.Models.Database.LiquidityPoolPart.Get.Request request)
        {
            var service = new Domain.BLL.Database.LiquidityPoolPart.Service(BasicData.DBOptions);
            var response = await service.GetAsync(request);
            return response;
        }
    }
}
