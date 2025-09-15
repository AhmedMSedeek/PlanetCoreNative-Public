namespace PlanetCoreNative.Web.Models.Liquidity.MyLiquidityPartial
{
    public class UserBadge
    {
        public enum UserBadgeType
        {
            ManagerBadge,
            MemberBadge
        }
        public Guid LiquidityPoolId { get; set; }
        public UserBadgeType BadgeType { get; set; }
        public string BadgeId { get; set; }
    }
}
