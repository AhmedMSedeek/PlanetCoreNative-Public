using PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.FeeRuleType.Get
{
    public class Request : BaseClasses.Get.Request, BaseClasses.Get.GetList.IGetListRequest
    {
        public List<Guid>? Ids { get; set; }
        public int Skip { get; set; }
        public int Take { get; set; }
        public List<OrderField>? OrderFields { get; set; }
    }
}
