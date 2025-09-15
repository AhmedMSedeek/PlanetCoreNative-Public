using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PlanetCoreNative.Gateway.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class TradesController : ControllerBase
    {
        private readonly ILogger<TradesController> _logger;

        public TradesController(ILogger<TradesController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Models.Trades.Get.GetList.Response> GetListAsync(Models.Trades.Get.GetList.Request request)
        {
            var response = await CodeBase.Logic.Trades.GetListAsync(request);
            return response;
        }
    }
}
