using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.Dashboard.Get
{
    public class Dashboard
    {
        public int? LiquidityPoolsCount { get; set; }
        public int? LiquidityTokensCount { get; set; }
        public decimal? TotalValueLockedUSD { get; set; }
        public decimal? TotalValueLockedXRD { get; set; }
        public List<Tokens.Get.TokenSummary>? TrendingTokens { get; set; }
        public List<Proposals.Get.ProposalSummary>? Proposals { get; set; }
        public List<Treasuries.Get.TreasurySummary>? TreasuriesSummaries { get; set; }
    }
}
