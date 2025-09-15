using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.PoolRule.Get
{
    public class FeeRule
    {
        public Guid Id { get; set; }
        public Guid FeeRuleTypeId { get; set; }
        public string FeeRuleTypeName { get; set; }
        public string? Value { get; set; }
        public Guid? TokenId { get; set; }
        public Guid FeeRuleCollectionStrategyId { get; set; }
        public string FeeRuleCollectionStrategyName { get; set; }
    }
}
