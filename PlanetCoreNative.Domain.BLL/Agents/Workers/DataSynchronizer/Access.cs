using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PlanetCoreNative.DAL.ORM;
using PlanetCoreNative.Domain.BLL.RadixGateway;
using PlanetCoreNative.Domain.Models.RadixGateway.Common.StreamTransactions;
using Singulink.Numerics;
using System.Threading;

namespace PlanetCoreNative.Domain.BLL.Agents.Workers.DataSynchronizer
{
    internal class Access
    {
        private DAL.ORM.PlanetCoreNativeDbContext PlanetCoreNativeDbContext { get; set; }
        internal Access(DAL.ORM.PlanetCoreNativeDbContext planetCoreNativeDbContext)
        {
            PlanetCoreNativeDbContext = planetCoreNativeDbContext;
        }
        #region Packages
        internal async Task<DAL.ORM.Package?> GetNextPlanetSwapPackageToSyncAsync(List<Guid> processedIds, DateTime? creationDate, CancellationToken cancellationToken)
        {
            var packagesQueryable = PlanetCoreNativeDbContext.Packages
                                                                .Where(i => i.PackageTypeId == Shared.Keys.Database.PackageType.PlanetSwap)
                                                                .AsQueryable();
            packagesQueryable = packagesQueryable.Where(i => !processedIds.Contains(i.Id));
            if (creationDate.HasValue)
                packagesQueryable = packagesQueryable.Where(i => i.CreationDate >= creationDate.Value);
            packagesQueryable = packagesQueryable.OrderBy(i => i.CreationDate).ThenBy(i => i.Id);
            var packageToSync = await packagesQueryable
                                        .FirstOrDefaultAsync(cancellationToken);
            return packageToSync;
        }
        internal async Task<bool> SyncPlanetSwapPackageDataAsync(DAL.ORM.Package package, RadixGateway.RadixGatewayClient gatewayClient, bool trades, CancellationToken cancellationToken)
        {
            var lastPoolOrder = await PlanetCoreNativeDbContext.LiquidityPools.MaxAsync(i => (int?)i.Order);
            var request = new RadixGateway.StreamTransactionsRequest()
            {
                Order = RadixGateway.StreamTransactionsRequestOrder.Asc,
                Limit_per_page = 30,
                Affected_global_entities_filter = new List<string>()
                {
                    package.Address
                },
                Opt_ins = new RadixGateway.TransactionDetailsOptIns()
                {
                    Receipt_state_changes = true,
                    Receipt_events = true
                }
            };
            if (trades ? package.TradeLastSyncTimestamp != null : package.LastSyncTimestamp != null)
                request.From_ledger_state = new RadixGateway.LedgerStateSelector()
                {
                    Timestamp = trades ? DateTime.SpecifyKind(package.TradeLastSyncTimestamp.Value, DateTimeKind.Utc) : DateTime.SpecifyKind(package.LastSyncTimestamp.Value, DateTimeKind.Utc)
                };
            var lastSyncTimestamp = trades ? package.TradeLastSyncTimestamp : package.LastSyncTimestamp;
            var lastSyncTxId = trades ? package.TradeLastSyncTxId : package.LastSyncTxId;
            bool reachedLastSyncTxId = false;
            string? cursor = null;
            do
            {
                request.Cursor = cursor;
                var response = await gatewayClient.StreamTransactionsAsync(request, cancellationToken);
                if (response == null)
                    return false;
                cursor = response.Next_cursor;
                if (!response.Items.Any())
                    break;
                //var currentTransaction = response.Items.Single();
                var itemsList = response.Items.ToList();
                for (int i = 0; i < itemsList.Count; i++)
                {
                    var currentTransaction = itemsList[i];
                    if ((trades ? package.TradeLastSyncTxId != null : package.LastSyncTxId != null) && !reachedLastSyncTxId)
                    {
                        if (currentTransaction.Intent_hash == (trades ? package.TradeLastSyncTxId : package.LastSyncTxId))
                            reachedLastSyncTxId = true;
                        //if (cursor == null)
                        //    break;
                        continue;
                    }
                    // now we have a transaction to process
                    if (currentTransaction.Transaction_status == RadixGateway.TransactionStatus.Pending || currentTransaction.Transaction_status == RadixGateway.TransactionStatus.Unknown)
                        // Not confirmed yet, will stop now and try later to process when/if confirmed
                        break;
                    if (currentTransaction.Transaction_status == RadixGateway.TransactionStatus.CommittedFailure || currentTransaction.Transaction_status == RadixGateway.TransactionStatus.Rejected)
                        // ignore this tx
                        continue;
                    if (currentTransaction.Transaction_status != RadixGateway.TransactionStatus.CommittedSuccess)
                        // Something is wrong, all cases should be covered so if this condition is met it means there's a new status not defined, stop execution until the code is migrated
                        break;
                    // Now we have a CommittedSuccess transaction to process
                    var processResult = await ProcessPlanetSwapPackageCommettedSuccessTransactionAsync(package, currentTransaction, lastPoolOrder, gatewayClient, cancellationToken, trades);
                    if (!processResult.Result)
                        return false;
                    lastPoolOrder = processResult.LastPoolOrder;

                    lastSyncTimestamp = currentTransaction.Confirmed_at.Value.UtcDateTime;
                    lastSyncTxId = currentTransaction.Intent_hash;

                }
                if (cursor == null)
                    break;
                await Task.Delay(Shared.Settings.Agents.DataSynchronizer.SingleOperationInterval);
            } while (true);
            if (trades ? lastSyncTimestamp != package.TradeLastSyncTimestamp : lastSyncTimestamp != package.LastSyncTimestamp)
            {
                if (trades)
                {
                    package.TradeLastSyncTimestamp = lastSyncTimestamp;
                    package.TradeLastSyncTxId = lastSyncTxId;
                }
                else
                {
                    package.LastSyncTimestamp = lastSyncTimestamp;
                    package.LastSyncTxId = lastSyncTxId;
                }
                //changesMade = true;
            }
            if (PlanetCoreNativeDbContext.HasUnsavedChanges)
            {
                try
                {
                    var rowsAffected = await PlanetCoreNativeDbContext.SaveChangesAsync(cancellationToken);
                }
                catch (Exception ex)
                {
                    await Shared.CodeBase.Logger.LogErrorAsync($"Failed sync package data, failed to save changes to the database, PackageId: {package.Id}");
                    await Shared.CodeBase.Logger.LogErrorAsync(ex);
                }
            }
            return true;
        }
        /// <summary>
        /// Check if there is a new pool for adding
        /// and check for trades
        /// </summary>
        /// <param name="package"></param>
        /// <param name="transactionInfo"></param>
        /// <param name="lastPoolOrder"></param>
        /// <param name="gatewayClient"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        private async Task<(bool Result, int? LastPoolOrder)> ProcessPlanetSwapPackageCommettedSuccessTransactionAsync(DAL.ORM.Package package, RadixGateway.CommittedTransactionInfo transactionInfo, int? lastPoolOrder, RadixGateway.RadixGatewayClient gatewayClient, CancellationToken cancellationToken, bool trades = false)
        {
            if (trades)
            {
                string? packageMajorVersion = package.Version.Remove(package.Version.IndexOf("."));
                if (packageMajorVersion == "1")
                    await AddTradesV1(transactionInfo, cancellationToken);
                else
                {
                    // there's another conditions to add trades with versions 2+
                    await AddTradesV2(transactionInfo, cancellationToken);
                }
            }
            else
            {
                var result = await AddLiquidityPools(gatewayClient, package, transactionInfo, lastPoolOrder, cancellationToken);
                lastPoolOrder = result.LastPoolOrder;
            }
            return (true, lastPoolOrder);
        }
        private async Task<(bool Result, int? LastPoolOrder)> AddLiquidityPools(RadixGateway.RadixGatewayClient gatewayClient, DAL.ORM.Package package, RadixGateway.CommittedTransactionInfo transactionInfo, int? lastPoolOrder, CancellationToken cancellationToken)
        {
            var stateUpdates = transactionInfo.Receipt.State_updates as JObject;
            var createdEntities = stateUpdates["new_global_entities"] as JArray;
            var createdComponentsAddresses = createdEntities
                                        .Where(i => i["entity_type"].ToString() == "GlobalGenericComponent")
                                        .Select(i => i["entity_address"].ToString())
                                        .ToList();

            foreach (var componentAddress in createdComponentsAddresses)
            {
                var request = new RadixGateway.StateEntityDetailsRequest()
                {
                    Addresses = new List<string>()
                    {
                        componentAddress
                    }
                };
                var response = await gatewayClient.StateEntityDetailsAsync(request, cancellationToken);
                if (response == null)
                    return (false, null);

                if (!response.Items.Any())
                    return (false, null);

                var itemDetails = response.Items.Single().Details as RadixGateway.StateEntityDetailsResponseComponentDetails;
                if (itemDetails == null)
                    return (false, null);
                if (itemDetails.Package_address != package.Address)
                    continue;

                if (itemDetails.Blueprint_name != "FullRangePool")
                    continue;

                //TODO: Add Check Here for the entity exitance in db
                if (PlanetCoreNativeDbContext.LiquidityPools.Any(x =>
                    x.ComponentAddress == response.Items.SingleOrDefault()!.Address
                 && x.PackageId == package.Id
                 && x.CreationDate == transactionInfo.Confirmed_at.Value.UtcDateTime))
                    continue;

                var liquidityPool = new DAL.ORM.LiquidityPool()
                {
                    ComponentAddress = response.Items.Single().Address,
                    PackageId = package.Id,
                    CreationDate = transactionInfo.Confirmed_at.Value.UtcDateTime,
                    LiquidityPoolStatusId = Shared.Keys.Database.LiquidityPoolStatus.Active
                };
                lastPoolOrder = (lastPoolOrder ?? 0) + 1;
                liquidityPool.Order = lastPoolOrder.Value;
                await PlanetCoreNativeDbContext.LiquidityPools.AddAsync(liquidityPool, cancellationToken);
            }
            return (true, lastPoolOrder);
        }
        private async Task<bool> AddTradesV1(RadixGateway.CommittedTransactionInfo transactionInfo, CancellationToken cancellationToken)
        {
            var events = transactionInfo.Receipt.Events;

            int index = 0;
            int tradeNumber = 1;
            foreach (var _event in events)
            {
                index++;

                var emitter = JsonConvert.DeserializeObject<EventEmitterIdentifier>(_event.Emitter.ToString()!);

                if (!PlanetCoreNativeDbContext.LiquidityPoolParts.Any(x => x.Vault == emitter!.Entity.Entity_address))
                    continue;

                var nextEvent = events.Skip(index).Take(1).FirstOrDefault();

                if (nextEvent == null)
                    continue;

                var next_emitter = JsonConvert.DeserializeObject<EventEmitterIdentifier>(nextEvent.Emitter.ToString()!);

                if (_event.Name != "DepositEvent" && nextEvent!.Name != "WithdrawEvent")
                    continue;

                if (!PlanetCoreNativeDbContext.LiquidityPoolParts.Any(x => x.Vault == next_emitter!.Entity.Entity_address))
                    continue;


                var poolPart = PlanetCoreNativeDbContext.LiquidityPoolParts.Include(i => i.LiquidityPoolPartType).FirstOrDefault(x => x.Vault == emitter!.Entity.Entity_address)!;
                var next_poolPart = PlanetCoreNativeDbContext.LiquidityPoolParts.Include(i => i.LiquidityPoolPartType).FirstOrDefault(x => x.Vault == next_emitter!.Entity.Entity_address)!;

                if (poolPart.LiquidityPoolId != next_poolPart.LiquidityPoolId)
                    continue;

                if (poolPart.LiquidityPoolPartType!.Name != "Liquidity"
                    || next_poolPart.LiquidityPoolPartType!.Name != "Liquidity")
                    continue;

                var fromEventValue = JsonConvert.DeserializeObject<ProgrammaticScryptoSborValueDecimal>(JObject.FromObject(_event.Data)!["fields"]!.FirstOrDefault()!.ToString());
                var toEventValue = JsonConvert.DeserializeObject<ProgrammaticScryptoSborValueDecimal>(JObject.FromObject(nextEvent.Data)!["fields"]!.FirstOrDefault()!.ToString());

                var transactionHash = transactionInfo.Intent_hash;

                var existsTrade = PlanetCoreNativeDbContext.Trades.FirstOrDefault(x => x.TransactionHash == transactionHash && x.TransactionTradeNumber == tradeNumber);
                var fromAmount = await GetTradeV1ResolvedFromAmountasync(fromEventValue!.Value, poolPart.LiquidityPoolId);
                if (existsTrade == null)
                {
                    var trade = new Trade
                    {
                        FromAmount = fromAmount,
                        FromTokenId = poolPart.TokenId,
                        LiquidityPoolId = poolPart.LiquidityPoolId,
                        TimeStamp = transactionInfo.Confirmed_at.Value.UtcDateTime,
                        TransactionHash = transactionHash!,
                        ToAmount = toEventValue!.Value,
                        ToTokenId = next_poolPart.TokenId,
                        TransactionTradeNumber = tradeNumber
                    };
                    await PlanetCoreNativeDbContext.Trades.AddAsync(trade, cancellationToken);
                    tradeNumber++;
                }
                // no need to update as values are immutable
                //else
                //{
                //    existsTrade.FromAmount = fromEventValue!.Value;
                //    existsTrade.ToAmount = toEventValue!.Value;

                //    PlanetCoreNativeDbContext.Trades.Update(existsTrade);
                //}

            }
            return true;
        }
        private async Task<bool> AddTradesV2(RadixGateway.CommittedTransactionInfo transactionInfo, CancellationToken cancellationToken)
        {
            var events = transactionInfo.Receipt.Events;

            int index = 0;
            int tradeNumber = 1;
            foreach (var _event in events)
            {
                index++;

                var emitter = JsonConvert.DeserializeObject<EventEmitterIdentifier>(_event.Emitter.ToString()!);

                if (_event?.Name != "PlanetSwapEvent")
                    continue;

                var jsonData = JObject.FromObject(_event.Data)!["fields"];

                var fromEventValue = jsonData!.EventGetFromAmount();
                var fromEventToken = jsonData!.EventGetFromToken();
                var toEventValue = jsonData!.EventGetToAmount();
                var toEventToken = jsonData!.EventGetToToken();

                var transactionHash = transactionInfo.Intent_hash;

                var fromToken = await PlanetCoreNativeDbContext.Tokens.FirstOrDefaultAsync(x => x.ResourceAddress == fromEventToken)!;
                var toToken = await PlanetCoreNativeDbContext.Tokens.FirstOrDefaultAsync(x => x.ResourceAddress == toEventToken)!;

                if (fromToken == null || toToken == null)
                    continue;

                var pool = PlanetCoreNativeDbContext.LiquidityPools.FirstOrDefault(x => x.ComponentAddress == emitter!.Entity.Entity_address)!;

                var existsTrade = PlanetCoreNativeDbContext.Trades.FirstOrDefault(x => x.TransactionHash == transactionHash && x.TransactionTradeNumber == tradeNumber);
                if (existsTrade == null)
                {
                    var trade = new Trade
                    {
                        FromAmount = fromEventValue,
                        FromTokenId = fromToken.Id,
                        LiquidityPoolId = pool.Id,
                        TimeStamp = transactionInfo.Confirmed_at!.Value.UtcDateTime,
                        TransactionHash = transactionHash!,
                        ToAmount = toEventValue,
                        ToTokenId = toToken.Id,
                        TransactionTradeNumber = tradeNumber
                    };
                    await PlanetCoreNativeDbContext.Trades.AddAsync(trade, cancellationToken);
                    tradeNumber++;
                }
                //else
                //{
                //    //existsTrade.FromAmount = fromEventValue;
                //    //existsTrade.ToAmount = toEventValue;

                //    //PlanetCoreNativeDbContext.Trades.Update(existsTrade);
                //}

            }
            return true;
        }
        private async Task<string> GetTradeV1ResolvedFromAmountasync(string originalFromAmount, Guid liquidityPoolId)
        {
            var percentageFeeRules = await PlanetCoreNativeDbContext.FeeRules
                                                                        .Where(i =>
                                                                                    i.IdNavigation.LiquidityPoolId == liquidityPoolId
                                                                                    && i.FeeRuleTypeId == Shared.Keys.Database.FeeRuleType.Percentage
                                                                                )
                                                                        .ToListAsync();
            BigDecimal totalFeeRulesPercentages = 0;
            foreach (var percentageFeeRule in percentageFeeRules)
            {
                totalFeeRulesPercentages += percentageFeeRule.Value == null ? 0 : BigDecimal.Parse(percentageFeeRule.Value);
            }

            var fromAmountDecimal = BigDecimal.Parse(originalFromAmount);
            var resolvedFromAmount = fromAmountDecimal / (1 - totalFeeRulesPercentages);
            resolvedFromAmount = BigDecimal.Truncate(resolvedFromAmount * (decimal)Math.Pow(10, 18)) / (decimal)Math.Pow(10, 18);
            return resolvedFromAmount.ToString();
        }
        #endregion
        #region Pools
        internal async Task<List<DAL.ORM.LiquidityPool>?> GetNextPoolsToSyncAsync(List<Guid> processedIds, DateTime? CreationDate, CancellationToken cancellationToken)
        {
            var poolsQueryable = PlanetCoreNativeDbContext.LiquidityPools.AsQueryable();
            poolsQueryable = poolsQueryable.Where(i => !processedIds.Contains(i.Id));
            if (CreationDate.HasValue)
                poolsQueryable = poolsQueryable.Where(i => i.CreationDate >= CreationDate.Value);
            poolsQueryable = poolsQueryable.OrderBy(i => i.CreationDate).ThenBy(i => i.Id);
            var poolsToSync = await poolsQueryable
                                        .Include(i => i.Package)
                                        .Include(i => i.LiquidityPoolParts)
                                        .Include(i => i.PoolRules)
                                            .ThenInclude(i => i.FeeRule)
                                        .Include(i => i.LiquidityPositions)
                                        .Take(Shared.Settings.Agents.DataSynchronizer.PoolsSyncPatchSize)
                                        .ToListAsync(cancellationToken);
            return poolsToSync;
        }
        internal async Task<bool> SyncPoolsDataAsync(List<DAL.ORM.LiquidityPool> liquidityPools, RadixGateway.RadixGatewayClient gatewayClient, CancellationToken cancellationToken)
        {
            var request = new RadixGateway.StateEntityDetailsRequest()
            {
                Addresses = liquidityPools.Select(i => i.ComponentAddress).ToList(),
                Aggregation_level = RadixGateway.ResourceAggregationLevel.Vault
            };
            var response = await gatewayClient.StateEntityDetailsAsync(request, cancellationToken);

            if (response == null)
                return false;

            if (!response.Items.Any())
                return false;

            foreach (var item in response.Items)
            {
                var liquidityPool = liquidityPools.SingleOrDefault(i => i.ComponentAddress == item.Address);
                if (liquidityPool != null)
                {
                    var itemDetails = item.Details as PlanetCoreNative.Domain.BLL.RadixGateway.StateEntityDetailsResponseComponentDetails;
                    if (itemDetails == null)
                        return false;

                    var poolFields = (itemDetails.State as JObject)["fields"] as JArray;

                    var mainDataChanges = await UpdatePoolMainDataAsync(liquidityPool, poolFields);

                    var lastTokenOrder = await PlanetCoreNativeDbContext.Tokens.MaxAsync(i => (int?)i.Order, cancellationToken);
                    var addedTokens = new List<DAL.ORM.Token>();

                    var partsFields = poolFields.FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "parts")["elements"] as JArray;
                    var partsDataResult = await UpdatePoolPartsDataAsync(liquidityPool, lastTokenOrder, addedTokens, partsFields, item.Fungible_resources, cancellationToken);

                    lastTokenOrder = partsDataResult.LastTokenOrder;
                    addedTokens = partsDataResult.AddedTokens;

                    var rulesFields = poolFields.FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "rules")["elements"] as JArray;
                    var rulesDataResult = await UpdatePoolRulesDataAsync(liquidityPool, lastTokenOrder, addedTokens, rulesFields, cancellationToken);

                    lastTokenOrder = rulesDataResult.LastTokenOrder;
                    addedTokens = rulesDataResult.AddedTokens;

                    var lpsDataFields = poolFields.FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "lp_data")["fields"].FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "liquidity_providers")["elements"] as JArray;
                    var lpsDataChanges = await UpdatePoolLiquidityPositionsAsync(liquidityPool, lpsDataFields, gatewayClient, cancellationToken);

