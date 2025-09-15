using PlanetCoreNative.Gateway.Models.Liquidity;
using Singulink.Numerics;
using System.Text;
using System.Threading;

namespace PlanetCoreNative.Gateway.API.CodeBase.Logic
{
    internal static class Liquidity
    {
        internal static async Task<Models.Liquidity.GetAddAmounts.Response> GetAddAmountsAsync(Models.Liquidity.GetAddAmounts.Request request)
        {
            var response = new Models.Liquidity.GetAddAmounts.Response();
            var poolTask = Domain.LiquidityPool.GetListAsync(new List<Guid>() { request.LiquidityPoolId }, response);
            Task<PlanetCoreNative.Domain.Models.Database.LiquidityPoolPart.Get.Response?> poolPartsTask = null;
            Task<PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Response?> tokensTask = null;
            var dataFillTask = Task.WhenAll(poolTask).ContinueWith(async previousTask =>
            {
                await previousTask;
                var poolResponse = await poolTask;
                if (poolResponse == null)
                    return false;
                if (!poolResponse.LiquidityPools.Any())
                {
                    response.Errors.Add(new Models.BaseClasses.ErrorModel()
                    {
                        Message = "Invalid Liquidity Pool Id!"
                    });
                    return false;
                }
                var pool = poolResponse.LiquidityPools.First();
                if (pool.LiquidityPoolTypeId != Shared.Keys.Database.LiquidityPoolType.StandardPool)
                {
                    response.Errors.Add(new Models.BaseClasses.ErrorModel()
                    {
                        Message = "Cannot calculate liquidity add amounts for a non-standard pool!"
                    });
                    return false;
                }
                poolPartsTask = Domain.LiquidityPoolPart.GetAsync(new List<Guid>() { request.LiquidityPoolId }, new List<Guid>() { Shared.Keys.Database.LiquidityPoolPartType.Liquidity }, 0, int.MaxValue, response);
                tokensTask = Domain.Token.GetListAsync(new List<Guid>() { request.LiquidityPoolId }, true, response);
                return true;
            });
            var dataFillTaskResult = await dataFillTask.Unwrap();
            if (!dataFillTaskResult)
                return response;
            var decProvidedAmount = BigDecimal.Parse(request.ProvidedAmount);
            dataFillTask = Task.WhenAll(poolPartsTask, tokensTask).ContinueWith(async previousTask =>
            {
                await previousTask;
                var poolPartsResponse = await poolPartsTask;
                if (poolPartsResponse == null)
                    return false;
                var tokensResponse = await tokensTask;
                if (tokensResponse == null)
                    return false;
                var providedToken = tokensResponse.Tokens.FirstOrDefault(i => i.Id == request.TokenId);
                if (providedToken == null)
                    return false;
                var providedTokenLiquidityPart = poolPartsResponse.LiquidityPoolParts.FirstOrDefault(i => i.TokenId == providedToken.Id);
                if (providedTokenLiquidityPart == null)
                    return false;
                var providedTokenLiquidityAmount = BigDecimal.Parse(providedTokenLiquidityPart.Amount);
                var tokensAmounts = new List<TokenSummaryAmount>();
                foreach (var part in poolPartsResponse.LiquidityPoolParts)
                {
                    var tokenLiquidityAmount = BigDecimal.Parse(part.Amount);
                    var requiredAmount = tokenLiquidityAmount * decProvidedAmount / providedTokenLiquidityAmount;
                    var modifiedRequiredAmount = BigDecimal.Truncate(requiredAmount * (decimal)Math.Pow(10, 18)) / (decimal)Math.Pow(10, 18);
                    var partToken = tokensResponse.Tokens.Single(i => i.Id == part.TokenId);
                    if (partToken == null)
                        return false;
                    var tokenAmount = new Models.Liquidity.TokenSummaryAmount()
                    {
                        Token = await Tokens.ConstructTokenSummaryAsync(partToken),
                        Amount = modifiedRequiredAmount.ToString()
                    };
                    tokensAmounts.Add(tokenAmount);
                }
                response.TokensAmounts = tokensAmounts;
                return true;
            });
            dataFillTaskResult = await dataFillTask.Unwrap();
            if (!dataFillTaskResult)
                return response;
            response.Success = true;
            response.Timestamp = DateTime.Now;
            return response;
        }
        internal static async Task<Models.Liquidity.ConstructAddManifest.Response> ConstructAddManifestAsync(Models.Liquidity.ConstructAddManifest.Request request)
        {
            var response = new Models.Liquidity.ConstructAddManifest.Response();
            var poolResponseTask = Domain.LiquidityPool.GetListAsync(new List<Guid>() { request.LiquidityPoolId }, response);
            var partsTask = Domain.LiquidityPoolPart.GetAsync(new List<Guid>() { request.LiquidityPoolId }, new List<Guid>() { Shared.Keys.Database.LiquidityPoolPartType.Liquidity }, 0, int.MaxValue, response);
            var tokensTask = Domain.Token.GetListAsync(new List<Guid>() { request.LiquidityPoolId }, true, response);
            Task<PlanetCoreNative.Domain.Models.Database.LiquidityPosition.Get.Response>? liquidityPositionTask = null;
            if (request.LiquidityPositionId != null)
            {
                liquidityPositionTask = Domain.LiquidityPosition.GetListAsync(new List<Guid>() { request.LiquidityPositionId.Value }, 0, 1, null, null, response);
            }
            Task<PlanetCoreNative.Domain.Models.Database.LiquidityPoolParticipant.Get.GetList.Response>? liquidityPoolParticipantTask = null;
            var followingTask = poolResponseTask.ContinueWith(async previousTask =>
            {
                var previousTaskResponse = await previousTask;
                if (previousTaskResponse == null)
                    return false;
                if (!previousTaskResponse.LiquidityPools.Any())
                {
                    response.Errors.Add(new Models.BaseClasses.ErrorModel()
                    {
                        Message = $"Pool {request.LiquidityPoolId} not found"
                    });
                    return false;
                }
                var liquidityPool = previousTaskResponse.LiquidityPools.First();
                if (liquidityPool .LiquidityTypeId == Shared.Keys.Database.PoolLiquidityType.Private)
                {
                    liquidityPoolParticipantTask = Domain.LiquidityPoolParticipant.GetListAsync(new List<Guid>() { Shared.Keys.Database.LiquidityPoolParticipantRole.PoolMember }, new List<string>() { request.AccountAddress }, response);
                    await liquidityPoolParticipantTask;
                }
                return true;
            });
            var followingTaskResult = await followingTask.Unwrap();
            if (!followingTaskResult)
                return response;

            var poolResponse = await poolResponseTask;
            if (poolResponse == null)
                return response;

            var pool = poolResponse.LiquidityPools.First();

            var partsResponse = await partsTask;
            if (partsResponse == null)
                return response;

            var tokensResponse = await tokensTask;
            if (tokensResponse == null)
                return response;

            PlanetCoreNative.Domain.Models.Database.LiquidityPosition.Get.Response? positionResponse = null;
            if (request.LiquidityPositionId != null)
            {
                positionResponse = await liquidityPositionTask;
                if (positionResponse == null || !positionResponse.LiquidityPositions.Any())
                {
                    response.Errors.Add(new Models.BaseClasses.ErrorModel()
                    {
                        Message = $"Liquidity position with Id: {request.LiquidityPositionId} not found!"
                    });
                    return response;
                }
                if(positionResponse.LiquidityPositions.First().LiquidityPoolId != request.LiquidityPoolId)
                {
                    response.Errors.Add(new Models.BaseClasses.ErrorModel()
                    {
                        Message = $"Liquidity position does not belong to the defined liquidity pool!"
                    });
                    return response;
                }
            }

            var liquidityTokens = tokensResponse.Tokens.Where(i => partsResponse.LiquidityPoolParts.Any(p => p.TokenId == i.Id)).ToList();

            // validate all tokens exist in the request and no wrong tokens
            var tokensNotInThePool = request.TokensAmounts.Where(i => !liquidityTokens.Any(t => t.Id == i.TokenId)).ToList();
            if (tokensNotInThePool.Any())
            {
                foreach (var item in tokensNotInThePool)
                {
                    response.Errors.Add(new Models.BaseClasses.ErrorModel()
                    {
                        Message = $"Token {item.TokenId} not in the pool"
                    });
                }
                return response;
            }
            var missingTokens = liquidityTokens.Where(i => !request.TokensAmounts.Any(t => t.TokenId == i.Id)).ToList();
            if (missingTokens.Any())
            {
                foreach (var item in missingTokens)
                {
                    // send nly first token as erro
                    response.Errors.Add(new Models.BaseClasses.ErrorModel()
                    {
                        Message = $"Missing token {item.Id}"
                    });
                }
                return response;
            }

            var manifestBuilder = new StringBuilder();

            if (pool.LiquidityTypeId == Shared.Keys.Database.PoolLiquidityType.Private)
            {
                var liquidityPoolParticipantResponse = await liquidityPoolParticipantTask;
                if (liquidityPoolParticipantResponse == null)
                    return response;
                if (!liquidityPoolParticipantResponse.LiquidityPoolParticipants.Any())
                {
                    response.Errors.Add(new Models.BaseClasses.ErrorModel()
                    {
                        Message = $"User must have a member badge to add liquidity to this pool!"
                    });
                    return response;
                }
                var participant = liquidityPoolParticipantResponse.LiquidityPoolParticipants.First();

                var memberBadgeProof = $@"
                    CALL_METHOD Address(""{request.AccountAddress}"") ""create_proof_of_non_fungibles"" Address(""{pool.PoolMemberBadgeAddress}"") Array<NonFungibleLocalId>(NonFungibleLocalId(""{participant.BadgeId}""));
                    ";
                manifestBuilder.Append(memberBadgeProof);
            }

            var lpBadgeProof = "";

            if (request.LiquidityPositionId == null)
                lpBadgeProof = "None";
            else
            {
                var lpBadgeCreation = @$"
CALL_METHOD Address(""{request.AccountAddress}"") ""create_proof_of_non_fungibles"" Address(""{poolResponse.LiquidityPools.Single().LPBadgeAddress}"") Array<NonFungibleLocalId>(NonFungibleLocalId(""{positionResponse.LiquidityPositions.First().LPBadgeId}""));
POP_FROM_AUTH_ZONE Proof(""lp_badge_proof"");
";
                manifestBuilder.Append(lpBadgeCreation);
                lpBadgeProof = "Some(Proof(\"lp_badge_proof\"))";
            }

            var bucketNumber = 0;
            var buckets = "";
            foreach (var item in request.TokensAmounts)
            {
                bucketNumber += 1;

                var token = liquidityTokens.Single(i => i.Id == item.TokenId);
                var itemWithdrawal = $@"
CALL_METHOD Address(""{request.AccountAddress}"") ""withdraw"" Address(""{token.ResourceAddress}"") Decimal(""{item.Amount}"");
TAKE_FROM_WORKTOP Address(""{token.ResourceAddress}"") Decimal(""{item.Amount}"") Bucket(""bucket{bucketNumber}"");
";
                manifestBuilder.Append(itemWithdrawal);
                if (pool.LiquidityPoolTypeId == Shared.Keys.Database.LiquidityPoolType.StandardPool)
                    buckets = buckets + $@", Bucket(""bucket{bucketNumber}"")";
                else if (pool.LiquidityPoolTypeId == Shared.Keys.Database.LiquidityPoolType.IndexPool)
                    buckets = buckets + $@", Tuple(Bucket(""bucket{bucketNumber}""), None)";
            }
            buckets = buckets.Remove(0, 2);

            if (pool.LiquidityPoolTypeId == Shared.Keys.Database.LiquidityPoolType.StandardPool)
                buckets = "Array<Bucket>(" + buckets + ")";
            else if (pool.LiquidityPoolTypeId == Shared.Keys.Database.LiquidityPoolType.IndexPool)
                buckets = "Array<Tuple>(" + buckets + ")";



            var addMethod = $@"
CALL_METHOD
    Address(""{poolResponse.LiquidityPools.Single().ComponentAddress}"")
    ""add_liquidity""
        Tuple
        (
            {buckets},
            {lpBadgeProof}
        );
";
            manifestBuilder.Append(addMethod);

            var depositMethod = $@"
CALL_METHOD
    Address(""{request.AccountAddress}"")
    ""deposit_batch""
    Expression(""ENTIRE_WORKTOP"");
";
            manifestBuilder.Append(depositMethod);

            response.Manifest = manifestBuilder.ToString();
            response.Success = true;
            response.Timestamp = DateTime.Now;
            return response;
        }
        internal static async Task<Models.Liquidity.GetRemoveAmounts.Response> GetRemoveAmountsAsync(Models.Liquidity.GetRemoveAmounts.Request request)
        {
            var response = new Models.Liquidity.GetRemoveAmounts.Response();
            var poolTask = Domain.LiquidityPool.GetListAsync(new List<Guid>() { request.LiquidityPoolId }, response);
            Task<PlanetCoreNative.Domain.Models.Database.LiquidityPoolPart.Get.Response?> poolPartsTask = null;
            Task<PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Response?> tokensTask = null;
            var dataFillTask = Task.WhenAll(poolTask).ContinueWith(async previousTask =>
            {
                await previousTask;
                var poolResponse = await poolTask;
                if (poolResponse == null)
                    return false;
                if (!poolResponse.LiquidityPools.Any())
                {
                    response.Errors.Add(new Models.BaseClasses.ErrorModel()
                    {
                        Message = "Invalid Liquidity Pool Id!"
                    });
                    return false;
                }
                var pool = poolResponse.LiquidityPools.First();
                if (pool.LiquidityPoolTypeId != Shared.Keys.Database.LiquidityPoolType.StandardPool)
                {
                    response.Errors.Add(new Models.BaseClasses.ErrorModel()
                    {
                        Message = "Cannot calculate liquidity remove amounts for a non-standard pool!"
                    });
                    return false;
                }
                poolPartsTask = Domain.LiquidityPoolPart.GetAsync(new List<Guid>() { request.LiquidityPoolId }, new List<Guid>() { Shared.Keys.Database.LiquidityPoolPartType.Liquidity }, 0, int.MaxValue, response);
                tokensTask = Domain.Token.GetListAsync(new List<Guid>() { request.LiquidityPoolId }, true, response);
                return true;
            });
            var dataFillTaskResult = await dataFillTask.Unwrap();
            if (!dataFillTaskResult)
                return response;
            var decRemovePercentage = BigDecimal.Parse(request.RemovePercentage);
            dataFillTask = Task.WhenAll(poolPartsTask, tokensTask).ContinueWith(async previousTask =>
            {
                await previousTask;
                var poolPartsResponse = await poolPartsTask;
                if (poolPartsResponse == null)
                    return false;
                var tokensResponse = await tokensTask;
                if (tokensResponse == null)
                    return false;
                var tokensAmounts = new List<TokenSummaryAmount>();
                foreach (var part in poolPartsResponse.LiquidityPoolParts)
                {
                    var tokenLiquidityAmount = BigDecimal.Parse(part.Amount);
                    var requiredAmount = tokenLiquidityAmount * decRemovePercentage;
                    var modifiedRequiredAmount = BigDecimal.Truncate(requiredAmount * (decimal)Math.Pow(10, 18)) / (decimal)Math.Pow(10, 18);
                    var partToken = tokensResponse.Tokens.Single(i => i.Id == part.TokenId);
                    if (partToken == null)
                        return false;
                    var tokenAmount = new Models.Liquidity.TokenSummaryAmount()
                    {
                        Token = await Tokens.ConstructTokenSummaryAsync(partToken),
                        Amount = modifiedRequiredAmount.ToString()
                    };
                    tokensAmounts.Add(tokenAmount);
                }
                response.TokensAmounts = tokensAmounts;
                return true;
            });
            dataFillTaskResult = await dataFillTask.Unwrap();
            if (!dataFillTaskResult)
                return response;
            response.Success = true;
            response.Timestamp = DateTime.Now;
            return response;
        }
        internal static async Task<Models.Liquidity.ConstructRemoveManifest.Response> ConstructRemoveManifestAsync(Models.Liquidity.ConstructRemoveManifest.Request request)
        {
            var response = new Models.Liquidity.ConstructRemoveManifest.Response();
            var poolResponseTask = Domain.LiquidityPool.GetListAsync(new List<Guid>() { request.LiquidityPoolId }, response);
            var partsTask = Domain.LiquidityPoolPart.GetAsync(new List<Guid>() { request.LiquidityPoolId }, new List<Guid>() { Shared.Keys.Database.LiquidityPoolPartType.Liquidity }, 0, int.MaxValue, response);
            var tokensTask = Domain.Token.GetListAsync(new List<Guid>() { request.LiquidityPoolId }, true, response);
            var liquidityPositionTask = Domain.LiquidityPosition.GetListAsync(new List<Guid>() { request.LiquidityPositionId }, 0, 1, null, null, response);
            Task<PlanetCoreNative.Domain.Models.Database.LiquidityPoolParticipant.Get.GetList.Response>? liquidityPoolParticipantTask = null;
            var followingTask = poolResponseTask.ContinueWith(async previousTask =>
            {
                var previousTaskResponse = await previousTask;
                if (previousTaskResponse == null)
                    return false;
                if (!previousTaskResponse.LiquidityPools.Any())
                {
                    response.Errors.Add(new Models.BaseClasses.ErrorModel()
                    {
                        Message = $"Pool {request.LiquidityPoolId} not found"
                    });
                    return false;
                }
                var liquidityPool = previousTaskResponse.LiquidityPools.First();
                if (liquidityPool.LiquidityTypeId == Shared.Keys.Database.PoolLiquidityType.Private)
                {
                    liquidityPoolParticipantTask = Domain.LiquidityPoolParticipant.GetListAsync(new List<Guid>() { Shared.Keys.Database.LiquidityPoolParticipantRole.PoolMember }, new List<string>() { request.AccountAddress }, response);
                    await liquidityPoolParticipantTask;
                }
                return true;
            });
            var followingTaskResult = await followingTask.Unwrap();
            if (!followingTaskResult)
                return response;

            var poolResponse = await poolResponseTask;
            if (poolResponse == null)
                return response;

            var pool = poolResponse.LiquidityPools.First();

            var partsResponse = await partsTask;
            if (partsResponse == null)
                return response;

            var tokensResponse = await tokensTask;
            if (tokensResponse == null)
                return response;

            var positionResponse = await liquidityPositionTask;
            if (positionResponse == null || !positionResponse.LiquidityPositions.Any())
            {
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = $"Liquidity position with Id: {request.LiquidityPositionId} not found!"
                });
                return response;
            }
            if (positionResponse.LiquidityPositions.First().LiquidityPoolId != request.LiquidityPoolId)
            {
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = $"Liquidity position does not belong to the defined liquidity pool!"
                });
                return response;
            }

            var manifestBuilder = new StringBuilder();

            if (pool.LiquidityTypeId == Shared.Keys.Database.PoolLiquidityType.Private)
            {
                var liquidityPoolParticipantResponse = await liquidityPoolParticipantTask;
                if (liquidityPoolParticipantResponse == null)
                    return response;
                if (!liquidityPoolParticipantResponse.LiquidityPoolParticipants.Any())
                {
                    response.Errors.Add(new Models.BaseClasses.ErrorModel()
                    {
                        Message = $"User must have a member badge to add liquidity to this pool!"
                    });
                    return response;
                }
                var participant = liquidityPoolParticipantResponse.LiquidityPoolParticipants.First();

                var memberBadgeProof = $@"
                    CALL_METHOD Address(""{request.AccountAddress}"") ""create_proof_of_non_fungibles"" Address(""{pool.PoolMemberBadgeAddress}"") Array<NonFungibleLocalId>(NonFungibleLocalId(""{participant.BadgeId}""));
                    ";
                manifestBuilder.Append(memberBadgeProof);
            }

            
            var lpBadgeCreation = @$"
