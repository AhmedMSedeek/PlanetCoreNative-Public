using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PlanetCoreNative.Gateway.API.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class LiquidityPoolsController : ControllerBase
    {
        private readonly ILogger<LiquidityPoolsController> _logger;

        public LiquidityPoolsController(ILogger<LiquidityPoolsController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Models.LiquidityPools.Get.GetList.Response> GetListAsync(Models.LiquidityPools.Get.GetList.Request request)
        {
            var response = await CodeBase.Logic.LiquidityPools.GetListAsync(request);
            return response;
        }
        [HttpPost]
        public async Task<Models.LiquidityPools.Get.GetDetails.Response> GetDetailsAsync(Models.LiquidityPools.Get.GetDetails.Request request)
        {
            var response = await CodeBase.Logic.LiquidityPools.GetDetailsAsync(request);
            return response;
        }
        [HttpPost]
        public async Task<Models.LiquidityPools.ConstructCreateManifest.Response> ConstructCreateManifestAsync(Models.LiquidityPools.ConstructCreateManifest.Request request)
        {
            var response = await CodeBase.Logic.LiquidityPools.ConstructCreateManifestAsync(request);
            return response;
        }
        [HttpPost]
        public async Task<Models.LiquidityPools.ConstructCreateMemberBadgeManifest.Response> ConstructCreateMemberBadgeManifestAsync(Models.LiquidityPools.ConstructCreateMemberBadgeManifest.Request request)
        {
            var response = await CodeBase.Logic.LiquidityPools.ConstructCreateMemberBadgeManifestAsync(request);
            return response;
        }
        [HttpPost]
        public async Task<Models.LiquidityPools.ConstructWithdrawManagerCollectedFeesManifest.Response> ConstructWithdrawManagerCollectedFeesManifestAsync(Models.LiquidityPools.ConstructWithdrawManagerCollectedFeesManifest.Request request)
        {
            var response = await CodeBase.Logic.LiquidityPools.ConstructWithdrawManagerCollectedFeesManifestAsync(request);
            return response;
        }
    }
}
