using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.Liquidity.ConstructRemoveManifest
{
    public class Request : BaseClasses.Request
    {
        public string AccountAddress { get; set; }
        public Guid LiquidityPoolId { get; set; }
        public Guid LiquidityPositionId { get; set; }
        public string RemovePercentage { get; set; }
    }
}
