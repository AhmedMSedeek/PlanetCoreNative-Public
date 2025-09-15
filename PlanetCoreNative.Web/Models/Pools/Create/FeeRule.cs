using Singulink.Numerics;

namespace PlanetCoreNative.Web.Models.Pools.Create
{
    public class FeeRule : PoolRule
    {
        public enum FeeRuleType
        {
            Percentage,
            Fixed
        }
        public enum FeeRuleCollectionStrategy
        {
            AddToLiquidity = 0,
            AddToWithdrawableProfits = 1,
            AddToPoolManagerFees = 2
        }
        public FeeRuleType? RuleType { get; set; }
        public BigDecimal Value { get; set; }
        public string? ResourceAddress { get; set; }
        public FeeRuleCollectionStrategy? CollectionStrategy { get; set; }
        public List<Token>? Tokens { get; set; }
    }
}
