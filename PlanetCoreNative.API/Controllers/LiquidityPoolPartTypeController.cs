using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlanetCoreNative.API.CodeBase;

namespace PlanetCoreNative.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class LiquidityPoolPartTypeController : ControllerBase
    {
        private readonly ILogger<LiquidityPoolPartTypeController> _logger;
        public LiquidityPoolPartTypeController(ILogger<LiquidityPoolPartTypeController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Domain.Models.Database.LiquidityPoolPartType.Get.Response> GetAsync(Domain.Models.Database.LiquidityPoolPartType.Get.Request request)
        {
            var service = new Domain.BLL.Database.LiquidityPoolPartType.Service(BasicData.DBOptions);
            var response = await service.GetAsync(request);
            return response;
        }
    }
}
