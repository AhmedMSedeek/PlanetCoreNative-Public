using Singulink.Numerics;

namespace PlanetCoreNative.Gateway.API.CodeBase.Domain
{
    internal static class Swap
    {
        internal static async Task<PlanetCoreNative.Domain.Models.Logic.Swap.GetSwapAmounts.Response?> GetSwapAmountsAsync(Guid fromTokenId, double fromAmount, Guid toTokenId, Models.BaseClasses.Response response)
        {
            var swapAmountsRequest = new PlanetCoreNative.Domain.Models.Logic.Swap.GetSwapAmounts.Request()
            {
                FromTokenId = fromTokenId,
                FromAmount = fromAmount,
                ToTokenId = toTokenId,
                Timestamp = DateTime.Now
            };
            var swapService = new PlanetCoreNative.Domain.BLL.Logic.Swap.Service(BasicData.DBOptions);
            var swapAmountsResponse = await swapService.GetSwapAmountsAsync(swapAmountsRequest);
            return swapAmountsResponse;
        }
    }
}
