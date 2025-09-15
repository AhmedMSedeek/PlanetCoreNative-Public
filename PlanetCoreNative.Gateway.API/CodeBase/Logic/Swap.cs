using Singulink.Numerics;

namespace PlanetCoreNative.Gateway.API.CodeBase.Logic
{
    internal static class Swap
    {
        internal static async Task<Models.Swap.ConstructSwapManifest.Response> ConstructSwapManifestAsync(Models.Swap.ConstructSwapManifest.Request request)
        {
            var response = new Models.Swap.ConstructSwapManifest.Response();
            var swapAmountsTask = Domain.Swap.GetSwapAmountsAsync(request.FromTokenId, double.Parse(request.FromAmount), request.ToTokenId, response);
            var tokensTask = CodeBase.Domain.Token.GetListAsync(new List<Guid>() { request.FromTokenId, request.ToTokenId }, null, null, null, 0, int.MaxValue, response);
            Task<PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetList.Response?> poolsTask = null;
            var followingTask = swapAmountsTask.ContinueWith(async previousTask =>
            {
                var previousTaskResponse = await previousTask;
                if (previousTaskResponse == null)
                    return false;
                var liquidityPoolsIds = previousTaskResponse.InputAmounts.Select(i => i.LiquidityPoolId).ToList();
                poolsTask = CodeBase.Domain.LiquidityPool.GetListAsync(liquidityPoolsIds, 0, int.MaxValue, response);
                await poolsTask;
                return true;
            });
            await followingTask.Unwrap();

            var swapAmountsResponse = await swapAmountsTask;
            if (swapAmountsResponse == null)
                return response;

            var poolsResponse = await poolsTask;
            if (poolsResponse == null)
                return response;

            var tokensResponse = await tokensTask;
            if (tokensResponse == null || !tokensResponse.Success)
                return response;

            var manifest = await ConstructManifestAsync(request, poolsResponse.LiquidityPools, tokensResponse.Tokens, swapAmountsResponse.InputAmounts, response);
            if (manifest == null)
                return response;

            response.Manifest = manifest;
            response.OutputAmount = swapAmountsResponse.OutputAmount.ToString();
            response.Success = true;
            return response;
        }
        private static async Task<string?> ConstructManifestAsync(Models.Swap.ConstructSwapManifest.Request request, List<PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetList.LiquidityPool> liquidityPools, List<PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Token> tokens, List<PlanetCoreNative.Domain.Models.Logic.Swap.GetSwapAmounts.SwapInputAmount> swapInputs, Models.Swap.ConstructSwapManifest.Response response)
        {
            var inputToken = tokens.SingleOrDefault(i => i.Id == request.FromTokenId);
            if (inputToken == null)
            {
                response.Errors.Add(
                    new Models.BaseClasses.ErrorModel()
                    {
                        Message = "Incorrect input token Id!"
                    });
                return null;
            }
            var outputToken = tokens.SingleOrDefault(i => i.Id == request.ToTokenId);
            if (outputToken == null)
            {
                response.Errors.Add(
                    new Models.BaseClasses.ErrorModel()
                    {
                        Message = "Incorrect output token Id!"
                    });
                return null;
            }
            string manifest = "";

            var accountWithdraw = $@"
CALL_METHOD Address(""{request.AccountAddress}"") ""withdraw"" Address(""{inputToken.ResourceAddress}"") Decimal(""{request.FromAmount}"");
";
            manifest = manifest + accountWithdraw;

            for (int i = 0; i < swapInputs.Count; i++)
            {
                var swapInput = swapInputs[i];
                var pool = liquidityPools.Single(i => i.Id == swapInput.LiquidityPoolId);

                var bucketName = $"bucket{i}";
                var swapInstruction = $@"
TAKE_FROM_WORKTOP Address(""{inputToken.ResourceAddress}"") Decimal(""{swapInput.Amount}"") Bucket(""{bucketName}"");
CALL_METHOD
    Address(""{pool.ComponentAddress}"")
    ""swap""
        Tuple
        (
            Array<Tuple>        # input tokens
            (
                Tuple(Enum<0u8>(), Bucket(""{bucketName}""))       # swap tokens
                # Tuple(Enum<1u8>(), Bucket(""test_token_bucket2""))       # fee tokens
            ),
            Tuple               # required output
            (
                Address(""{outputToken.ResourceAddress}""),
                None
            )
        );
";
                manifest = manifest + swapInstruction;
            }

            var worktopClearInstruction = $@"
CALL_METHOD Address(""{request.AccountAddress}"") ""deposit_batch"" Expression(""ENTIRE_WORKTOP"");
";
            manifest = manifest + worktopClearInstruction;
            return manifest;
        }
    }
}
