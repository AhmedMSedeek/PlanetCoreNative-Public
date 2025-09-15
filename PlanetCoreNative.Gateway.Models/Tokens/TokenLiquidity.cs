using PlanetCoreNative.Gateway.Models.Tokens.Get;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.Tokens
{
    public class TokenLiquidity
    {
        public TokenSummary Token { get; set; }
        public string LiquidityAmount { get; set; }
    }
}
