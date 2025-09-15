using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.FeeRuleType.Get
{
    public class Response : BaseClasses.Get.Response, BaseClasses.Get.GetList.IGetListResponse
    {
        public List<FeeRuleType>? FeeRuleTypes { get; set; }
        public int? TotalItemsCount { get; set; }
    }
}
