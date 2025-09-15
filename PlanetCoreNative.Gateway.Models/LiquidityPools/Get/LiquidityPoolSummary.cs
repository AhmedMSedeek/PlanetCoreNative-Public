using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PlanetCoreNative.Gateway.Models.LiquidityPools.Get.GetList;
using PlanetCoreNative.Gateway.Models.Tokens;

namespace PlanetCoreNative.Gateway.Models.LiquidityPools.Get
{
    public class LiquidityPoolSummary
    {
        public LiquidityPoolSummary()
        {
            Tags = new List<LiquidityPoolTag>();
            LiquidityTokens = new List<TokenLiquidity>();
        }
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string ComponentAddress { get; set; }
        public int Order { get; set; }

        public List<LiquidityPoolTag> Tags { get; set; }
        public List<TokenLiquidity> LiquidityTokens { get; set; }

        public bool UserCanAddLiquidity { get; set; }
        public bool UserCanCreateMemberBadge { get; set; }
        public bool UserCanWithdrawManagerCollectedFees { get; set; }
    }
}
