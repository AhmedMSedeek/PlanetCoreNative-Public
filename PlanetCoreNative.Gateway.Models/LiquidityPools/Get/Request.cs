using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.LiquidityPools.Get
{
    public class Request : BaseClasses.Get.Request
    {
        public List<Guid>? Ids { get; set; }
        //public List<string>? LiquidityProvidersAddresses { get; set; }
        public bool FilterToUserLiquidity { get; set; }
        public string? AccountAddress { get; set; }
    }
}
