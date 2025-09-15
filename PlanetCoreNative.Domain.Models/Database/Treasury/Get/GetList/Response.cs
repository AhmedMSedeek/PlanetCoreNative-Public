using PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.Treasury.Get.GetList
{
    public class Response : Get.Response, IGetListResponse
    {
        public List<Treasury>? Treasuries { get; set; }
        public int? TotalItemsCount { get; set; }
    }
}
