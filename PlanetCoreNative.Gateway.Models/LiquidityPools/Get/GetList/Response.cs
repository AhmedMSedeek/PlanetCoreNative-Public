using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PlanetCoreNative.Gateway.Models.BaseClasses.Get.GetList;

namespace PlanetCoreNative.Gateway.Models.LiquidityPools.Get.GetList
{
    public class Response : Get.Response, IGetListResponse
    {
        public List<LiquidityPoolSummary>? LiquidityPools { get; set; }
        public int? TotalItemsCount { get; set; }
    }
}
