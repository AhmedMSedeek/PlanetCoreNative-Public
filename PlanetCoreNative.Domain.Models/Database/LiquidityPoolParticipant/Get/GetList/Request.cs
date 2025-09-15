using PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.LiquidityPoolParticipant.Get.GetList
{
    public class Request : Get.Request, IGetListRequest
    {
        public int Skip { get; set; }
        public int Take { get; set; }
        public List<OrderField>? OrderFields { get; set; }
    }
}
