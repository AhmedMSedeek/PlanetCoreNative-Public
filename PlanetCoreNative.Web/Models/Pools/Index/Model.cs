using PlanetCoreNative.Domain.Models.Database.Token.Get.GetList;

namespace PlanetCoreNative.Web.Models.Pools.Index
{
    public class Model
    {
        public List<Domain.Models.Database.LiquidityPool.Get.GetList.LiquidityPool> LiquidityPools { get; set; }
        public List<Domain.Models.Database.LiquidityPoolPart.Get.LiquidityPoolPart> LiquidityPoolsParts { get; set; }
        public List<Token> Tokens { get; set; }
    }
}
