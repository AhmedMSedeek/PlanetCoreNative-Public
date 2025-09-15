using PlanetCoreNative.Gateway.Models.Tokens;
using Singulink.Numerics;
using System.Text;
using System.Transactions;

namespace PlanetCoreNative.Gateway.API.CodeBase.Logic
{
    internal static class LiquidityPositions
    {
        internal static async Task<Models.LiquidityPosition.Get.GetList.Response> GetListAsync(Models.LiquidityPosition.Get.GetList.Request request)
        {
            var response = new Models.LiquidityPosition.Get.GetList.Response();

            List<string>? liquidityProvidersAddresses = null;
            if (request.FilterToUserLiquidity == true)
            {
                liquidityProvidersAddresses = new List<string>()
                {
                    request.AccountAddress
                };
            }
            var positionsTask = CodeBase.Domain.LiquidityPosition.GetListAsync(request.Ids, request.Skip, request.Take, liquidityProvidersAddresses, request.LiquidityPoolsIds, response);
            Task<PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetList.Response?> poolsTask = null;
            Task<PlanetCoreNative.Domain.Models.Database.LiquidityPoolPart.Get.Response?> poolsPartsTask = null;
            Task<PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Response?> tokensTask = null;
            Task<PlanetCoreNative.Domain.Models.Database.LiquidityPoolParticipant.Get.GetList.Response?> poolParticipantTask = null;
            var followingTask = positionsTask.ContinueWith(async previousTask =>
            {
                var previousTaskResponse = await previousTask;
                if (previousTaskResponse == null)
                    return false;
                var liquidityPoolsIds = previousTaskResponse.LiquidityPositions.Select(i => i.LiquidityPoolId).ToList();
                poolsTask = CodeBase.Domain.LiquidityPool.GetListAsync(liquidityPoolsIds, 0, int.MaxValue, response);
                poolsPartsTask = CodeBase.Domain.LiquidityPoolPart.GetAsync(liquidityPoolsIds, new List<Guid> { Shared.Keys.Database.LiquidityPoolPartType.Liquidity }, 0, int.MaxValue, response);
                tokensTask = CodeBase.Domain.Token.GetListAsync(null, liquidityPoolsIds, null, null, 0, int.MaxValue, response);
                if (request.AccountAddress != null)
                {
                    poolParticipantTask = Domain.LiquidityPoolParticipant.GetListAsync(null, liquidityPoolsIds, null, null, new List<string>() { request.AccountAddress }, 0, int.MaxValue, response);
                    await poolParticipantTask;
                }
                await Task.WhenAll(poolsTask, poolsPartsTask, tokensTask);
                return true;
            });

            var followingTaskResult = await followingTask.Unwrap();
            if (!followingTaskResult)
                return response;

            var positionsResponse = await positionsTask;
            if (positionsResponse == null)
                return response;

            var poolsResponse = await poolsTask;
            if (poolsResponse == null)
                return response;

            var poolsPartsResponse = await poolsPartsTask;
            if (poolsPartsResponse == null)
                return response;

            var tokensResponse = await tokensTask;
            if (tokensResponse == null)
                return response;

            PlanetCoreNative.Domain.Models.Database.LiquidityPoolParticipant.Get.GetList.Response? participantsResponse = null;
            List<PlanetCoreNative.Domain.Models.Database.LiquidityPoolParticipant.Get.GetList.LiquidityPoolParticipant> participants = null;
            if (poolParticipantTask != null)
            {
                participantsResponse = await poolParticipantTask;
                if (participantsResponse == null)
                    return response;
                participants = participantsResponse.LiquidityPoolParticipants;
            }

            var liquidityPositions = new List<Models.LiquidityPosition.Get.LiquidityPositionSummary>();
            foreach (var responsePosition in positionsResponse.LiquidityPositions)
            {
                var liquidityPool = poolsResponse.LiquidityPools.First(i => i.Id == responsePosition.LiquidityPoolId);
                var positionSummary = await ConstructLiquidityPositionSummaryAsync(responsePosition, liquidityPool, poolsPartsResponse.LiquidityPoolParts, tokensResponse.Tokens, participants);
                liquidityPositions.Add(positionSummary);
            }

            response.LiquidityPositions = liquidityPositions;
            response.TotalItemsCount = positionsResponse.TotalItemsCount;
            response.Success = true;
            response.Timestamp = DateTime.Now;
            return response;
        }
        private static async Task<Models.LiquidityPosition.Get.LiquidityPositionSummary> ConstructLiquidityPositionSummaryAsync(PlanetCoreNative.Domain.Models.Database.LiquidityPosition.Get.LiquidityPosition position, PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetList.LiquidityPool liquidityPool, List<PlanetCoreNative.Domain.Models.Database.LiquidityPoolPart.Get.LiquidityPoolPart> poolsParts, List<PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Token> tokens, List<PlanetCoreNative.Domain.Models.Database.LiquidityPoolParticipant.Get.GetList.LiquidityPoolParticipant>? poolsParticipants)
        {
            var positionSummary = new Models.LiquidityPosition.Get.LiquidityPositionSummary()
            {
                Id = position.Id,
                LPBadgeId = position.LPBadgeId,
                LPAmount = position.LPAmount,
                Order = position.Order
            };
            if (liquidityPool.LiquidityTypeId == Shared.Keys.Database.PoolLiquidityType.Public)
            {
                positionSummary.UserCanIncreasePosition = true;
                positionSummary.UserCanRemoveLiquidity = true;
                positionSummary.UserCanWithdrawCollectedFees = liquidityPool.WithdrawableFees;
                positionSummary.UserCanWithdrawLiquidityMiningRewards = true;
            }
            else if (liquidityPool.LiquidityTypeId == Shared.Keys.Database.PoolLiquidityType.Private)
            {
                var poolParticipants = poolsParticipants.Where(i => i.LiquidityPoolId == liquidityPool.Id).ToList();
                if (poolParticipants.Any(i => i.LiquidityPoolParticipantRoleId == Shared.Keys.Database.LiquidityPoolParticipantRole.PoolMember))
                {
                    positionSummary.UserCanIncreasePosition = true;
                    positionSummary.UserCanRemoveLiquidity = true;
                    positionSummary.UserCanWithdrawCollectedFees = liquidityPool.WithdrawableFees;
                    positionSummary.UserCanWithdrawLiquidityMiningRewards = true;
                }
            }
            positionSummary.LiquidityTokens = await ConstructPositionlLiquidityTokensAsync(liquidityPool, position, poolsParts, tokens);
            return positionSummary;
        }
        private static async Task<List<TokenLiquidity>> ConstructPositionlLiquidityTokensAsync(PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetList.LiquidityPool liquidityPool, PlanetCoreNative.Domain.Models.Database.LiquidityPosition.Get.LiquidityPosition position, List<PlanetCoreNative.Domain.Models.Database.LiquidityPoolPart.Get.LiquidityPoolPart> poolsParts, List<PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Token> tokens)
        {
            var liquidityTokens = new List<TokenLiquidity>();

            var parts = poolsParts.Where(i => i.LiquidityPoolId == liquidityPool.Id && i.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity).ToList();
            liquidityTokens = new List<TokenLiquidity>();
            foreach (var part in parts)
            {
                var poolTotalLPAmount = BigDecimal.Parse(liquidityPool.TotalLPAmount);
                var token = tokens
                                .Single(i => i.Id == part.TokenId);
                var poolToken = new Models.Tokens.TokenLiquidity()
                {
                    Token = await Tokens.ConstructTokenSummaryAsync(token)
                };
                var liquidityAmount = poolTotalLPAmount == 0 ? 0 : BigDecimal.Parse(part.Amount) * BigDecimal.Parse(position.LPAmount) / poolTotalLPAmount;
                liquidityAmount = BigDecimal.Truncate(liquidityAmount * (decimal)Math.Pow(10, 18)) / (decimal)Math.Pow(10, 18);
                poolToken.LiquidityAmount = liquidityAmount.ToString();
                liquidityTokens.Add(poolToken);
            }

            return liquidityTokens;
        }
        internal static async Task<Models.LiquidityPosition.ConstructWithdrawCollectedFeesManifest.Response> ConstructWithdrawCollectedFeesManifestAsync(Models.LiquidityPosition.ConstructWithdrawCollectedFeesManifest.Request request)
        {
            var response = new Models.LiquidityPosition.ConstructWithdrawCollectedFeesManifest.Response();
            var positionTask = CodeBase.Domain.LiquidityPosition.GetListAsync(new List<Guid>() { request.LiquidityPositionId }, 0, 1, null, null, response);
            Task<PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetList.Response?> poolTask = null;
            Task<PlanetCoreNative.Domain.Models.Database.LiquidityPoolParticipant.Get.GetList.Response?> poolParticipantTask = null;
            var followingTask = positionTask.ContinueWith(async previousTask =>
            {
                var previousTaskResponse = await previousTask;
                if (previousTaskResponse == null)
                    return false;
                var liquidityPoolId = previousTaskResponse.LiquidityPositions.Single().LiquidityPoolId;
                poolTask = CodeBase.Domain.LiquidityPool.GetListAsync(new List<Guid>() { liquidityPoolId }, 0, 1, response);
                poolParticipantTask = Domain.LiquidityPoolParticipant.GetListAsync(null, new List<Guid>() { liquidityPoolId }, new List<Guid>() { Shared.Keys.Database.LiquidityPoolParticipantRole.PoolMember } , null, new List<string>() { request.AccountAddress }, 0, 1, response);
                await Task.WhenAll(poolTask, poolParticipantTask);
                return true;
            });
            var followingTaskResult = await followingTask.Unwrap();
            if (!followingTaskResult)
                return response;

            var positionResponse = await positionTask;
            if (positionResponse == null)
                return response;

            var poolResponse = await poolTask;
            if (poolResponse == null)
                return response;

            var poolparticipantResponse = await poolParticipantTask;
            if (poolparticipantResponse == null)
                return response;

            var liquidityPool = poolResponse.LiquidityPools.First();
            var liquidityPosition = positionResponse.LiquidityPositions.First();

            var manifestBuilder = new StringBuilder();

            if(liquidityPool.LiquidityTypeId == Shared.Keys.Database.PoolLiquidityType.Private)
            {
                var poolParticipant = poolparticipantResponse.LiquidityPoolParticipants.First();
                var poolMemeberProof = $@"
                CALL_METHOD Address(""{request.AccountAddress}"") ""create_proof_of_non_fungibles"" Address(""{liquidityPool.PoolMemberBadgeAddress}"") Array<NonFungibleLocalId>(NonFungibleLocalId(""{poolParticipant.BadgeId}""));
                ";
                manifestBuilder.Append(poolMemeberProof);
            }
            var remainingManifestString = $@"
CALL_METHOD Address(""{request.AccountAddress}"") ""create_proof_of_non_fungibles"" Address(""{liquidityPool.LPBadgeAddress}"") Array<NonFungibleLocalId>(NonFungibleLocalId(""{liquidityPosition.LPBadgeId}""));
POP_FROM_AUTH_ZONE Proof(""lp_badge_proof"");

CALL_METHOD
    Address(""{liquidityPool.ComponentAddress}"")
    ""withdraw_collected_fees""
        Tuple
        (
            Proof(""lp_badge_proof"")
        );

CALL_METHOD Address(""{request.AccountAddress}"") ""deposit_batch"" Expression(""ENTIRE_WORKTOP"");
";
            manifestBuilder.Append(remainingManifestString);

            response.Manifest = manifestBuilder.ToString();
            response.Success = true;
            response.Timestamp = DateTime.Now;
            return response;
        }
        internal static async Task<Models.LiquidityPosition.ConstructWithdrawLiquidityMiningRewardsManifest.Response> ConstructWithdrawLiquidityMiningRewardsManifestAsync(Models.LiquidityPosition.ConstructWithdrawLiquidityMiningRewardsManifest.Request request)
        {
            var response = new Models.LiquidityPosition.ConstructWithdrawLiquidityMiningRewardsManifest.Response();
            var positionTask = CodeBase.Domain.LiquidityPosition.GetListAsync(new List<Guid>() { request.LiquidityPositionId }, 0, 1, null, null, response);
            Task<PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetList.Response?> poolTask = null;
            Task<PlanetCoreNative.Domain.Models.Database.LiquidityPoolParticipant.Get.GetList.Response?> poolParticipantTask = null;
            var followingTask = positionTask.ContinueWith(async previousTask =>
            {
                var previousTaskResponse = await previousTask;
                if (previousTaskResponse == null)
                    return false;
                var liquidityPoolId = previousTaskResponse.LiquidityPositions.Single().LiquidityPoolId;
                poolTask = CodeBase.Domain.LiquidityPool.GetListAsync(new List<Guid>() { liquidityPoolId }, 0, 1, response);
                poolParticipantTask = Domain.LiquidityPoolParticipant.GetListAsync(null, new List<Guid>() { liquidityPoolId }, new List<Guid>() { Shared.Keys.Database.LiquidityPoolParticipantRole.PoolMember }, null, new List<string>() { request.AccountAddress }, 0, 1, response);
                await Task.WhenAll(poolTask, poolParticipantTask);
                return true;
            });
            var followingTaskResult = await followingTask.Unwrap();
            if (!followingTaskResult)
                return response;

            var positionResponse = await positionTask;
            if (positionResponse == null)
                return response;

            var poolResponse = await poolTask;
            if (poolResponse == null)
                return response;

            var poolparticipantResponse = await poolParticipantTask;
            if (poolparticipantResponse == null)
                return response;

            var liquidityPool = poolResponse.LiquidityPools.First();
            var liquidityPosition = positionResponse.LiquidityPositions.First();

            var manifestBuilder = new StringBuilder();

            if (liquidityPool.LiquidityTypeId == Shared.Keys.Database.PoolLiquidityType.Private)
            {
                var poolParticipant = poolparticipantResponse.LiquidityPoolParticipants.First();
                var poolMemeberProof = $@"
                CALL_METHOD Address(""{request.AccountAddress}"") ""create_proof_of_non_fungibles"" Address(""{liquidityPool.PoolMemberBadgeAddress}"") Array<NonFungibleLocalId>(NonFungibleLocalId(""{poolParticipant.BadgeId}""));
                ";
                manifestBuilder.Append(poolMemeberProof);
            }
            var remainingManifestString = $@"
CALL_METHOD Address(""{request.AccountAddress}"") ""create_proof_of_non_fungibles"" Address(""{liquidityPool.LPBadgeAddress}"") Array<NonFungibleLocalId>(NonFungibleLocalId(""{liquidityPosition.LPBadgeId}""));
POP_FROM_AUTH_ZONE Proof(""lp_badge_proof"");

CALL_METHOD
    Address(""{liquidityPool.ComponentAddress}"")
    ""withdraw_liquidity_mining_rewards""
        Tuple
        (
            Proof(""lp_badge_proof"")
        );

CALL_METHOD Address(""{request.AccountAddress}"") ""deposit_batch"" Expression(""ENTIRE_WORKTOP"");
";
            manifestBuilder.Append(remainingManifestString);

            response.Manifest = manifestBuilder.ToString();
            response.Success = true;
            response.Timestamp = DateTime.Now;
            return response;
        }
    }
}
