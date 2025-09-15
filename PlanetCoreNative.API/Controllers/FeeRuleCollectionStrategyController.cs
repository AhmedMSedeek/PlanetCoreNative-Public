using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlanetCoreNative.API.CodeBase;

namespace PlanetCoreNative.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class FeeRuleCollectionStrategyController : ControllerBase
    {
        private readonly ILogger<FeeRuleCollectionStrategyController> _logger;
        public FeeRuleCollectionStrategyController(ILogger<FeeRuleCollectionStrategyController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Domain.Models.Database.FeeRuleCollectionStrategy.Get.Response> GetAsync(Domain.Models.Database.FeeRuleCollectionStrategy.Get.Request request)
        {
            var service = new Domain.BLL.Database.FeeRuleCollectionStrategy.Service(BasicData.DBOptions);
            var response = await service.GetAsync(request);
            return response;
        }
    }
}
