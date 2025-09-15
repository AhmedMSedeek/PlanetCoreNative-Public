using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.LiquidityPools.ConstructCreateManifest
{
    public class InitialLiquidityEntry
    {
        public string TokenResourceAddress { get; set; }
        public string Amount { get; set; }
        public decimal? Weight { get; set; }
    }
}
