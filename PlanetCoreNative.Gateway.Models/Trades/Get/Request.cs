using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.Trades.Get
{
    public class Request : BaseClasses.Get.Request
    {
        public List<Guid>? Ids { get; set; }
    }
}
