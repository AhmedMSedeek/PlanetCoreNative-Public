using PlanetCoreNative.Gateway.Models.FeeRules;
using PlanetCoreNative.Gateway.Models.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.LiquidityPools.Get.GetDetails
{
    public class LiquidityPoolDetails
    {
        public LiquidityPoolDetails()
        {
            Tags = new List<GetList.LiquidityPoolTag>();
            LiquidityTokens = new List<TokenLiquidity>();
            PoolRules = new List<PoolRules.PoolRuleSummary>();
        }
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string ComponentAddress { get; set; }
        public Guid? LiquidityTypeId { get; set; }
        public string? LiquidityTypeName { get; set; }
        public string? LPBadgeAddress { get; set; }
        public string? LiquidityMiningTokenAddress { get; set; }
        public Guid? PackageId { get; set; }
        public string? PackageName { get; set; }
        public string? PackageAddress { get; set; }
        public string? ManagerBadgeAddress { get; set; }
        public string? MemberBadgeAddress { get; set; }
        //public string? TotalLPAmount { get; set; }
        public int Order { get; set; }

        public List<GetList.LiquidityPoolTag> Tags { get; set; }
        public List<TokenLiquidity> LiquidityTokens { get; set; }
        public List<PoolRules.PoolRuleSummary> PoolRules { get; set; }

        public bool UserCanAddLiquidity { get; set; }
        public bool UserCanCreateMemberBadge { get; set; }
        public bool UserCanWithdrawManagerCollectedFees { get; set; }
    }
}
