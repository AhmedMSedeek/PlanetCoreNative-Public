using PlanetCoreNative.Gateway.Models.BaseClasses.Get.GetDetails;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.LiquidityPools.Get.GetDetails
{
    public class Response : LiquidityPools.Get.Response, IGetDetailsResponse
    {
        public List<LiquidityPoolDetails>? LiquidityPools { get; set; }
    }
}
