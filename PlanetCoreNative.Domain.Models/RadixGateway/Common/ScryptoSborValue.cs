using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common
{
    public class ScryptoSborValue
    {
        public string Raw_Hex { get; set; }
        public JObject Programmatic_Json { get; set; }
    }
}
