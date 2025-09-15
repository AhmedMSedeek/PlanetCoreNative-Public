using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.Liquidity.GetRemoveAmounts
{
    public class Response : BaseClasses.Get.Response
    {
        public List<TokenSummaryAmount>? TokensAmounts { get; set; }
    }
}