CALL_METHOD Address(""${request.AccountAddress}"") ""withdraw_non_fungibles"" Address(""${poolResponse.LiquidityPools.Single().LPBadgeAddress}"") Array<NonFungibleLocalId>(NonFungibleLocalId(""${positionResponse.LiquidityPositions.First().LPBadgeId}""));
TAKE_FROM_WORKTOP Address(""${poolResponse.LiquidityPools.Single().LPBadgeAddress}"") Decimal(""1"") Bucket(""lp_badge_bucket"");
";
            manifestBuilder.Append(lpBadgeCreation);


            string? packageMajorVersion = pool.PackageVersion.Remove(pool.PackageVersion.IndexOf("."));
            string removePercentageInput = null;
            if (packageMajorVersion == "1")
                removePercentageInput = $@"Decimal(""{request.RemovePercentage}"")";
            else
            {
                
                if (pool.LiquidityPoolTypeId == Shared.Keys.Database.LiquidityPoolType.StandardPool)
                    removePercentageInput = $@"Array<Tuple>(
                                Tuple(None, Decimal(""{request.RemovePercentage}""))
                            )";
                else if (pool.LiquidityPoolTypeId == Shared.Keys.Database.LiquidityPoolType.IndexPool)
                {
                    removePercentageInput = $@"Array<Tuple>(";
                    foreach (var part in partsResponse.LiquidityPoolParts)
                    {
                        var token = tokensResponse.Tokens.FirstOrDefault(i => i.Id == part.TokenId);
                        var tokenRemovePercentage = $@"Tuple(Some(Address(""{token.ResourceAddress}"")), Decimal(""{request.RemovePercentage}""))";
                        removePercentageInput = removePercentageInput + tokenRemovePercentage;
                    }
                    removePercentageInput = removePercentageInput + ")";
                }
            }







            var removeMethod = $@"
CALL_METHOD
    Address(""{poolResponse.LiquidityPools.Single().ComponentAddress}"")
    ""remove_liquidity""
        Tuple
        (
            Bucket(""lp_badge_bucket""),
            {removePercentageInput}
        );
";
            manifestBuilder.Append(removeMethod);

            var depositMethod = $@"
CALL_METHOD
    Address(""{request.AccountAddress}"")
    ""deposit_batch""
    Expression(""ENTIRE_WORKTOP"");
";
            manifestBuilder.Append(depositMethod);

            response.Manifest = manifestBuilder.ToString();
            response.Success = true;
            response.Timestamp = DateTime.Now;
            return response;
        }
    }
}
