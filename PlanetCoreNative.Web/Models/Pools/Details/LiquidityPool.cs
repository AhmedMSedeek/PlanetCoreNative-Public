namespace PlanetCoreNative.Web.Models.Pools.Details
{
    public class LiquidityPool
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string ComponentAddress { get; set; }
        public Guid? LiquidityTypeId { get; set; }
        public string? LiquidityTypeName { get; set; }
        public string? PoolManagerBadgeAddress { get; set; }
        public string? PoolMemberBadgeAddress { get; set; }
        public string? LPBadgeAddress { get; set; }
        public string? LiquidityMiningTokenAddress { get; set; }
        public Guid PackageId { get; set; }
        public string PackageName { get; set; }
        public string PackageAddress { get; set; }
        public string TotalLPAmount { get; set; }





        public List<LiquidityPoolLiquidityToken> LiquidityTokens { get; set; }
        public bool WithdrawableFees { get; set; }
    }
}
