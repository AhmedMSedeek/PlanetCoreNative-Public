using PlanetCoreNative.Domain.Models.BaseClasses.Get.GetCount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.Database.Token.Get.GetCount
{
    public class Response : Get.Response, IGetCountResponse
    {
        public int? TokensCount { get; set; }
    }
}
