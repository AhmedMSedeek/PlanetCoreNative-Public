using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.Liquidity.GetRemoveAmounts
{
    public class Request : BaseClasses.Get.Request
    {
        public Guid LiquidityPoolId { get; set; }
        public string RemovePercentage { get; set; }
    }
}
