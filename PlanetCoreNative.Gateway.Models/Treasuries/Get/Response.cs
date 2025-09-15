using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.Treasuries.Get
{
    public class Response : BaseClasses.Get.Response
    {
        public List<Treasury>? Treasuries { get; set; }
    }
}
