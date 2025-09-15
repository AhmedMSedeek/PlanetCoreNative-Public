using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.Token.Get
{
    public class Request : BaseClasses.Get.Request
    {
        public List<Guid>? Ids { get; set; }
        public List<Guid>? LiquidityPoolsIds { get; set; }
        public List<Guid>? LiquidityTokensIds { get; set; }
        public bool? HasLiquidity { get; set; }
        public bool? ExistsInATreasury { get; set; }
        public List<string>? LPBadgesIds { get; set; }
    }
}
