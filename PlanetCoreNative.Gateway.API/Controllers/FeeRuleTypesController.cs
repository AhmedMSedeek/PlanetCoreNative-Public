using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PlanetCoreNative.Gateway.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class FeeRuleTypesController : ControllerBase
    {
        private readonly ILogger<FeeRuleTypesController> _logger;

        public FeeRuleTypesController(ILogger<FeeRuleTypesController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Models.FeeRuleTypes.Get.GetList.Response> GetListAsync(Models.FeeRuleTypes.Get.GetList.Request request)
        {
            var response = await CodeBase.Logic.FeeRuleTypes.GetListAsync(request);
            return response;
        }
    }
}
