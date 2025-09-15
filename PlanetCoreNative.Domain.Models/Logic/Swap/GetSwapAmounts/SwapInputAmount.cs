using Singulink.Numerics;

namespace PlanetCoreNative.Domain.Models.Logic.Swap.GetSwapAmounts
{
    public class SwapInputAmount
    {
        public Guid LiquidityPoolId { get; set; }
        public double Amount { get; set; }
    }
}
