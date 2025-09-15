using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PlanetCoreNative.Gateway.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class PoolTypesController : ControllerBase
    {
        private readonly ILogger<PoolTypesController> _logger;

        public PoolTypesController(ILogger<PoolTypesController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Models.PoolTypes.Get.GetList.Response> GetListAsync(Models.PoolTypes.Get.GetList.Request request)
        {
            var response = await CodeBase.Logic.PoolTypes.GetListAsync(request);
            return response;
        }
    }
}
