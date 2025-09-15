using PlanetCoreNative.Domain.Models.Database.Token.Get.GetList;
using PlanetCoreNative.Web.Models.Liquidity.MyLiquidityPartial;
using System.ComponentModel.DataAnnotations;

namespace PlanetCoreNative.Web.Models.Liquidity.Remove
{
    public class Model
    {
        public Domain.Models.Database.LiquidityPool.Get.GetList.LiquidityPool LiquidityPool { get; set; }
        public List<Domain.Models.Database.LiquidityPoolPart.Get.LiquidityPoolPart> LiquidityPoolParts { get; set; }
        public List<Token> Tokens { get; set; }
        public Domain.Models.Database.LiquidityPosition.Get.LiquidityPosition LiquidityPosition { get; set; }
        public string? LPBadgeId { get; set; }
        [Range(0, 100)]
        public decimal RemovePercentage { get; set; }
    }
}
