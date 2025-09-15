using PlanetCoreNative.Gateway.Models.BaseClasses.Get.GetList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.LiquidityTypes.Get.GetList
{
    public class Response : Get.Response, IGetListResponse
    {
        public List<LiquidityType>? LiquidityTypes { get; set; }
        public int? TotalItemsCount { get; set; }
    }
}
