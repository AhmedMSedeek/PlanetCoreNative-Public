using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PlanetCoreNative.Gateway.API.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class DashboardController : ControllerBase
    {
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(ILogger<DashboardController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Models.Dashboard.Get.Response> GetAsync(Models.Dashboard.Get.Request request)
        {
            var response = await CodeBase.Logic.Dashboard.GetAsync(request);
            return response;
        }
    }
}
