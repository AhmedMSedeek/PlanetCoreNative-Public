using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlanetCoreNative.API.CodeBase;

namespace PlanetCoreNative.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class FeeRuleTypeController : ControllerBase
    {
        private readonly ILogger<FeeRuleTypeController> _logger;
        public FeeRuleTypeController(ILogger<FeeRuleTypeController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Domain.Models.Database.FeeRuleType.Get.Response> GetAsync(Domain.Models.Database.FeeRuleType.Get.Request request)
        {
            var service = new Domain.BLL.Database.FeeRuleType.Service(BasicData.DBOptions);
            var response = await service.GetAsync(request);
            return response;
        }
    }
}
