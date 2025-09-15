using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace PlanetCoreNative.Web.Controllers
{
    public class TreasuryController : Controller
    {
        private readonly ILogger<TreasuryController> _logger;

        public TreasuryController(ILogger<TreasuryController> logger)
        {
            _logger = logger;
        }
        [HttpGet]
        public async Task<IActionResult> IndexAsync()
        {
            var model = new Models.Treasury.Index.Model();
            await CodeBase.Logic.Treasury.FillIndexModelDataAsync(HttpContext, model, ModelState);
            //var treasury = await _planetCoreNativeDbContext
            //                            .Treasuries
            //                            .OrderBy(i => i.Order)
            //                            .Select(treasury => new Models.Treasury.Index.Treasury()
            //                            {
            //                                Id = treasury.Id,
            //                                ComponentAddress = treasury.ComponentAddress,
            //                                TreasuryTokens = treasury
            //                                                    .TreasuryTokens
            //                                                    .OrderBy(i => i.Order)
            //                                                    .Select(treasuryToken => new Models.Treasury.Index.TreasuryToken()
            //                                                    {
            //                                                        TokenId = treasuryToken.Token.Id,
            //                                                        TokenName = treasuryToken.Token.Name,
            //                                                        TokenSymbol = treasuryToken.Token.Symbol,
            //                                                        TokenIconURL = treasuryToken.Token.IconUrl,
            //                                                        Amount = treasuryToken.Amount
            //                                                    })
            //                                                    .ToList()
            //                            })
            //                            .FirstOrDefaultAsync();
            //if (treasury == null)
            //    return NotFound();
            //model.Treasury = treasury;
            return View(model);
        }
    }
}
