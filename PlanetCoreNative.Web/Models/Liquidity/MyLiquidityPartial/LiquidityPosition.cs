namespace PlanetCoreNative.Web.Models.Liquidity.MyLiquidityPartial
{
    public class LiquidityPosition
    {
        public string LPBadgeId { get; set; }
        public string LPAmount { get; set; }
        public List<LiquidityPositionToken> LiquidityPositionTokens { get; set; }
    }
}
