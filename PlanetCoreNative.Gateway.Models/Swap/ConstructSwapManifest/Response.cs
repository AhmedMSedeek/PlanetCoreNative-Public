using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.Swap.ConstructSwapManifest
{
    public class Response : BaseClasses.Response
    {
        public string OutputAmount { get; set; }
        public string Manifest { get; set; }
    }
}
