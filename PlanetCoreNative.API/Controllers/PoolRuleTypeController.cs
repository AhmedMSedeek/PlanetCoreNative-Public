using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlanetCoreNative.API.CodeBase;

namespace PlanetCoreNative.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class PoolRuleTypeController : ControllerBase
    {
        private readonly ILogger<PoolRuleTypeController> _logger;
        public PoolRuleTypeController(ILogger<PoolRuleTypeController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Domain.Models.Database.PoolRuleType.Get.Response> GetAsync(Domain.Models.Database.PoolRuleType.Get.Request request)
        {
            var service = new Domain.BLL.Database.PoolRuleType.Service(BasicData.DBOptions);
            var response = await service.GetAsync(request);
            return response;
        }
    }
}
