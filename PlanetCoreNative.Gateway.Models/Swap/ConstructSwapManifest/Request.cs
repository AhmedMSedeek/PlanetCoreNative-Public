using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.Swap.ConstructSwapManifest
{
    public class Request : BaseClasses.Request
    {
        public string AccountAddress { get; set; }
        public Guid FromTokenId { get; set; }
        public string FromAmount { get; set; }
        public Guid ToTokenId { get; set; }
    }
}
