using PlanetCoreNative.Gateway.Models.BaseClasses.Get.GetList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.Trades.Get.GetList
{
    public class Request : Get.Request, IGetListRequest
    {
        public List<Guid>? LiquidityPoolsIds { get; set; }
        public List<Guid>? TokensIds { get; set; }
        public int Skip { get; set; }
        public int Take { get; set; }
    }
}
