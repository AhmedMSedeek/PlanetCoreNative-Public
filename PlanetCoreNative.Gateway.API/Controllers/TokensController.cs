using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PlanetCoreNative.Gateway.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class TokensController : ControllerBase
    {
        private readonly ILogger<TokensController> _logger;

        public TokensController(ILogger<TokensController> logger)
        {
            _logger = logger;
        }
        [HttpPost]
        public async Task<Models.Tokens.Get.GetList.Response> GetListAsync(Models.Tokens.Get.GetList.Request request)
        {
            var response = await CodeBase.Logic.Tokens.GetListAsync(request);
            return response;
        }
        [HttpPost]
        public async Task<Models.Tokens.Get.GetDetails.Response> GetDetailsAsync(Models.Tokens.Get.GetDetails.Request request)
        {
            var response = await CodeBase.Logic.Tokens.GetDetailsAsync(request);
            return response;
        }
    }
}