                    if (PlanetCoreNativeDbContext.HasUnsavedChanges)
                    {
                        try
                        {
                            var rowsAffected = await PlanetCoreNativeDbContext.SaveChangesAsync(cancellationToken);
                        }
                        catch (Exception ex)
                        {
                            await Shared.CodeBase.Logger.LogErrorAsync($"Failed sync liquidity pool data, failed to save changes to the database, LiquidityPoolId: {liquidityPool.Id}");
                            await Shared.CodeBase.Logger.LogErrorAsync(ex);
                        }
                    }
                }
            }
            return true;
        }
        private async Task<bool> UpdatePoolMainDataAsync(DAL.ORM.LiquidityPool liquidityPool, JArray poolFields)
        {
            if (liquidityPool.Name == null)
            {
                var poolName = poolFields.FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "name")["value"].ToString();
                if (poolName != null)
                {
                    liquidityPool.Name = poolName;
                }
            }
            if (liquidityPool.LiquidityPoolTypeId == null)
            {
                var liquidityPoolType = int.Parse(poolFields.FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "pool_type")["variant_id"].ToString());
                liquidityPool.LiquidityPoolTypeId = Shared.Keys.Database.LiquidityPoolType.ScryptoMapping[liquidityPoolType];
            }
            if (liquidityPool.PoolLiquidityTypeId == null)
            {
                var liquidityType = int.Parse(poolFields.FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "liquidity_type")["variant_id"].ToString());
                liquidityPool.PoolLiquidityTypeId = Shared.Keys.Database.PoolLiquidityType.ScryptoMapping[liquidityType];
            }
            if (liquidityPool.PoolLiquidityTypeId == Shared.Keys.Database.PoolLiquidityType.Private)
            {
                // manager badge
                var managerField = poolFields.FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "pool_manager_badge_resource_manager");
                var managerVariant = int.Parse(managerField["variant_id"].ToString());
                if (managerVariant == Shared.Keys.Scrypto.Variants.Option.Some)
                {
                    var managerBadgeResourceAddress = managerField["fields"][0]["value"].ToString();
                    if (liquidityPool.PoolManagerBadgeAddress != managerBadgeResourceAddress)
                    {
                        liquidityPool.PoolManagerBadgeAddress = managerBadgeResourceAddress;
                    }
                }
                // member badge
                var memberField = poolFields.FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "pool_member_badge_resource_manager");
                var memberVariant = int.Parse(memberField["variant_id"].ToString());
                if (memberVariant == Shared.Keys.Scrypto.Variants.Option.Some)
                {
                    var memberBadgeResourceAddress = memberField["fields"][0]["value"].ToString();
                    if (liquidityPool.PoolMemberBadgeAddress != memberBadgeResourceAddress)
                    {
                        liquidityPool.PoolMemberBadgeAddress = memberBadgeResourceAddress;
                    }
                }
            }

            if (liquidityPool.LpbadgeAddress == null)
            {
                liquidityPool.LpbadgeAddress = poolFields.FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "lp_badge_resource_manager")["value"].ToString();
            }
            if (liquidityPool.LiquidityMiningTokenAddress == null)
            {
                liquidityPool.LiquidityMiningTokenAddress = poolFields.FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "liquidity_mining_token_resource_manager")["value"].ToString();
            }

            var lpDataFields = poolFields.FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "lp_data")["fields"] as JArray;
            var totalLPAmount = lpDataFields.FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "total_lp_amount")["value"].ToString();
            if (liquidityPool.TotalLpamount != totalLPAmount)
            {
                liquidityPool.TotalLpamount = totalLPAmount;
            }

            var indexPoolOptionsField = poolFields.FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "index_pool_options");
            if (indexPoolOptionsField != null)
            {
                var indexPoolOptionsVariant = int.Parse(indexPoolOptionsField["variant_id"].ToString());
                if (indexPoolOptionsVariant == Shared.Keys.Scrypto.Variants.Option.Some)
                {
                    var indexPoolOptions = poolFields.FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "index_pool_options")["fields"] as JArray;
                    var indexPoolOptionsFields = indexPoolOptions.FirstOrDefault(i => i["type_name"] != null && i["type_name"].ToString() == "IndexPoolOptions")["fields"] as JArray;
                    var enableWeightsChanging = bool.Parse(indexPoolOptionsFields.FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "enable_weights_changing")["value"].ToString());
                    if (liquidityPool.EnableWeightsChanging != enableWeightsChanging)
                    {
                        liquidityPool.EnableWeightsChanging = enableWeightsChanging;
                    }
                }
            }

            return PlanetCoreNativeDbContext.HasUnsavedChanges;
        }
        private async Task<(DAL.ORM.Token Token, int? LastTokenOrder, List<DAL.ORM.Token> AddedTokens, bool ChangesMade)> GetOrCreateTokenAsync(string tokenAddress, List<DAL.ORM.Token> addedTokens, int? lastTokenOrder, CancellationToken cancellationToken)
        {
            bool changesMade = false;

            // check if token exists
            var token = await PlanetCoreNativeDbContext.Tokens
                                                            .Where(i => i.ResourceAddress == tokenAddress)
                                                            .FirstOrDefaultAsync(cancellationToken);
            if (token == null)
                token = addedTokens.Where(i => i.ResourceAddress == tokenAddress).FirstOrDefault();

            if (token == null)
            {
                // create the token
                token = new DAL.ORM.Token()
                {
                    ResourceAddress = tokenAddress,
                    CreationDate = DateTime.UtcNow
                };
                lastTokenOrder = (lastTokenOrder ?? 0) + 1;
                token.Order = lastTokenOrder.Value;
                // later, the token data will be synced
                await PlanetCoreNativeDbContext.Tokens.AddAsync(token);
                addedTokens.Add(token);
                changesMade = true;
            }

            return (token, lastTokenOrder, addedTokens, changesMade);
        }
        private async Task<(bool ChangesMade, int? LastTokenOrder, List<DAL.ORM.Token> AddedTokens)> UpdatePoolPartsDataAsync(DAL.ORM.LiquidityPool liquidityPool, int? lastTokenOrder, List<DAL.ORM.Token> addedTokens, JArray partsFields, Domain.BLL.RadixGateway.FungibleResourcesCollection fungible_Resources, CancellationToken cancellationToken)
        {
            bool changesMade = false;
            var lastPartOrder = liquidityPool.LiquidityPoolParts.Max(i => (int?)i.Order);
            foreach (var item in partsFields)
            {
                var partFields = item["fields"] as JArray;
                var partType = int.Parse(partFields.FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "part_type")["variant_id"].ToString());
                var partTypeId = Shared.Keys.Database.LiquidityPoolPartType.ScryptoMapping[partType];
                var vaultAddress = partFields.FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "vault")["value"].ToString();

                var vaultsCollection = fungible_Resources.Items.Single(i => (i as RadixGateway.FungibleResourcesCollectionItemVaultAggregated).Vaults.Items.Any(v => v.Vault_address == vaultAddress));
                var tokenAddress = vaultsCollection.Resource_address;
                var tokenAmount = (vaultsCollection as RadixGateway.FungibleResourcesCollectionItemVaultAggregated).Vaults.Items.Single(i => i.Vault_address == vaultAddress).Amount;

                var tokenHandleResult = await GetOrCreateTokenAsync(tokenAddress, addedTokens, lastTokenOrder, cancellationToken);
                var token = tokenHandleResult.Token; lastTokenOrder = tokenHandleResult.LastTokenOrder; addedTokens = tokenHandleResult.AddedTokens;

                // check if part exists
                var part = liquidityPool.LiquidityPoolParts
                                            .Where(i => i.LiquidityPoolPartTypeId == partTypeId && i.Token == token)
                                            .FirstOrDefault();

                string? weight = null;
                var liquidityWeightField = partFields.FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "liquidity_weight") as JObject;
                if (liquidityWeightField != null)
                {
                    var weightVarient = int.Parse(liquidityWeightField["variant_id"].ToString());
                    if (weightVarient == 1)
                    {
                        weight = (liquidityWeightField["fields"] as JArray)[0]["value"].ToString();
                    }
                }

                if (part == null)
                {
                    part = new DAL.ORM.LiquidityPoolPart()
                    {
                        LiquidityPoolPartTypeId = partTypeId,
                        Token = token
                    };
                    lastPartOrder = (lastPartOrder ?? 0) + 1;
                    part.Order = lastPartOrder.Value;
                    part.Vault = vaultAddress;
                    liquidityPool.LiquidityPoolParts.Add(part);
                }
                if (part.Amount != tokenAmount)
                {
                    part.Amount = tokenAmount;
                }
                if (part.Vault != vaultAddress)
                {
                    part.Vault = vaultAddress;
                }
                if (part.Weight != weight)
                {
                    part.Weight = weight;
                }
            }

            return (PlanetCoreNativeDbContext.HasUnsavedChanges, lastTokenOrder, addedTokens);
        }
        private async Task<(bool ChangesMade, int? LastTokenOrder, List<DAL.ORM.Token> AddedTokens)> UpdatePoolRulesDataAsync(DAL.ORM.LiquidityPool liquidityPool, int? lastTokenOrder, List<DAL.ORM.Token> addedTokens, JArray rulesFields, CancellationToken cancellationToken)
        {
            var lastRuleOrder = liquidityPool.PoolRules.Max(i => (int?)i.Order);

            var matchedRulesIds = new List<Guid>();
            foreach (var item in rulesFields)
            {
                var ruleType = int.Parse(item["variant_id"].ToString());
                var ruleTypeId = Shared.Keys.Database.PoolRuleType.ScryptoMapping[ruleType];

                if (ruleTypeId == Shared.Keys.Database.PoolRuleType.FeeRule)
                {
                    var ruleFields = item["fields"][0]["fields"] as JArray;

                    var feeRuleType = int.Parse(ruleFields.FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "rule_type")["variant_id"].ToString());
                    var feeRuleTypeId = Shared.Keys.Database.FeeRuleType.ScryptoMapping[feeRuleType];

                    var feeRuleValue = ruleFields.FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "value")["value"].ToString();

                    string? tokenAddress = null;
                    var resourceAddressField = ruleFields.FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "resource_address");
                    var resourceAddressVariant = int.Parse(resourceAddressField["variant_id"].ToString());
                    if (resourceAddressVariant == Shared.Keys.Scrypto.Variants.Option.Some)
                    {
                        tokenAddress = resourceAddressField["fields"][0]["value"].ToString();
                    }

                    var feeRuleCollectionStrategyVariant = int.Parse(ruleFields.FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "collection_strategy")["variant_id"].ToString());
                    var feeRuleCollectionStrategyId = Shared.Keys.Database.FeeRuleCollectionStrategy.ScryptoMapping[feeRuleCollectionStrategyVariant];

                    DAL.ORM.Token? token = null;
                    if (tokenAddress != null)
                    {
                        var tokenHandleResult = await GetOrCreateTokenAsync(tokenAddress, addedTokens, lastTokenOrder, cancellationToken);
                        token = tokenHandleResult.Token; lastTokenOrder = tokenHandleResult.LastTokenOrder; addedTokens = tokenHandleResult.AddedTokens;
                    }


                    var poolRule = liquidityPool.PoolRules
                                                            .Where(i =>
                                                                        i.PoolRuleTypeId == ruleTypeId
                                                                        && i.FeeRule != null
                                                                        && i.FeeRule.FeeRuleTypeId == feeRuleTypeId
                                                                        && ((i.FeeRule.Value == null && feeRuleValue == null) || i.FeeRule.Value == feeRuleValue)
                                                                        && ((i.FeeRule.TokenId == null && tokenAddress == null) || (i.FeeRule.Token != null && i.FeeRule.Token.ResourceAddress == tokenAddress))
                                                                        && i.FeeRule.FeeRuleCollectionStrategyId == feeRuleCollectionStrategyId
                                                                        && !matchedRulesIds.Contains(i.Id)
                                                                    )
                                                            .FirstOrDefault();
                    if (poolRule != null)
                    {
                        matchedRulesIds.Add(poolRule.Id);
                    }
                    else
                    {
                        poolRule = new DAL.ORM.PoolRule()
                        {
                            PoolRuleTypeId = ruleTypeId
                        };
                        lastRuleOrder = (lastRuleOrder ?? 0) + 1;
                        poolRule.Order = lastRuleOrder.Value;
                        var feeRule = new DAL.ORM.FeeRule()
                        {
                            FeeRuleTypeId = feeRuleTypeId,
                            Value = feeRuleValue,
                            FeeRuleCollectionStrategyId = feeRuleCollectionStrategyId
                        };
                        if (token != null)
                            feeRule.Token = token;
                        poolRule.FeeRule = feeRule;
                        liquidityPool.PoolRules.Add(poolRule);
                    }
                }

            }
            return (PlanetCoreNativeDbContext.HasUnsavedChanges, lastTokenOrder, addedTokens);
        }
        private async Task<bool> UpdatePoolLiquidityPositionsAsync(DAL.ORM.LiquidityPool liquidityPool, JArray lpsDataFields, RadixGateway.RadixGatewayClient gatewayClient, CancellationToken cancellationToken)
        {
            bool changesMade = false;
            var lastLPOrder = liquidityPool.LiquidityPositions.Max(i => (int?)i.Order);

            foreach (var item in lpsDataFields)
            {
                var lpBadgeId = item["value"].ToString();
                var lp = liquidityPool.LiquidityPositions.Where(i => i.LpbadgeId == lpBadgeId).FirstOrDefault();
                if (lp == null)
                {
                    lp = new DAL.ORM.LiquidityPosition()
                    {
                        LpbadgeId = lpBadgeId
                    };
                    lastLPOrder = (lastLPOrder ?? 0) + 1;
                    lp.Order = lastLPOrder.Value;
                    liquidityPool.LiquidityPositions.Add(lp);
                    changesMade = true;
                }
            }

            var nonExistentLPs = liquidityPool.LiquidityPositions.Where(lp => !lpsDataFields.Any(glp => lp.LpbadgeId == glp["value"].ToString())).ToList();
            if (nonExistentLPs.Any())
                changesMade = true;
            foreach (var item in nonExistentLPs)
            {
                PlanetCoreNativeDbContext.Entry(item).State = EntityState.Deleted;
            }

            var existingLps = liquidityPool.LiquidityPositions.Where(lp => !nonExistentLPs.Any(nlp => lp.LpbadgeId == nlp.LpbadgeId)).ToList();

            if (existingLps.Any())
            {
                // getting lp amount
                var request = new RadixGateway.StateNonFungibleDataRequest()
                {
                    Resource_address = liquidityPool.LpbadgeAddress,
                    Non_fungible_ids = liquidityPool.LiquidityPositions.Select(i => i.LpbadgeId).ToList()
                };
                var response = await gatewayClient.NonFungibleDataAsync(request, cancellationToken);

                foreach (var liquidityProvider in existingLps)
                {
                    var item = response.Non_fungible_ids.Where(i => liquidityProvider.LpbadgeId == i.Non_fungible_id).FirstOrDefault();
                    if (item == null || item.Is_burned)       // lp position doesn't exist anymore, will be removed
                        continue;
                    //var lpAmount = (item.Data.Programmatic_json as JObject)["fields"].FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "lp_amount")["value"].ToString();
                    ///// here
                    var packageMajorVersion = liquidityPool.Package.Version.Remove(liquidityPool.Package.Version.IndexOf("."));
                    string totalLPAmountString;
                    if (packageMajorVersion == "1")
                    {
                        var lpAmountField = (item.Data.Programmatic_json as RadixGateway.ProgrammaticScryptoSborValueTuple).Fields.FirstOrDefault(i => i.Field_name != null && i.Field_name == "lp_amount");
                        totalLPAmountString = (lpAmountField as RadixGateway.ProgrammaticScryptoSborValueDecimal).Value;
                    }
                    else
                    {
                        // version 2.0.0 and above
                        BigDecimal totalLPAmount = 0;
                        var lpDataField = (item.Data.Programmatic_json as RadixGateway.ProgrammaticScryptoSborValueTuple).Fields.FirstOrDefault(i => i.Field_name != null && i.Field_name == "lp_data");
                        var lpDataElements = (lpDataField as RadixGateway.ProgrammaticScryptoSborValueArray).Elements;
                        // here sync LiquidityPositionData in database
                        foreach (var element in lpDataElements)
                        {
                            var tuple = element as RadixGateway.ProgrammaticScryptoSborValueTuple;
                            var resourceAddressField = tuple.Fields.FirstOrDefault(i => i.Field_name != null && i.Field_name == "resource_address");
                            var lpAmountField = tuple.Fields.FirstOrDefault(i => i.Field_name != null && i.Field_name == "lp_amount");
                            var lpAmount = (lpAmountField as RadixGateway.ProgrammaticScryptoSborValueDecimal).Value;
                            totalLPAmount += BigDecimal.Parse(lpAmount);
                        }
                        totalLPAmountString = totalLPAmount.ToString();
                    }
                    if (liquidityProvider.Lpamount != totalLPAmountString)
                    {
                        liquidityProvider.Lpamount = totalLPAmountString;
                        changesMade = true;
                    }
                }

                var accountAddressChangesMade = await UpdateAccountAddresses(liquidityPool, existingLps, gatewayClient, cancellationToken);
                if (accountAddressChangesMade)
                    changesMade = true;
            }

            return changesMade;
        }
        private async Task<bool> UpdateAccountAddresses(LiquidityPool liquidityPool, List<LiquidityPosition> existingLiquidityProviders, RadixGatewayClient gatewayClient, CancellationToken cancellationToken)
        {
            var holdingAccounts = await GetNonFungibleIdsAccountsAddressesAsync(liquidityPool.LpbadgeAddress, existingLiquidityProviders.Select(i => i.LpbadgeId).ToList(), gatewayClient, cancellationToken);

            //var detailsItem = await gatewayClient.NonFungibleLocationAsync(new StateNonFungibleLocationRequest
            //{
            //    Resource_address = liquidityPool.LpbadgeAddress,
            //    Non_fungible_ids = liquidityPool.LiquidityPositions.Select(i => i.LpbadgeId).ToList()
            //});

            //var stateEntityDetailsRequest = new StateEntityDetailsRequest()
            //{
            //    Addresses = detailsItem.Non_fungible_ids.Select(s => s!.Owning_vault_address).ToArray(),
            //    Opt_ins = new StateEntityDetailsOptIns
            //    {
            //        Ancestor_identities = true,
            //    }
            //};
            //var entityDetails = await gatewayClient.StateEntityDetailsAsync(stateEntityDetailsRequest, cancellationToken);

            bool changesMade = false;

            //if (entityDetails.Items.Any())
            //    changesMade = true;

            foreach (var lp in existingLiquidityProviders)
            {
                var item = holdingAccounts.FirstOrDefault(i => i.NonFungibleId == lp.LpbadgeId);


                //var item = detailsItem.Non_fungible_ids.FirstOrDefault(i => lp.LpbadgeId == i.Non_fungible_id);
                //var detail = entityDetails.Items.FirstOrDefault(x => x.Address == item.Owning_vault_address);

                if (item != default && lp.AccountAddress != item.AccountAddress)
                {
                    lp.AccountAddress = item.AccountAddress;
                    changesMade = true;
                }
            }

            return changesMade;

            //liquidityProvider.AccountAddress = entityDetails.Items.
        }

        #endregion
        #region Tokens
        internal async Task<List<DAL.ORM.Token>?> GetNextTokensToSyncAsync(List<Guid> processedIds, DateTime? CreationDate, CancellationToken cancellationToken)
        {
            var tokensQueryable = PlanetCoreNativeDbContext.Tokens.AsQueryable();
            tokensQueryable = tokensQueryable.Where(i => i.ResourceAddress != null && !processedIds.Contains(i.Id));
            if (CreationDate.HasValue)
                tokensQueryable = tokensQueryable.Where(i => i.CreationDate >= CreationDate.Value);
            tokensQueryable = tokensQueryable.OrderBy(i => i.CreationDate).ThenBy(i => i.Id);
            var tokensToSync = await tokensQueryable
                                        .Take(Shared.Settings.Agents.DataSynchronizer.TokensSyncPatchSize)
                                        .ToListAsync(cancellationToken);
            return tokensToSync;
        }
        internal async Task<bool> SyncTokensDataAsync(List<DAL.ORM.Token> tokens, RadixGateway.RadixGatewayClient gatewayClient, CancellationToken cancellationToken)
        {
            bool changesMade = false;
            var request = new RadixGateway.StateEntityDetailsRequest()
            {
                Addresses = tokens.Select(i => i.ResourceAddress).ToList()
            };
            var response = await gatewayClient.StateEntityDetailsAsync(request, cancellationToken);
            if (response == null)
                return false;

            if (!response.Items.Any())
                return false;

            foreach (var item in response.Items)
            {
                var token = tokens.SingleOrDefault(i => i.ResourceAddress == item.Address);
                if (token != null)
                {
                    var nameField = item.Metadata.Items.Where(i => i.Key == "name").FirstOrDefault();
                    if (nameField != null)
                    {
                        var nameFieldStringValue = nameField.Value.Typed as RadixGateway.MetadataStringValue;
                        if (nameFieldStringValue != null)
                        {
                            if (token.Name != nameFieldStringValue.Value)
                            {
                                token.Name = nameFieldStringValue.Value;
                                changesMade = true;
                            }
                        }
                    }
                    var symbolField = item.Metadata.Items.Where(i => i.Key == "symbol").FirstOrDefault();
                    if (symbolField != null)
                    {
                        var symbolFieldStringValue = symbolField.Value.Typed as RadixGateway.MetadataStringValue;
                        if (symbolFieldStringValue != null)
                        {
                            if (token.Symbol != symbolFieldStringValue.Value)
                            {
                                token.Symbol = symbolFieldStringValue.Value;
                                changesMade = true;
                            }
                        }
                    }
                    var iconURLField = item.Metadata.Items.Where(i => i.Key == "icon_url").FirstOrDefault();
                    if (iconURLField != null)
                    {
                        var iconURLFieldUrlValue = iconURLField.Value.Typed as RadixGateway.MetadataUrlValue;
                        if (iconURLFieldUrlValue != null)
                        {
                            if (token.IconUrl != iconURLFieldUrlValue.Value)
                            {
                                token.IconUrl = iconURLFieldUrlValue.Value;
                                changesMade = true;
                            }
                        }
                    }
                }
            }
            if (PlanetCoreNativeDbContext.HasUnsavedChanges)
            {
                try
                {
                    var rowsAffected = await PlanetCoreNativeDbContext.SaveChangesAsync(cancellationToken);
                }
                catch (Exception ex)
                {
                    await Shared.CodeBase.Logger.LogErrorAsync($"Failed sync token data, failed to save changes to the database, TokenId: ##");         // {token.Id}
                    await Shared.CodeBase.Logger.LogErrorAsync(ex);
                }
            }
            return true;
        }
        #endregion
        #region Treasuries
        internal async Task<DAL.ORM.Treasury?> GetNextTreasuryToSyncAsync(List<Guid> processedIds, DateTime? CreationDate, CancellationToken cancellationToken)
        {
            var treasurieQueryable = PlanetCoreNativeDbContext.Treasuries.AsQueryable();
            treasurieQueryable = treasurieQueryable.Where(i => !processedIds.Contains(i.Id));
            if (CreationDate.HasValue)
                treasurieQueryable = treasurieQueryable.Where(i => i.CreationDate >= CreationDate.Value);
            treasurieQueryable = treasurieQueryable.OrderBy(i => i.CreationDate).ThenBy(i => i.Id);
            var treasuryToSync = await treasurieQueryable
                                        .Include(i => i.Package)
                                        .Include(i => i.TreasuryTokens)
                                            .ThenInclude(i => i.Token)
                                        .FirstOrDefaultAsync(cancellationToken);
            return treasuryToSync;
        }
        internal async Task<bool> SyncTreasuryDataAsync(DAL.ORM.Treasury treasury, RadixGateway.RadixGatewayClient gatewayClient, CancellationToken cancellationToken)
        {
            bool changesMade = false;
            var lastTokenOrder = await PlanetCoreNativeDbContext.Tokens.MaxAsync(i => (int?)i.Order, cancellationToken);
            var lastTreasuryTokenOrder = treasury.TreasuryTokens.Max(i => (int?)i.Order);
            var addedTokens = new List<DAL.ORM.Token>();
            var request = new RadixGateway.StateEntityDetailsRequest()
            {
                Addresses = new List<string>()
                {
                    treasury.ComponentAddress
                },
                Aggregation_level = RadixGateway.ResourceAggregationLevel.Vault
            };
            var response = await gatewayClient.StateEntityDetailsAsync(request, cancellationToken);
            if (response == null)
                return false;

            if (!response.Items.Any())
                return false;

            var itemDetails = response.Items.ToList()[0].Details as PlanetCoreNative.Domain.BLL.RadixGateway.StateEntityDetailsResponseComponentDetails;
            if (itemDetails == null)
                return false;

            var treasuryFields = (itemDetails.State as JObject)["fields"] as JArray;

            var vaultsFields = treasuryFields.FirstOrDefault(i => i["field_name"] != null && i["field_name"].ToString() == "vaults")["elements"] as JArray;

            foreach (var vaultField in vaultsFields)
            {
                var vaultAddress = vaultField["value"].ToString();

                var vaultsCollection = response.Items.ToList()[0].Fungible_resources.Items.Single(i => (i as RadixGateway.FungibleResourcesCollectionItemVaultAggregated).Vaults.Items.Any(v => v.Vault_address == vaultAddress));
                var tokenAddress = vaultsCollection.Resource_address;
                var tokenAmount = (vaultsCollection as RadixGateway.FungibleResourcesCollectionItemVaultAggregated).Vaults.Items.Single(i => i.Vault_address == vaultAddress).Amount;

                var tokenHandleResult = await GetOrCreateTokenAsync(tokenAddress, addedTokens, lastTokenOrder, cancellationToken);
                var token = tokenHandleResult.Token; lastTokenOrder = tokenHandleResult.LastTokenOrder; addedTokens = tokenHandleResult.AddedTokens;
                if (tokenHandleResult.ChangesMade) changesMade = true;

                // check if treasury token exists
                var treasuryToken = treasury.TreasuryTokens
                                        .Where(i => i.Token.ResourceAddress == tokenAddress)
                                        .FirstOrDefault();
                if (treasuryToken == null)
                {
                    treasuryToken = new DAL.ORM.TreasuryToken()
                    {
                        Token = token
                    };
                    lastTreasuryTokenOrder = (lastTreasuryTokenOrder ?? 0) + 1;
                    treasuryToken.Order = lastTreasuryTokenOrder.Value;
                    treasury.TreasuryTokens.Add(treasuryToken);
                    changesMade = true;
                }
                if (treasuryToken.Amount != tokenAmount)
                {
                    treasuryToken.Amount = tokenAmount;
                    changesMade = true;
                }
            }

            if (PlanetCoreNativeDbContext.HasUnsavedChanges)
            {
                try
                {
                    var rowsAffected = await PlanetCoreNativeDbContext.SaveChangesAsync(cancellationToken);
                }
                catch (Exception ex)
                {
                    await Shared.CodeBase.Logger.LogErrorAsync($"Failed sync treasury data, failed to save changes to the database, TreasuryId: {treasury.Id}");
                    await Shared.CodeBase.Logger.LogErrorAsync(ex);
                }
            }
            return true;
        }
        #endregion
        #region PoolParticipants
        internal async Task<DAL.ORM.LiquidityPool?> GetNextPoolToSyncParticipantsAsync(List<Guid> processedIds, DateTime? CreationDate, CancellationToken cancellationToken)
        {
            var poolsQueryable = PlanetCoreNativeDbContext.LiquidityPools.AsQueryable();
            poolsQueryable = poolsQueryable.Where(i => !processedIds.Contains(i.Id));
            if (CreationDate.HasValue)
                poolsQueryable = poolsQueryable.Where(i => i.CreationDate >= CreationDate.Value);
            poolsQueryable = poolsQueryable.Where(i =>
                                                        i.PoolLiquidityTypeId == Shared.Keys.Database.PoolLiquidityType.Private
                                                        && i.PoolManagerBadgeAddress != null
                                                        && i.PoolMemberBadgeAddress != null
                                                    );
            poolsQueryable = poolsQueryable.OrderBy(i => i.CreationDate).ThenBy(i => i.Id);
            var poolToSync = await poolsQueryable
                                        .Include(i => i.LiquidityPoolParticipants)
                                        .FirstOrDefaultAsync(cancellationToken);
            return poolToSync;
        }
        internal async Task<bool> SyncPrivatePoolParticipantsAsync(DAL.ORM.LiquidityPool liquidityPool, RadixGateway.RadixGatewayClient gatewayClient, CancellationToken cancellationToken)
        {
            var result = await SyncPrivatePoolRoleParticipantsAsync(liquidityPool, Shared.Keys.Database.LiquidityPoolParticipantRole.PoolManager, gatewayClient, cancellationToken);
            if (!result)
                return false;
            result = await SyncPrivatePoolRoleParticipantsAsync(liquidityPool, Shared.Keys.Database.LiquidityPoolParticipantRole.PoolMember, gatewayClient, cancellationToken);
            if (!result)
                return false;
            if (PlanetCoreNativeDbContext.HasUnsavedChanges)
            {
                try
                {
                    var rowsAffected = await PlanetCoreNativeDbContext.SaveChangesAsync(cancellationToken);
                }
                catch (Exception ex)
                {
                    await Shared.CodeBase.Logger.LogErrorAsync($"Failed sync liquidity pool participants, failed to save changes to the database, LiquidityPoolId: {liquidityPool.Id}");
                    await Shared.CodeBase.Logger.LogErrorAsync(ex);
                }
            }
            return true;
        }
        private async Task<bool> SyncPrivatePoolRoleParticipantsAsync(DAL.ORM.LiquidityPool liquidityPool, Guid participantRoleId, RadixGateway.RadixGatewayClient gatewayClient, CancellationToken cancellationToken)
        {
            var request = new RadixGateway.StateNonFungibleIdsRequest();
            if (participantRoleId == Shared.Keys.Database.LiquidityPoolParticipantRole.PoolManager)
            {
                request.Resource_address = liquidityPool.PoolManagerBadgeAddress;
            }
            else if (participantRoleId == Shared.Keys.Database.LiquidityPoolParticipantRole.PoolMember)
            {
                request.Resource_address = liquidityPool.PoolMemberBadgeAddress;
            }
            string? cursor = null;

            var nongungibleIds = new List<string>();
            do
            {
                var response = await gatewayClient.NonFungibleIdsAsync(request, cancellationToken);
                if (response == null)
                    return false;
                cursor = response.Non_fungible_ids.Next_cursor;
                if (!response.Non_fungible_ids.Items.Any())
                    break;
                nongungibleIds.AddRange(response.Non_fungible_ids.Items);
                if (cursor == null)
                    break;
                await Task.Delay(Shared.Settings.Agents.DataSynchronizer.SingleOperationInterval);
            } while (true);
            var result = await SyncPrivatePoolRoleParticipantsNonFungibleIdsAsync(liquidityPool, participantRoleId, nongungibleIds, gatewayClient, cancellationToken);
            if (!result)
                return false;
            return true;
        }
        private async Task<bool> SyncPrivatePoolRoleParticipantsNonFungibleIdsAsync(DAL.ORM.LiquidityPool liquidityPool, Guid participantRoleId, List<string> nonFungibleIds, RadixGateway.RadixGatewayClient gatewayClient, CancellationToken cancellationToken)
        {
            var removedParticipants = liquidityPool.LiquidityPoolParticipants
                                                        .Where(i =>
                                                                    i.LiquidityPoolParticipantRoleId == participantRoleId
                                                                    && !nonFungibleIds.Contains(i.BadgeId)
                                                                )
                                                        .ToList();
            var newParticipants = nonFungibleIds
                                        .Where(id =>
                                                    !liquidityPool.LiquidityPoolParticipants.Any(i => i.LiquidityPoolParticipantRoleId == participantRoleId && i.BadgeId == id)
                                                )
                                        .ToList();
            foreach (var item in removedParticipants)
            {
                PlanetCoreNativeDbContext.Entry(item).State = EntityState.Deleted;
            }
            foreach (var item in newParticipants)
            {
                var participant = new DAL.ORM.LiquidityPoolParticipant()
                {
                    LiquidityPoolParticipantRoleId = participantRoleId,
                    BadgeId = item,
                    LiquidityPoolId = liquidityPool.Id
                };
                liquidityPool.LiquidityPoolParticipants.Add(participant);
            }
            
            var existingParticipants = liquidityPool.LiquidityPoolParticipants.Where(p => p.LiquidityPoolParticipantRoleId == participantRoleId && !removedParticipants.Any(rp => p.BadgeId == rp.BadgeId)).ToList();
            if (existingParticipants.Any())
            {
                var result = await UpdateParticipantsHoldingAccountsAddressesAsync(liquidityPool, participantRoleId, existingParticipants, gatewayClient, cancellationToken);
            }

            //if (PlanetCoreNativeDbContext.HasUnsavedChanges)
            //{
            //    try
            //    {
            //        var rowsAffected = await PlanetCoreNativeDbContext.SaveChangesAsync(cancellationToken);
            //    }
            //    catch (Exception ex)
            //    {
            //        await Shared.CodeBase.Logger.LogErrorAsync($"Failed sync liquidity pool participants, failed to save changes to the database, LiquidityPoolId: {liquidityPool.Id}");
            //        await Shared.CodeBase.Logger.LogErrorAsync(ex);
            //    }
            //}
            return true;
        }
        private async Task<bool> UpdateParticipantsHoldingAccountsAddressesAsync(LiquidityPool liquidityPool, Guid participantRoleId, List<LiquidityPoolParticipant> existingPoolParticipants, RadixGatewayClient gatewayClient, CancellationToken cancellationToken)
        {
            string resourceAddress = null;
            if (participantRoleId == Shared.Keys.Database.LiquidityPoolParticipantRole.PoolManager)
            {
                resourceAddress = liquidityPool.PoolManagerBadgeAddress;
            }
            else if (participantRoleId == Shared.Keys.Database.LiquidityPoolParticipantRole.PoolMember)
            {
                resourceAddress = liquidityPool.PoolMemberBadgeAddress;
            }
            var holdingAccounts = await GetNonFungibleIdsAccountsAddressesAsync(resourceAddress, existingPoolParticipants.Select(i => i.BadgeId).ToList(), gatewayClient, cancellationToken);
            bool changesMade = false;
            foreach (var poolParticipant in existingPoolParticipants)
            {
                var item = holdingAccounts.FirstOrDefault(i => i.NonFungibleId == poolParticipant.BadgeId);
                if (item != default && poolParticipant.AccountAddress != item.AccountAddress)
                {
                    poolParticipant.AccountAddress = item.AccountAddress;
                    changesMade = true;
                }
            }
            return changesMade;
        }
        #endregion

















        private async Task<List<(string NonFungibleId, string AccountAddress)>> GetNonFungibleIdsAccountsAddressesAsync(string resourceAddress, List<string> nonFungibleIds, RadixGatewayClient gatewayClient, CancellationToken cancellationToken)
        {
            var detailsItem = await gatewayClient.NonFungibleLocationAsync(new StateNonFungibleLocationRequest
            {
                Resource_address = resourceAddress,
                Non_fungible_ids = nonFungibleIds
            });

            var stateEntityDetailsRequest = new StateEntityDetailsRequest()
            {
                Addresses = detailsItem.Non_fungible_ids.Select(s => s!.Owning_vault_address).ToArray(),
                Opt_ins = new StateEntityDetailsOptIns
                {
                    Ancestor_identities = true,
                }
            };
            var entityDetails = await gatewayClient.StateEntityDetailsAsync(stateEntityDetailsRequest, cancellationToken);

            var holdingAccounts = new List<(string NonFungibleId, string AccountAddress)>();
            foreach (var nonFungibleId in nonFungibleIds)
            {
                var item = detailsItem.Non_fungible_ids.FirstOrDefault(i => nonFungibleId == i.Non_fungible_id);
                var detail = entityDetails.Items.FirstOrDefault(x => x.Address == item.Owning_vault_address);
                if (detail != null)
                {
                    holdingAccounts.Add((nonFungibleId, detail!.Ancestor_identities.Owner_address));
                }
            }
            return holdingAccounts;
        }
    }
}
