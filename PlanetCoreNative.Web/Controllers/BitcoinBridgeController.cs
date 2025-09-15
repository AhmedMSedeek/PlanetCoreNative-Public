using Microsoft.AspNetCore.Mvc;

namespace PlanetCoreNative.Web.Controllers
{
    public class BitcoinBridgeController : Controller
    {
        public async Task<IActionResult> IndexAsync()
        {
            return View();
        }
    }
}
