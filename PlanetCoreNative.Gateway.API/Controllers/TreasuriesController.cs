using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PlanetCoreNative.Gateway.API.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class TreasuriesController : ControllerBase
    {
        private readonly ILogger<TreasuriesController> _logger;

        public TreasuriesController(ILogger<TreasuriesController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Models.Treasuries.Get.Response> GetAsync(Models.Treasuries.Get.Request request)
        {
            var response = await CodeBase.Logic.Treasuries.GetAsync(request);
            return response;
        }
    }
}
