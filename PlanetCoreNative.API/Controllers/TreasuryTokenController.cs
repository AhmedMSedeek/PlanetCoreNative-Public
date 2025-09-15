using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlanetCoreNative.API.CodeBase;
using PlanetCoreNative.Domain.Models.Database.TreasuryToken.Get.GetList;

namespace PlanetCoreNative.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class TreasuryTokenController : ControllerBase
    {
        private readonly ILogger<TreasuryTokenController> _logger;
        public TreasuryTokenController(ILogger<TreasuryTokenController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Response> GetListAsync(Request request)
        {
            var service = new Domain.BLL.Database.TreasuryToken.Service(BasicData.DBOptions);
            var response = await service.GetListAsync(request);
            return response;
        }
    }
}
