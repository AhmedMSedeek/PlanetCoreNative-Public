using PlanetCoreNative.Domain.Models.Database.Token.Get.GetList;

namespace PlanetCoreNative.Web.Models.Pools.Details
{
    public class Model
    {
        public Domain.Models.Database.LiquidityPool.Get.GetList.LiquidityPool LiquidityPool { get; set; }
        public List<Domain.Models.Database.LiquidityPoolPart.Get.LiquidityPoolPart> LiquidityPoolParts { get; set; }
        public List<Token> Tokens { get; set; }
        public List<Domain.Models.Database.PoolRule.Get.PoolRule> PoolRules { get; set; }
    }
}
