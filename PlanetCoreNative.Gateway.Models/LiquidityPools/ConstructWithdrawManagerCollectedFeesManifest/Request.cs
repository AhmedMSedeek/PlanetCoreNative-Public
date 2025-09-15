using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.LiquidityPools.ConstructWithdrawManagerCollectedFeesManifest
{
    public class Request : BaseClasses.Request
    {
        public Guid LiquidityPoolId { get; set; }
        public string AccountAddress { get; set; }
    }
}
