namespace PlanetCoreNative.Web.Models.Liquidity.MyLiquidityPartial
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
        public string LPBadgeAddress { get; set; }
        public string TotalLPAmount { get; set; }






        public string? ManagerBadgeId { get; set; }
        public string? MemberBadgeId { get; set; }

        public List<LiquidityPosition> LiquidityPositions { get; set; }

        public bool WithdrawableFees { get; set; }
    }
}
