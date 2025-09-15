using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlanetCoreNative.API.CodeBase;
using PlanetCoreNative.Domain.Models.Database.Token.Get.GetList;

namespace PlanetCoreNative.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        private readonly ILogger<TokenController> _logger;
        public TokenController(ILogger<TokenController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Response> GetListAsync(Request request)
        {
            var service = new Domain.BLL.Database.Token.Service(BasicData.DBOptions);
            var response = await service.GetListAsync(request);
            return response;
        }
    }
}
