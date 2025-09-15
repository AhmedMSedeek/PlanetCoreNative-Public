using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.LiquidityPools.ConstructCreateManifest
{
    public class FeeRuleEntry
    {
        public Guid FeeRuleTypeId { get; set; }
        public decimal Value { get; set; }
        public string? TokenResourceAddress { get; set; }
        public Guid CollectionStrategyId { get; set; }
    }
}
