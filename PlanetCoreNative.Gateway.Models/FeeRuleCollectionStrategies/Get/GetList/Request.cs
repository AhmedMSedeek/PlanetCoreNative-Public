using PlanetCoreNative.Gateway.Models.BaseClasses.Get.GetList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.FeeRuleCollectionStrategies.Get.GetList
{
    public class Request : Get.Request, IGetListRequest
    {
        public Guid? PoolLiquidityTypeId { get; set; }
        public int Skip { get; set; }
        public int Take { get; set; }
    }
}
