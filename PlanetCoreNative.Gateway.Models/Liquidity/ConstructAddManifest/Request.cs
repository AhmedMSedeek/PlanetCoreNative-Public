using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.Liquidity.ConstructAddManifest
{
    public class Request : BaseClasses.Request
    {
        public string AccountAddress { get; set; }

        public Guid LiquidityPoolId { get; set; }
        //public string? LPBadgeId { get; set; }
        //public string? MemberBadgeId { get; set; }
        public Guid? LiquidityPositionId { get; set; }
        public List<TokenAmount> TokensAmounts { get; set; }
    }
}
