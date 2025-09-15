using Singulink.Numerics;

namespace PlanetCoreNative.Web.Models.Pools.Details
{
    public class LiquidityPoolLiquidityToken
    {
        public Guid TokenId { get; set; }
        public string? TokenResourceAddress { get; set; }
        public string? TokenName { get; set; }
        public string? TokenSymbol { get; set; }
        public string? TokenIconURL { get; set; }
        public string? TotalLiquidityAmount { get; set; }
    }
}
