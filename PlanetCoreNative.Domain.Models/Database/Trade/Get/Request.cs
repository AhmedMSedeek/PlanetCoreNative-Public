using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.Trade.Get
{
    public class Request : BaseClasses.Get.Request
    {
        public List<Guid>? Ids { get; set; }
        public List<Guid>? LiquidityPoolsIds { get; set; }
        public List<Guid>? TokensIds { get; set; }
    }
}
