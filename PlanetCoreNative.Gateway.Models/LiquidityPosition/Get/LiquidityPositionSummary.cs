using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PlanetCoreNative.Gateway.Models.Tokens;

namespace PlanetCoreNative.Gateway.Models.LiquidityPosition.Get
{
    public class LiquidityPositionSummary
    {
        public LiquidityPositionSummary()
        {
            LiquidityTokens = new List<TokenLiquidity>();
        }
        public Guid Id { get; set; }
        public List<TokenLiquidity> LiquidityTokens { get; set; }
        public string LPBadgeId { get; set; }
        public string LPAmount { get; set; }
        public int Order { get; set; }

        public bool UserCanIncreasePosition { get; set; }
        public bool UserCanRemoveLiquidity { get; set; }
        public bool UserCanWithdrawCollectedFees { get; set; }
        public bool UserCanWithdrawLiquidityMiningRewards { get; set; }
    }
}
