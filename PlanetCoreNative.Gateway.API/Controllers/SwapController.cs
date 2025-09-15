using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PlanetCoreNative.Gateway.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class SwapController : ControllerBase
    {
        private readonly ILogger<SwapController> _logger;

        public SwapController(ILogger<SwapController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Models.Swap.ConstructSwapManifest.Response> ConstructSwapManifestAsync(Models.Swap.ConstructSwapManifest.Request request)
        {
            var response = await CodeBase.Logic.Swap.ConstructSwapManifestAsync(request);
            return response;
        }
    }
}
