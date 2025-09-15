using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PlanetCoreNative.Gateway.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class SettingsController : ControllerBase
    {
        private readonly ILogger<SettingsController> _logger;

        public SettingsController(ILogger<SettingsController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Models.Settings.Get.GetUISettings.Response> GetUISettingsAsync(Models.Settings.Get.GetUISettings.Request request)
        {
            var response = await CodeBase.Logic.Settings.GetUISettingsAsync(request);
            return response;
        }
    }
}
