using PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.PoolRuleType.Get
{
    public class Response : BaseClasses.Get.Response, IGetListResponse
    {
        public List<PoolRuleType>? PoolRuleTypes { get; set; }
        public int? TotalItemsCount { get; set; }
    }
}
