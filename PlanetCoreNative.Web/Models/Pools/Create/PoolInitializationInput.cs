using System.ComponentModel.DataAnnotations;

namespace PlanetCoreNative.Web.Models.Pools.Create
{
    public class PoolInitializationInput
    {
        public PoolInitializationInput()
        {
            PoolName = string.Empty;
            InitialLiquidity = new List<TokenLiquidityAmount>();
            FeeRules = new List<FeeRule>();
        }
        public enum PoolTypeEnum
        {
            FullRange
        }
        public enum PoolLiquidityType
        {
            Private,
            Public
        }
        public string PoolName { get; set; }
        public List<TokenLiquidityAmount> InitialLiquidity { get; set; }
        [Required]
        public PoolTypeEnum? PoolType { get; set; }
        [Required]
        public PoolLiquidityType? LiquidityType { get; set; }
        public List<FeeRule> FeeRules { get; set; }

    }
}
