using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.Dashboard.Get
{
    public class Response : BaseClasses.Get.Response
    {
        public Dashboard? Dashboard { get; set; }
    }
}
