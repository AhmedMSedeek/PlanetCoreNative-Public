namespace PlanetCoreNative.Web.Models.Tokens.Details
{
    public class LiquidityPool
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string ComponentAddress { get; set; }
        public Guid? LiquidityTypeId { get; set; }
        public string? LiquidityTypeName { get; set; }
        public List<LiquidityPoolLiquidityToken> LiquidityTokens { get; set; }

        public bool WithdrawableFees { get; set; }
    }
}
