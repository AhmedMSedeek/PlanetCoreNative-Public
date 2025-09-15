using PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.Trade.Get.GetList
{
    public class Response : Get.Response, IGetListResponse
    {
        public List<Trade>? Trades { get; set; }
        public int? TotalItemsCount { get; set; }
    }
}
