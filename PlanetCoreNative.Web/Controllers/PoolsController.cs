using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlanetCoreNative.Web.CodeBase.Logic;
using Singulink.Numerics;

namespace PlanetCoreNative.Web.Controllers
{
    public class PoolsController : Controller
    {
        private readonly ILogger<PoolsController> _logger;

        public class PoolUserRoles
        {
            public bool IsPrivatePoolManager { get; set; }
            public string? ManagerResourceAddress { get; set; }
            public string? ManagerBadgeId { get; set; }
            public bool IsPrivatePoolMember { get; set; }
            public string? MemberResourceAddress { get; set; }
            public string? MemberBadgeId { get; set; }
        }

        public PoolsController(ILogger<PoolsController> logger)
        {
            _logger = logger;
        }
        [HttpGet]
        public async Task<IActionResult> IndexAsync()
        {
            var model = new Models.Pools.Index.Model();
            await LiquidityPools.FillIndexModelDataAsync(HttpContext, model, ModelState);
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> DetailsAsync(Guid liquidityPoolId)
        {
            var model = new Models.Pools.Details.Model();
            await CodeBase.Logic.LiquidityPools.FillDetailsModelDataAsync(HttpContext, model, liquidityPoolId, ModelState);
            return View(model);
        }
        [HttpPost]
        public async Task<PoolUserRoles?> GetUserPoolRolesAsync(List<string> UserAddresses, Guid liquidityPoolId)
        {   
            //var pool = await LiquidityPools.GetPoolDetailsAsync(_planetCoreNativeDbContext, liquidityPoolId);
            var poolResponse = await CodeBase.GatewayData.LiquidityPool.GetAsync(HttpContext, liquidityPoolId, ModelState);
            if (poolResponse == null || poolResponse.LiquidityPools == null || !poolResponse.LiquidityPools.Any())
                return null;
            var pool = poolResponse.LiquidityPools.First();

            var nftsData = await CodeBase.RadixGateway.GetUserNFTsDataAsync(UserAddresses);
            if (nftsData == null)
                return null;

            var managerBadge = nftsData.FirstOrDefault(i => pool.PoolManagerBadgeAddress == i.ResourceAddress);
            var memberBadge = nftsData.FirstOrDefault(i => pool.PoolMemberBadgeAddress == i.ResourceAddress);

            var userRoles = new PoolUserRoles()
            {
                IsPrivatePoolManager = managerBadge.ResourceAddress != null,
                ManagerResourceAddress = pool.PoolManagerBadgeAddress,
                ManagerBadgeId = managerBadge.ResourceAddress != null ? managerBadge.NFIds.FirstOrDefault() : null,
                IsPrivatePoolMember = memberBadge.ResourceAddress != null,
                MemberResourceAddress = pool.PoolMemberBadgeAddress,
                MemberBadgeId = memberBadge.ResourceAddress != null ? memberBadge.NFIds.FirstOrDefault() : null
            };

            return userRoles;
        }


        #region Create
        [HttpGet]
        public async Task<IActionResult> CreateAsync()
        {
            var model = new Models.Pools.Create.Model();
            // minimum 2 liquidity items
            model.Input.InitialLiquidity.Add(new Web.Models.Pools.Create.TokenLiquidityAmount());
            model.Input.InitialLiquidity.Add(new Web.Models.Pools.Create.TokenLiquidityAmount());

            await LiquidityPools.FillCreateModelDataAsync(model);

            return View("~/Views/Pools/Create/Create.cshtml", model);
        }
        [HttpPost]
        public async Task<IActionResult> CreateAsync(Models.Pools.Create.Model model)
        {
            await LiquidityPools.FillCreateModelDataAsync(model);
            if (!ModelState.IsValid)
            {
                ViewBag.FireScript = false;
                return View("~/Views/Pools/Create/Create.cshtml", model);
            }

//            ViewBag.FireScript = true;
//            ViewBag.ScriptToFire = @"
//    alert('Yes!');
//    console.log(""manifest builder: "", manifest);
//";

            return View("~/Views/Pools/Create/Create.cshtml", model);
        }
        [HttpPost]
        public async Task<IActionResult> Create_InitialLiquidityRefreshAsync(List<Web.Models.Pools.Create.TokenLiquidityAmount> model, bool? addItem, int? removeItem)
        {

            if (addItem.HasValue && addItem.Value)
                model.Add(new Web.Models.Pools.Create.TokenLiquidityAmount { });
            if (removeItem.HasValue)
                model.RemoveAt(removeItem.Value);

            await LiquidityPools.FillTokenLiquidityAmountsDataAsync(model);

            ViewData.TemplateInfo.HtmlFieldPrefix = "Input.InitialLiquidity";

            return PartialView("~/Views/Pools/Create/_InitialLiquidity.cshtml", model);
        }
        [HttpPost]
        public async Task<IActionResult> Create_FeeRulesRefreshAsync(List<Web.Models.Pools.Create.FeeRule> model, bool? addItem, int? removeItem)
        {

            if (addItem.HasValue && addItem.Value)
                model.Add(new Web.Models.Pools.Create.FeeRule { });
            if (removeItem.HasValue)
                model.RemoveAt(removeItem.Value);

            await LiquidityPools.FillFeeRulesDataAsync(model);

            ViewData.TemplateInfo.HtmlFieldPrefix = "Input.FeeRules";

            return PartialView("~/Views/Pools/Create/_FeeRules.cshtml", model);
        }
        [HttpPost]
        public async Task<IActionResult> Create_FeeRuleRefresh(Web.Models.Pools.Create.FeeRule model, int itemIndex)
        {
            if (model.RuleType == Web.Models.Pools.Create.FeeRule.FeeRuleType.Fixed)
                await LiquidityPools.FillFeeRuleDataAsync(model);

            ViewData.TemplateInfo.HtmlFieldPrefix = string.Format("Input.FeeRules[{0}]", itemIndex);
            return PartialView("~/Views/Pools/Create/_FeeRule.cshtml", model);
        }
        #endregion
        public async Task<IActionResult> SwapAsync()
        {
            return View();
        }

        [HttpPost]
        public async Task<int?> GetPoolMajorVersionAsync(Guid liquidityPoolId)
        {
            var poolResponse = await CodeBase.GatewayData.LiquidityPool.GetAsync(HttpContext, liquidityPoolId, ModelState);
            if (poolResponse == null || (!poolResponse.Success) || !poolResponse.LiquidityPools.Any())
                return null;
            var pool = poolResponse.LiquidityPools.First();
            var packageMajorVersion = int.Parse(pool.PackageVersion.Remove(pool.PackageVersion.IndexOf(".")));
            return packageMajorVersion;
        }
    }
}
