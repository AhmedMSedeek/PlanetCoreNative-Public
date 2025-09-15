using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlanetCoreNative.API.CodeBase;

namespace PlanetCoreNative.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class PoolRuleController : ControllerBase
    {
        private readonly ILogger<PoolRuleController> _logger;
        public PoolRuleController(ILogger<PoolRuleController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Domain.Models.Database.PoolRule.Get.Response> GetAsync(Domain.Models.Database.PoolRule.Get.Request request)
        {
            var service = new Domain.BLL.Database.PoolRule.Service(BasicData.DBOptions);
            var response = await service.GetAsync(request);
            return response;
        }
    }
}
