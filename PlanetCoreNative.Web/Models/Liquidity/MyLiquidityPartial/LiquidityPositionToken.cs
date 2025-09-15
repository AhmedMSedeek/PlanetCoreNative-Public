namespace PlanetCoreNative.Web.Models.Liquidity.MyLiquidityPartial
{
    public class LiquidityPositionToken
    {
        public Guid TokenId { get; set; }
        public string? TokenResourceAddress { get; set; }
        public string? TokenName { get; set; }
        public string? TokenSymbol { get; set; }
        public string? TokenIconURL { get; set; }
        public string? LiquidityAmount { get; set; }
        public string? TotalLiquidityAmount { get; set; }
    }
}
