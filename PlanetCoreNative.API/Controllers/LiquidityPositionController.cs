using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlanetCoreNative.API.CodeBase;

namespace PlanetCoreNative.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class LiquidityPositionController : ControllerBase
    {
        private readonly ILogger<LiquidityPositionController> _logger;
        public LiquidityPositionController(ILogger<LiquidityPositionController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Domain.Models.Database.LiquidityPosition.Get.Response> GetAsync(Domain.Models.Database.LiquidityPosition.Get.Request request)
        {
            var service = new Domain.BLL.Database.LiquidityPosition.Service(BasicData.DBOptions);
            var response = await service.GetListAsync(request);
            return response;
        }
    }
}
