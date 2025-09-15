using Singulink.Numerics;

namespace PlanetCoreNative.Web.Models.Pools.Create
{
    public class TokenLiquidityAmount
    {
        public TokenLiquidityAmount()
        {
            ResourceAddress = string.Empty;
            //Tokens = new List<Token>();
        }
        public string ResourceAddress { get; set; }
        public BigDecimal Amount { get; set; }
        //public List<Token> Tokens { get; set; }
    }
}
