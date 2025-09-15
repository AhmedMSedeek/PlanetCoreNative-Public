using PlanetCoreNative.Domain.Models.Database.Token.Get.GetList;

namespace PlanetCoreNative.Web.Models.Liquidity.MyLiquidityPartial
{
    public class Model
    {
        //public List<LiquidityPool> LiquidityPools_Old { get; set; }
        public List<Domain.Models.Database.LiquidityPool.Get.GetList.LiquidityPool> LiquidityPools { get; set; }
        public List<Domain.Models.Database.LiquidityPoolPart.Get.LiquidityPoolPart> LiquidityPoolsParts { get; set; }
        public List<Domain.Models.Database.LiquidityPosition.Get.LiquidityPosition> LiquidityPositions { get; set; }
        public List<Token> Tokens { get; set; }
        public List<UserBadge> UserBadges { get; set; }
    }
}
