using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get
{
    public class Request : BaseClasses.Get.Request
    {
        public List<Guid>? Ids { get; set; }
        public List<Guid>? LiquidityTokensIds { get; set; }
        public List<string>? LPBadgesIds { get; set; }
        public List<string>? LiquidityProvidersAddresses { get; set; }
    }
}
