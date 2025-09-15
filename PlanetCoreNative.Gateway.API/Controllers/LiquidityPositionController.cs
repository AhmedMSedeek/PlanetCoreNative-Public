using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PlanetCoreNative.Gateway.API.Controllers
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
        public async Task<Models.LiquidityPosition.Get.GetList.Response> GetListAsync(Models.LiquidityPosition.Get.GetList.Request request)
        {
            var response = await CodeBase.Logic.LiquidityPositions.GetListAsync(request);
            return response;
        }
        [HttpPost]
        public async Task<Models.LiquidityPosition.ConstructWithdrawCollectedFeesManifest.Response> ConstructWithdrawCollectedFeesManifestAsync(Models.LiquidityPosition.ConstructWithdrawCollectedFeesManifest.Request request)
        {
            var response = await CodeBase.Logic.LiquidityPositions.ConstructWithdrawCollectedFeesManifestAsync(request);
            return response;
        }
        [HttpPost]
        public async Task<Models.LiquidityPosition.ConstructWithdrawLiquidityMiningRewardsManifest.Response> ConstructWithdrawLiquidityMiningRewardsManifestAsync(Models.LiquidityPosition.ConstructWithdrawLiquidityMiningRewardsManifest.Request request)
        {
            var response = await CodeBase.Logic.LiquidityPositions.ConstructWithdrawLiquidityMiningRewardsManifestAsync(request);
            return response;
        }
    }
}
