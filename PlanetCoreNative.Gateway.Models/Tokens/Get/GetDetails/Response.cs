using PlanetCoreNative.Gateway.Models.BaseClasses.Get.GetDetails;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.Tokens.Get.GetDetails
{
    public class Response : Get.Response, IGetDetailsResponse
    {
        public List<TokenDetails>? Tokens { get; set; }
    }
}
