using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.LiquidityPools.ConstructCreateManifest
{
    public class Request : BaseClasses.Request
    {
        public string AccountAddress { get; set; }

        public string PoolName { get; set; }
        public Guid LiquidityTypeId { get; set; }
        public Guid PoolTypeId { get; set; }
        public List<InitialLiquidityEntry> InitialLiquidity { get; set; }
        public List<FeeRuleEntry> FeeRules { get; set; }
        public IndexPoolOptions? IndexPoolOptions { get; set; }
    }
}
