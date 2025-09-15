using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PlanetCoreNative.Gateway.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class FeeRuleCollectionStrategiesController : ControllerBase
    {
        private readonly ILogger<FeeRuleCollectionStrategiesController> _logger;

        public FeeRuleCollectionStrategiesController(ILogger<FeeRuleCollectionStrategiesController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Models.FeeRuleCollectionStrategies.Get.GetList.Response> GetListAsync(Models.FeeRuleCollectionStrategies.Get.GetList.Request request)
        {
            var response = await CodeBase.Logic.FeeRuleCollectionStrategies.GetListAsync(request);
            return response;
        }
    }
}
