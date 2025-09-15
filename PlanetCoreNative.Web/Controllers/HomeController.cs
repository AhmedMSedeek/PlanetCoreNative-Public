using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlanetCoreNative.Web.Models;
using System.Diagnostics;

namespace PlanetCoreNative.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public async Task<IActionResult> IndexAsync()
        {
            var model = new Models.Home.Index.Model();
            //model.LiquidityPoolsCount = await _planetCoreNativeDbContext.LiquidityPools.CountAsync();
            //model.TokensCount = await _planetCoreNativeDbContext.Tokens
            //                            .Where(i => i.LiquidityPoolParts.Any(i => i.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity))
            //                            .CountAsync();
            await CodeBase.Logic.Home.FillIndexModelDataAsync(HttpContext, model, ModelState);
            return View(model);
        }
        public async Task<IActionResult> PrivacyAsync()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> ErrorAsync()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}