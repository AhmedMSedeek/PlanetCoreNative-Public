using PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.PoolLiquidityType.Get
{
    public class Response : BaseClasses.Get.Response, IGetListResponse
    {
        public List<PoolLiquidityType>? PoolLiquidityTypes { get; set; }
        public int? TotalItemsCount { get; set; }
    }
}
