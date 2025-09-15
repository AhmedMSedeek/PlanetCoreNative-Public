namespace PlanetCoreNative.Web.Models.Tokens.Details
{
    public class Model
    {
        public Guid TokenId { get; set; }
        public List<Domain.Models.Database.Token.Get.GetList.Token> Tokens { get; set; }
        public List<Domain.Models.Database.LiquidityPool.Get.GetList.LiquidityPool> LiquidityPools { get; set; }
        public List<Domain.Models.Database.LiquidityPoolPart.Get.LiquidityPoolPart> LiquidityPoolsParts { get; set; }
    }
}
