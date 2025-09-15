using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.LiquidityPosition.ConstructWithdrawLiquidityMiningRewardsManifest
{
    public class Request : BaseClasses.Request
    {
        public Guid LiquidityPositionId { get; set; }
        public string AccountAddress { get; set; }
    }
}
