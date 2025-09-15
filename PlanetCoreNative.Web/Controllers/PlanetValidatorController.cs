using Microsoft.AspNetCore.Mvc;

namespace PlanetCoreNative.Web.Controllers
{
    public class PlanetValidatorController : Controller
    {
        public async Task<IActionResult> IndexAsync()
        {
            return View();
        }
    }
}
