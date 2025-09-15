using PlanetCoreNative.Gateway.Models.LiquidityPools.Get;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.Settings.Get.GetUISettings
{
    public class Response : Get.Response
    {
        public List<Setting>? Settings { get; set; }
        public int? TotalItemsCount { get; set; }
    }
}
