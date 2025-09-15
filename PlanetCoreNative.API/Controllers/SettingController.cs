using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlanetCoreNative.API.CodeBase;
using PlanetCoreNative.Domain.Models.Database.Setting.Get.GetList;

namespace PlanetCoreNative.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class SettingController : ControllerBase
    {
        private readonly ILogger<SettingController> _logger;
        public SettingController(ILogger<SettingController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Response> GetListAsync(Request request)
        {
            var service = new Domain.BLL.Database.Setting.Service(BasicData.DBOptions);
            var response = await service.GetListAsync(request);
            return response;
        }
    }
}
