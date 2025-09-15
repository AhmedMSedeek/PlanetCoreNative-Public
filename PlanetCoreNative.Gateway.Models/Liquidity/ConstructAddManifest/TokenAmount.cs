using PlanetCoreNative.Gateway.Models.Tokens.Get;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Models.Liquidity.ConstructAddManifest
{
    public class TokenAmount
    {
        public Guid TokenId { get; set; }
        public string Amount { get; set; }
    }
}
