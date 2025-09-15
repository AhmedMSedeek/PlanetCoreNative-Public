using PlanetCoreNative.Gateway.Models.Tokens;
using PlanetCoreNative.Shared.CodeBase.Extensions;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.API.CodeBase.Logic
{
    internal static class LiquidityPools
    {
        internal static async Task<Models.LiquidityPools.Get.GetList.Response> GetListAsync(Models.LiquidityPools.Get.GetList.Request request)
        {
            var response = new Models.LiquidityPools.Get.GetList.Response();

            List<string>? liquidityProvidersAddresses = null;
            if (request.FilterToUserLiquidity == true)
            {
                liquidityProvidersAddresses = new List<string>()
                {
                    request.AccountAddress
                };
            }
            var poolsTask = CodeBase.Domain.LiquidityPool.GetListAsync(request.Ids, request.Skip, request.Take, null, liquidityProvidersAddresses, response);
            Task<PlanetCoreNative.Domain.Models.Database.LiquidityPoolPart.Get.Response?> poolsPartsTask = null;
            Task<PlanetCoreNative.Domain.Models.Database.PoolRule.Get.Response?> poolsRulesTask = null;
            Task<PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Response?> tokensTask = null;
            Task<PlanetCoreNative.Domain.Models.Database.LiquidityPoolParticipant.Get.GetList.Response?> poolParticipantTask = null;
            var followingTask = poolsTask.ContinueWith(async previousTask =>
            {
                var previousTaskResponse = await previousTask;
                if (previousTaskResponse == null)
                    return false;
                var liquidityPoolsIds = previousTaskResponse.LiquidityPools.Select(i => i.Id).ToList();
                poolsPartsTask = CodeBase.Domain.LiquidityPoolPart.GetAsync(liquidityPoolsIds, new List<Guid> { Shared.Keys.Database.LiquidityPoolPartType.Liquidity }, 0, int.MaxValue, response);
                poolsRulesTask = CodeBase.Domain.PoolRule.GetAsync(liquidityPoolsIds, 0, int.MaxValue, response);
                tokensTask = CodeBase.Domain.Token.GetListAsync(null, liquidityPoolsIds, null, null, 0, int.MaxValue, response);
                if (request.AccountAddress != null)
                {
                    poolParticipantTask = Domain.LiquidityPoolParticipant.GetListAsync(null, liquidityPoolsIds, null, null, new List<string>() { request.AccountAddress }, 0, int.MaxValue, response);
                    await poolParticipantTask;
                }
                await Task.WhenAll(poolsPartsTask, poolsRulesTask, tokensTask);
                return true;
            });
            var followingTaskResult = await followingTask.Unwrap();
            if (!followingTaskResult)
                return response;


            var poolsResponse = await poolsTask;
            if (poolsResponse == null)
                return response;

            var poolsPartsResponse = await poolsPartsTask;
            if (poolsPartsResponse == null)
                return response;

            var poolsRulesResponse = await poolsRulesTask;
            if (poolsRulesResponse == null)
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

            var liquidityPools = new List<Models.LiquidityPools.Get.LiquidityPoolSummary>();
            foreach (var responsePool in poolsResponse.LiquidityPools)
            {
                var poolSummary = await ConstructLiquidityPoolSummaryAsync(responsePool, poolsRulesResponse.PoolRules, poolsPartsResponse.LiquidityPoolParts, tokensResponse.Tokens, participants);
                liquidityPools.Add(poolSummary);
            }

            response.LiquidityPools = liquidityPools;
            response.TotalItemsCount = poolsResponse.TotalItemsCount;
            response.Success = true;
            response.Timestamp = DateTime.Now;
            return response;
        }
        internal static async Task<Models.LiquidityPools.Get.GetDetails.Response> GetDetailsAsync(Models.LiquidityPools.Get.GetDetails.Request request)
        {
            var response = new Models.LiquidityPools.Get.GetDetails.Response();

            var poolsTask = CodeBase.Domain.LiquidityPool.GetListAsync(request.Ids, response);
            Task<PlanetCoreNative.Domain.Models.Database.LiquidityPoolPart.Get.Response?> poolsPartsTask = null;
            Task<PlanetCoreNative.Domain.Models.Database.PoolRule.Get.Response?> poolsRulesTask = null;
            Task<PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Response?> tokensTask = null;
            Task<PlanetCoreNative.Domain.Models.Database.LiquidityPoolParticipant.Get.GetList.Response?> poolParticipantTask = null;
            if (request.AccountAddress != null)
            {
                poolParticipantTask = Domain.LiquidityPoolParticipant.GetListAsync(null, request.Ids, null, null, new List<string>() { request.AccountAddress }, 0, int.MaxValue, response);
                await poolParticipantTask;
            }
            var FollowingTasksTask = poolsTask.ContinueWith(async previousTask =>
            {
                var previousTaskResponse = await previousTask;
                if (previousTaskResponse == null)
                    return false;
                var liquidityPoolsIds = previousTaskResponse.LiquidityPools.Select(i => i.Id).ToList();
                poolsPartsTask = CodeBase.Domain.LiquidityPoolPart.GetAsync(liquidityPoolsIds, new List<Guid> { Shared.Keys.Database.LiquidityPoolPartType.Liquidity }, 0, int.MaxValue, response);
                poolsRulesTask = CodeBase.Domain.PoolRule.GetAsync(liquidityPoolsIds, 0, int.MaxValue, response);
                tokensTask = CodeBase.Domain.Token.GetListAsync(null, liquidityPoolsIds, null, null, 0, int.MaxValue, response);
                return true;
            });
            await FollowingTasksTask;

            var poolsResponse = await poolsTask;
            if (poolsResponse == null)
                return response;

            var poolsPartsResponse = await poolsPartsTask;
            if (poolsPartsResponse == null)
                return response;

            var poolsRulesResponse = await poolsRulesTask;
            if (poolsRulesResponse == null)
                return response;

            var tokensResponse = await tokensTask;
            if (tokensResponse == null || !tokensResponse.Success)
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

            var liquidityPools = new List<Models.LiquidityPools.Get.GetDetails.LiquidityPoolDetails>();
            foreach (var responsePool in poolsResponse.LiquidityPools)
            {
                var poolDetails = await ConstructLiquidityPoolDetailsAsync(responsePool, poolsRulesResponse.PoolRules, poolsPartsResponse.LiquidityPoolParts, tokensResponse.Tokens, participants);
                liquidityPools.Add(poolDetails);
            }

            response.LiquidityPools = liquidityPools;
            response.Success = true;
            response.Timestamp = DateTime.Now;
            return response;
        }
        internal static async Task<Models.LiquidityPools.ConstructCreateManifest.Response> ConstructCreateManifestAsync(Models.LiquidityPools.ConstructCreateManifest.Request request)
        {
            var response = new Models.LiquidityPools.ConstructCreateManifest.Response();

            // Validations
            if (request.PoolTypeId == Shared.Keys.Database.LiquidityPoolType.StandardPool && request.IndexPoolOptions != null)
            {
                response.Errors.Add(
                    new Models.BaseClasses.ErrorModel()
                    {
                        Message = "IndexPoolOptions can not have value to for a standard pool!"
                    });
                return response;
            }
            else if (request.PoolTypeId == Shared.Keys.Database.LiquidityPoolType.IndexPool && request.IndexPoolOptions == null)
            {
                response.Errors.Add(
                    new Models.BaseClasses.ErrorModel()
                    {
                        Message = "Must have value for IndexPoolOptions for an Index pool!"
                    });
                return response;
            }
            if(request.FeeRules.Any())
            {
                foreach (var feeRule in request.FeeRules)
                {
                    if (feeRule.FeeRuleTypeId == Shared.Keys.Database.FeeRuleType.Percentage && feeRule.TokenResourceAddress != null)
                    {
                        response.Errors.Add(
                           new Models.BaseClasses.ErrorModel()
                           {
                               Message = "Token Resource Address must be null for percentage fee rules"
                           });
                        return response;
                    }
                    else if (feeRule.FeeRuleTypeId == Shared.Keys.Database.FeeRuleType.Fixed && feeRule.TokenResourceAddress == null)
                    {
                        response.Errors.Add(
                           new Models.BaseClasses.ErrorModel()
                           {
                               Message = "Token Resource Address must have value for fixed fee rules"
                           });
                        return response;
                    }
                }
            }

            var swapPackageResponse = await CodeBase.Domain.Package.GetListAsync(null, 0, 1, new List<Guid>() { Shared.Keys.Database.PackageType.PlanetSwap }, new List<PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField>() { new PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField() { FieldName = "Order", OrderType = "Desc" } }, response);
            if (swapPackageResponse == null || swapPackageResponse.Packages == null || !swapPackageResponse.Packages.Any())
                return response;

            var manifestBuilder = new StringBuilder();

            var bucketNumber = 0;
            var liquidityBuckets = "";
            foreach (var item in request.InitialLiquidity)
            {
                bucketNumber += 1;

                var itemWithdrawal = $@"
CALL_METHOD Address(""{request.AccountAddress}"") ""withdraw"" Address(""{item.TokenResourceAddress}"") Decimal(""{item.Amount}"");
TAKE_FROM_WORKTOP Address(""{item.TokenResourceAddress}"") Decimal(""{item.Amount}"") Bucket(""bucket{bucketNumber}"");
";
                manifestBuilder.Append(itemWithdrawal);

                var tokenWeight = item.Weight == null ? "None" : $"Some(Decimal(\"{item.Weight.Value / 100}\"))";

                liquidityBuckets = liquidityBuckets + $@",
Tuple(
    Bucket(""bucket{bucketNumber}""),
    {tokenWeight}
)
";
            }
            liquidityBuckets = liquidityBuckets.Remove(0, 2);

            var feeRules = "";
            foreach (var item in request.FeeRules)
            {
                var rokenResourceAddress = item.TokenResourceAddress == null ? "None" : $"Some(Address(\"{item.TokenResourceAddress}\"))";
                feeRules = feeRules + $@", 
Enum<{Shared.Keys.Database.PoolRuleType.InvertedScryptoMapping[Shared.Keys.Database.PoolRuleType.FeeRule]}u8>
(
    Tuple
    (
        Enum<{Shared.Keys.Database.FeeRuleType.InvertedScryptoMapping[item.FeeRuleTypeId]}u8>(),
        Decimal(""{item.Value / 100}""),
        {rokenResourceAddress},
        Enum<{Shared.Keys.Database.FeeRuleCollectionStrategy.InvertedScryptoMapping[item.CollectionStrategyId]}u8>()
    )
)
";
            }
            if (request.FeeRules.Any())
                feeRules = feeRules.Remove(0, 2);

            string indexPoolOptions;
            if (request.PoolTypeId == Shared.Keys.Database.LiquidityPoolType.StandardPool)
            {
                indexPoolOptions = "None";
            }
            else    // Index pool
            {

                indexPoolOptions = $@"
Some
(
    Tuple
    (
        {request.IndexPoolOptions.EnableWeightsChanging}
    )
)
";
            }

            var CreateMethod = $@"
CALL_FUNCTION
    Address(""{swapPackageResponse.Packages.Single().Address}"")
    ""FullRangePool""
    ""new""
        Tuple
        (
            ""{request.PoolName}"",
            Array<Tuple>({liquidityBuckets}),
            Enum<{Shared.Keys.Database.LiquidityPoolType.InvertedScryptoMapping[request.PoolTypeId]}u8>(),
            Enum<{Shared.Keys.Database.PoolLiquidityType.InvertedScryptoMapping[request.LiquidityTypeId]}u8>(),
            Array<Enum>
            (
                {feeRules}
            ),
            {indexPoolOptions}
        );
";
            manifestBuilder.Append(CreateMethod);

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
        internal static async Task<Models.LiquidityPools.ConstructWithdrawManagerCollectedFeesManifest.Response> ConstructWithdrawManagerCollectedFeesManifestAsync(Models.LiquidityPools.ConstructWithdrawManagerCollectedFeesManifest.Request request)
        {
            var response = new Models.LiquidityPools.ConstructWithdrawManagerCollectedFeesManifest.Response();
            var poolTask = CodeBase.Domain.LiquidityPool.GetListAsync(new List<Guid>() { request.LiquidityPoolId }, 0, 1, response); ;
            var poolParticipantTask = Domain.LiquidityPoolParticipant.GetListAsync(null, new List<Guid>() { request.LiquidityPoolId }, new List<Guid>() { Shared.Keys.Database.LiquidityPoolParticipantRole.PoolManager }, null, new List<string>() { request.AccountAddress }, 0, 1, response); ;

            var poolResponse = await poolTask;
            if (poolResponse == null)
                return response;

            var poolparticipantResponse = await poolParticipantTask;
            if (poolparticipantResponse == null)
                return response;

            var liquidityPool = poolResponse.LiquidityPools.First();
            var poolParticipant = poolparticipantResponse.LiquidityPoolParticipants.First();

            var manifestString = $@"
CALL_METHOD Address(""{request.AccountAddress}"") ""create_proof_of_non_fungibles"" Address(""{liquidityPool.PoolManagerBadgeAddress}"") Array<NonFungibleLocalId>(NonFungibleLocalId(""{poolParticipant.BadgeId}""));

CALL_METHOD
    Address(""{liquidityPool.ComponentAddress}"")
    ""withdraw_manager_collected_fees""
        Tuple
        (
            
        );

CALL_METHOD Address(""{request.AccountAddress}"") ""deposit_batch"" Expression(""ENTIRE_WORKTOP"");
";

            response.Manifest = manifestString;
            response.Success = true;
            response.Timestamp = DateTime.Now;
            return response;
        }
        internal static async Task<Models.LiquidityPools.ConstructCreateMemberBadgeManifest.Response> ConstructCreateMemberBadgeManifestAsync(Models.LiquidityPools.ConstructCreateMemberBadgeManifest.Request request)
        {
            var response = new Models.LiquidityPools.ConstructCreateMemberBadgeManifest.Response();
            var poolTask = CodeBase.Domain.LiquidityPool.GetListAsync(new List<Guid>() { request.LiquidityPoolId }, 0, 1, response); ;
            var poolParticipantTask = Domain.LiquidityPoolParticipant.GetListAsync(null, new List<Guid>() { request.LiquidityPoolId }, new List<Guid>() { Shared.Keys.Database.LiquidityPoolParticipantRole.PoolManager }, null, new List<string>() { request.AccountAddress }, 0, 1, response); ;

            var poolResponse = await poolTask;
            if (poolResponse == null)
                return response;

            var poolparticipantResponse = await poolParticipantTask;
            if (poolparticipantResponse == null)
                return response;

            var liquidityPool = poolResponse.LiquidityPools.First();
            var poolParticipant = poolparticipantResponse.LiquidityPoolParticipants.First();

            var manifestString = $@"
CALL_METHOD Address(""{request.AccountAddress}"") ""create_proof_of_non_fungibles"" Address(""{liquidityPool.PoolManagerBadgeAddress}"") Array<NonFungibleLocalId>(NonFungibleLocalId(""{poolParticipant.BadgeId}""));

CALL_METHOD
    Address(""{liquidityPool.ComponentAddress}"")
    ""create_member_badge""
        Tuple
        (
            
        );

CALL_METHOD Address(""{request.AccountAddress}"") ""deposit_batch"" Expression(""ENTIRE_WORKTOP"");
";

            response.Manifest = manifestString;
            response.Success = true;
            response.Timestamp = DateTime.Now;
            return response;
        }
















        internal static async Task<Models.LiquidityPools.Get.LiquidityPoolSummary> ConstructLiquidityPoolSummaryAsync(PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetList.LiquidityPool liquidityPool, List<PlanetCoreNative.Domain.Models.Database.PoolRule.Get.PoolRule> poolsRules, List<PlanetCoreNative.Domain.Models.Database.LiquidityPoolPart.Get.LiquidityPoolPart> poolsParts, List<PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Token> tokens, List<PlanetCoreNative.Domain.Models.Database.LiquidityPoolParticipant.Get.GetList.LiquidityPoolParticipant>? poolsParticipants)
        {
            var poolSummary = new Models.LiquidityPools.Get.LiquidityPoolSummary()
            {
                Id = liquidityPool.Id,
                Name = liquidityPool.Name,
                ComponentAddress = liquidityPool.ComponentAddress,
                Order = liquidityPool.Order
            };
            poolSummary.Tags = await ConstructLiquidityPoolTagsAsync(liquidityPool, poolsRules);
            poolSummary.LiquidityTokens = await ConstructLiquidityPoolLiquidityTokensAsync(liquidityPool, poolsParts, tokens);

            if (liquidityPool.LiquidityTypeId == Shared.Keys.Database.PoolLiquidityType.Public)
            {
                poolSummary.UserCanAddLiquidity = true;
                poolSummary.UserCanCreateMemberBadge = false;
                poolSummary.UserCanWithdrawManagerCollectedFees = false;
            }
            else if (liquidityPool.LiquidityTypeId == Shared.Keys.Database.PoolLiquidityType.Private && poolsParticipants != null)
            {
                var poolParticipants = poolsParticipants.Where(i => i.LiquidityPoolId == liquidityPool.Id).ToList();
                if (poolParticipants.Any(i => i.LiquidityPoolParticipantRoleId == Shared.Keys.Database.LiquidityPoolParticipantRole.PoolMember))
                {
                    poolSummary.UserCanAddLiquidity = true;
                }
                if (poolParticipants.Any(i => i.LiquidityPoolParticipantRoleId == Shared.Keys.Database.LiquidityPoolParticipantRole.PoolManager))
                {
                    poolSummary.UserCanCreateMemberBadge = true;
                    poolSummary.UserCanWithdrawManagerCollectedFees = true;
                }
            }

            return poolSummary;
        }
        private static async Task<List<Models.LiquidityPools.Get.GetList.LiquidityPoolTag>> ConstructLiquidityPoolTagsAsync(PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetList.LiquidityPool liquidityPool, List<PlanetCoreNative.Domain.Models.Database.PoolRule.Get.PoolRule> poolsRules)
        {
            var tags = new List<Models.LiquidityPools.Get.GetList.LiquidityPoolTag>();
            if (liquidityPool.LiquidityTypeId == Shared.Keys.Database.PoolLiquidityType.Private)
                tags.Add(new Models.LiquidityPools.Get.GetList.LiquidityPoolTag() { Name = "Private"/*, Color = "#4E73DF"*/ });

            if (poolsRules.Any(i => i.LiquidityPoolId == liquidityPool.Id && i.FeeRule != null && i.FeeRule.FeeRuleCollectionStrategyId == Shared.Keys.Database.FeeRuleCollectionStrategy.AddToWithdrawableProfits))
                tags.Add(new Models.LiquidityPools.Get.GetList.LiquidityPoolTag() { Name = "Withdrawable Fees"/*, Color = "#1CC889"*/ });

            return tags;
        }
        private static async Task<List<TokenLiquidity>> ConstructLiquidityPoolLiquidityTokensAsync(PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetList.LiquidityPool liquidityPool, List<PlanetCoreNative.Domain.Models.Database.LiquidityPoolPart.Get.LiquidityPoolPart> poolsParts, List<PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Token> tokens)
        {
            var liquidityTokens = new List<TokenLiquidity>();

            var parts = poolsParts.Where(i => i.LiquidityPoolId == liquidityPool.Id && i.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity).ToList();
            liquidityTokens = new List<TokenLiquidity>();
            foreach (var part in parts)
            {
                var token = tokens
                                .Single(i => i.Id == part.TokenId);
                var poolToken = new Models.Tokens.TokenLiquidity()
                {
                    Token = await Tokens.ConstructTokenSummaryAsync(token),
                    LiquidityAmount = part.Amount
                };
                liquidityTokens.Add(poolToken);
            }

            return liquidityTokens;
        }
        private static async Task<Models.LiquidityPools.Get.GetDetails.LiquidityPoolDetails> ConstructLiquidityPoolDetailsAsync(PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetList.LiquidityPool liquidityPool, List<PlanetCoreNative.Domain.Models.Database.PoolRule.Get.PoolRule> poolsRules, List<PlanetCoreNative.Domain.Models.Database.LiquidityPoolPart.Get.LiquidityPoolPart> poolsParts, List<PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Token> tokens, List<PlanetCoreNative.Domain.Models.Database.LiquidityPoolParticipant.Get.GetList.LiquidityPoolParticipant>? poolsParticipants)
        {
            var poolDetails = new Models.LiquidityPools.Get.GetDetails.LiquidityPoolDetails()
            {
                Id = liquidityPool.Id,
                Name = liquidityPool.Name,
                ComponentAddress = liquidityPool.ComponentAddress,
                LiquidityTypeId = liquidityPool.LiquidityTypeId,
                LiquidityTypeName = liquidityPool.LiquidityTypeName,
                LPBadgeAddress = liquidityPool.LPBadgeAddress,
                LiquidityMiningTokenAddress = liquidityPool.LiquidityMiningTokenAddress,
                PackageId = liquidityPool.PackageId,
                PackageName = liquidityPool.PackageName,
                PackageAddress = liquidityPool.PackageAddress,
                ManagerBadgeAddress = liquidityPool.PoolManagerBadgeAddress,
                MemberBadgeAddress = liquidityPool.PoolMemberBadgeAddress,
                //TotalLPAmount = liquidityPool.TotalLPAmount,
                Order = liquidityPool.Order
            };
            poolDetails.Tags = await ConstructLiquidityPoolTagsAsync(liquidityPool, poolsRules);
            poolDetails.LiquidityTokens = await ConstructLiquidityPoolLiquidityTokensAsync(liquidityPool, poolsParts, tokens);
            poolDetails.PoolRules = await ConstructLiquidityPoolPoolRuleSummariesAsync(liquidityPool, poolsRules, tokens);
            if (liquidityPool.LiquidityTypeId == Shared.Keys.Database.PoolLiquidityType.Public)
            {
                poolDetails.UserCanAddLiquidity = true;
                poolDetails.UserCanCreateMemberBadge = false;
                poolDetails.UserCanWithdrawManagerCollectedFees = false;
            }
            else if (liquidityPool.LiquidityTypeId == Shared.Keys.Database.PoolLiquidityType.Private && poolsParticipants != null)
            {
                var poolParticipants = poolsParticipants.Where(i => i.LiquidityPoolId == liquidityPool.Id).ToList();
                if (poolParticipants.Any(i => i.LiquidityPoolParticipantRoleId == Shared.Keys.Database.LiquidityPoolParticipantRole.PoolMember))
                {
                    poolDetails.UserCanAddLiquidity = true;
                }
                if (poolParticipants.Any(i => i.LiquidityPoolParticipantRoleId == Shared.Keys.Database.LiquidityPoolParticipantRole.PoolManager))
                {
                    poolDetails.UserCanCreateMemberBadge = true;
                    poolDetails.UserCanWithdrawManagerCollectedFees = true;
                }
            }
            return poolDetails;
        }
        private static async Task<List<Models.PoolRules.PoolRuleSummary>> ConstructLiquidityPoolPoolRuleSummariesAsync(PlanetCoreNative.Domain.Models.Database.LiquidityPool.Get.GetList.LiquidityPool liquidityPool, List<PlanetCoreNative.Domain.Models.Database.PoolRule.Get.PoolRule> poolsRules, List<PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Token> tokens)
        {
            var poolRuleSummaries = new List<Models.PoolRules.PoolRuleSummary>();
            var poolRules = poolsRules
                                .Where(i => i.LiquidityPoolId == liquidityPool.Id)
                                .OrderBy(i => i.Order)
                                .ToList();
            foreach (var poolRule in poolRules)
            {
                var ruleSummary = new Models.PoolRules.PoolRuleSummary()
                {
                    Id = poolRule.Id,
                    PoolRuleTypeId = poolRule.PoolRuleTypeId,
                    PoolRuleTypeName= poolRule.PoolRuleTypeName,
                    Order = poolRule.Order
                };
                if (poolRule.FeeRule != null)
                {
                    ruleSummary.FeeRule = new Models.FeeRules.FeeRuleSummary()
                    {
                        Id = poolRule.FeeRule.Id,
                        FeeRuleTypeId = poolRule.FeeRule.FeeRuleTypeId,
                        FeeRuleTypeName = poolRule.FeeRule.FeeRuleTypeName,
                        Value = poolRule.FeeRule.Value,
                        FeeRuleCollectionStrategyId = poolRule.FeeRule.FeeRuleCollectionStrategyId,
                        FeeRuleCollectionStrategyName = poolRule.FeeRule.FeeRuleCollectionStrategyName
                    };
                    if (poolRule.FeeRule.TokenId.HasValue)
                    {
                        var token = tokens.Single(i => i.Id == poolRule.FeeRule.TokenId);
                        ruleSummary.FeeRule.Token = await Tokens.ConstructTokenSummaryAsync(token);
                    }
                }
                poolRuleSummaries.Add(ruleSummary);
            }
            return poolRuleSummaries;
        }
    }
}
