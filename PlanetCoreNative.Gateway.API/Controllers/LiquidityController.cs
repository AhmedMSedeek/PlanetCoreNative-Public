using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PlanetCoreNative.Gateway.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class LiquidityController : ControllerBase
    {
        private readonly ILogger<LiquidityController> _logger;

        public LiquidityController(ILogger<LiquidityController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Models.Liquidity.GetAddAmounts.Response> GetAddAmountsAsync(Models.Liquidity.GetAddAmounts.Request request)
        {
            var response = await CodeBase.Logic.Liquidity.GetAddAmountsAsync(request);
            return response;
        }
        [HttpPost]
        public async Task<Models.Liquidity.ConstructAddManifest.Response> ConstructAddManifestAsync(Models.Liquidity.ConstructAddManifest.Request request)
        {
            var response = await CodeBase.Logic.Liquidity.ConstructAddManifestAsync(request);
            return response;
        }
        [HttpPost]
        public async Task<Models.Liquidity.GetRemoveAmounts.Response> GetRemoveAmountsAsync(Models.Liquidity.GetRemoveAmounts.Request request)
        {
            var response = await CodeBase.Logic.Liquidity.GetRemoveAmountsAsync(request);
            return response;
        }
        [HttpPost]
        public async Task<Models.Liquidity.ConstructRemoveManifest.Response> ConstructRemoveManifestAsync(Models.Liquidity.ConstructRemoveManifest.Request request)
        {
            var response = await CodeBase.Logic.Liquidity.ConstructRemoveManifestAsync(request);
            return response;
        }
    }
}
