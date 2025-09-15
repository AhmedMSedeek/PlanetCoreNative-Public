using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlanetCoreNative.API.CodeBase;
using PlanetCoreNative.Domain.Models.Database.Treasury.Get.GetList;

namespace PlanetCoreNative.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class TreasuryController : ControllerBase
    {
        private readonly ILogger<TreasuryController> _logger;
        public TreasuryController(ILogger<TreasuryController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Response> GetListAsync(Request request)
        {
            var service = new Domain.BLL.Database.Treasury.Service(BasicData.DBOptions);
            var response = await service.GetListAsync(request);
            return response;
        }
    }
}
