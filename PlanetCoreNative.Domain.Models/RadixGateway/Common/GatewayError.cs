using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common
{
    public class GatewayError
    {
        public GatewayErrorType Type { get; set; }
        public string Address { get; set; }
    }
}
