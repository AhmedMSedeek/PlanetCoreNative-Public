using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetTotalValueLocked
{
    public class Response : Get.Response
    {
        public decimal? TotalValueLockedUSD { get; set; }
        public decimal? TotalValueLockedXRD { get; set; }
    }
}
