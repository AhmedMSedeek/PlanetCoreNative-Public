using PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.PoolRule.Get
{
    public class Request : BaseClasses.Get.Request, IGetListRequest
    {
        public List<Guid>? LiquidityPoolsIds { get; set; }
        public List<Guid>? FeeRuleTypeIds { get; set; }
        public List<Guid>? FeeRuleCollectionStrategyIds { get; set; }
        public int Skip { get; set; }
        public int Take { get; set; }
        public List<OrderField>? OrderFields { get; set; }
    }
}
