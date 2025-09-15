using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.Tokens.Get.GetDetails
{
    public class TokenDetails
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Symbol { get; set; }
        public string ResourceAddress { get; set; }
        public string? IconURL { get; set; }
        public string? Volume24Hours { get; set; }
        public string? Volume7Days { get; set; }
        public decimal? PriceChangePercentage24Hours { get; set; }
        public decimal? PriceChangePercentage7Days { get; set; }
        public List<LiquidityPools.Get.LiquidityPoolSummary> LiquidityPools { get; set; }
    }
}
