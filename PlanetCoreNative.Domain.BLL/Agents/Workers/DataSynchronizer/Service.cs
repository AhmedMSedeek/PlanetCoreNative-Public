using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;

namespace PlanetCoreNative.Domain.BLL.Agents.Workers.DataSynchronizer
{
    public class Service
    {
        private DAL.ORM.PlanetCoreNativeDbContext PlanetCoreNativeDbContext { get; set; }
        public Service(DbContextOptions<DAL.ORM.PlanetCoreNativeDbContext> planetCoreNativeDBContextOptions) : this(new DAL.ORM.PlanetCoreNativeDbContext(planetCoreNativeDBContextOptions))
        {
        }
        private Service(DAL.ORM.PlanetCoreNativeDbContext planetCoreNativeDbContext)
        {
            PlanetCoreNativeDbContext = planetCoreNativeDbContext;
        }

        public async Task SyncDatabaseDataAsync(CancellationToken cancellationToken)
        {
            try
            {
                var httpClient = new HttpClient();
                var productValue = new ProductInfoHeaderValue("RadixPlanetDEX", "1.0");
                httpClient.DefaultRequestHeaders.UserAgent.Add(productValue);
                var gatewayClient = new Domain.BLL.RadixGateway.RadixGatewayClient(httpClient);
                gatewayClient.BaseUrl = Shared.Settings.RadixGateway.GatewayURL;
                await SyncPlanetSwapPackagesTransactionsAsync(gatewayClient, false, cancellationToken);
                await Task.Delay(Shared.Settings.Agents.DataSynchronizer.SingleOperationInterval);
                await SyncLiquidityPoolsDataAsync(gatewayClient, cancellationToken);
                await Task.Delay(Shared.Settings.Agents.DataSynchronizer.SingleOperationInterval);
                await SyncTokensDataAsync(gatewayClient, cancellationToken);
                await Task.Delay(Shared.Settings.Agents.DataSynchronizer.SingleOperationInterval);
                await SyncPlanetSwapPackagesTransactionsAsync(gatewayClient, true, cancellationToken);
                await Task.Delay(Shared.Settings.Agents.DataSynchronizer.SingleOperationInterval);
                await SyncTreasuriesDataAsync(gatewayClient, cancellationToken);
                await Task.Delay(Shared.Settings.Agents.DataSynchronizer.SingleOperationInterval);
                await SyncPrivatePoolsParticipantsAsync(gatewayClient, cancellationToken);
                await Task.Delay(Shared.Settings.Agents.DataSynchronizer.SingleOperationInterval);
            }
            catch (Exception ex)
            {
                await Shared.CodeBase.Logger.LogErrorAsync(ex);
            }
        }

        private async Task<bool> SyncPlanetSwapPackagesTransactionsAsync(RadixGateway.RadixGatewayClient gatewayClient, bool trades, CancellationToken cancellationToken)
        {
            var layer = new Access(PlanetCoreNativeDbContext);
            var processedIds = new List<Guid>();
            DateTime? creationDate = null;
            DAL.ORM.Package? packageToSync;
            bool overallResult = true;
            do
            {
                packageToSync = await layer.GetNextPlanetSwapPackageToSyncAsync(processedIds, creationDate, cancellationToken);
                await Task.Delay(Shared.Settings.Agents.DataSynchronizer.SingleOperationInterval);
                if (packageToSync != null)
                {
                    // process
                    var result = await layer.SyncPlanetSwapPackageDataAsync(packageToSync, gatewayClient, trades, cancellationToken);
                    if (!result)
                    {
                        overallResult = false;
                        // log failure but contiue to sync the rest of the pools
                        await Shared.CodeBase.Logger.LogErrorAsync($"Failed to sync package data, PackageId: {packageToSync.Id}");
                    }

                    if (packageToSync.CreationDate != creationDate)
                    {
                        creationDate = packageToSync.CreationDate;
                        processedIds.Clear();
                    }
                    processedIds.Add(packageToSync.Id);
                }
            } while (packageToSync != null);
            await Task.Delay(Shared.Settings.Agents.DataSynchronizer.SingleOperationInterval);
            return overallResult;
        }
        private async Task<bool> SyncLiquidityPoolsDataAsync(RadixGateway.RadixGatewayClient gatewayClient, CancellationToken cancellationToken)
        {
            var layer = new Access(PlanetCoreNativeDbContext);
            var processedIds = new List<Guid>();
            DateTime? creationDate = null;
            List<DAL.ORM.LiquidityPool>? poolsToSync;
            bool overallResult = true;
            do
            {
                poolsToSync = await layer.GetNextPoolsToSyncAsync(processedIds, creationDate, cancellationToken);
                await Task.Delay(Shared.Settings.Agents.DataSynchronizer.SingleOperationInterval);
                if (poolsToSync != null && poolsToSync.Any())
                {
                    // process
                    var result = await layer.SyncPoolsDataAsync(poolsToSync, gatewayClient, cancellationToken);
                    if (!result)
                    {
                        overallResult = false;
                        // log failure but contiue to sync the rest of the pools
                        await Shared.CodeBase.Logger.LogErrorAsync($"Failed to sync liquidity pool data, LiquidityPoolIds: ##");        //{poolToSync.Id}
                    }
                    foreach (var poolToSync in poolsToSync)
                    {

                        if (poolToSync.CreationDate != creationDate)
                        {
                            creationDate = poolToSync.CreationDate;
                            processedIds.Clear();
                        }
                        processedIds.Add(poolToSync.Id);
                    }
                }
            } while (poolsToSync != null && poolsToSync.Any());
            return overallResult;
        }
        private async Task<bool> SyncTokensDataAsync(RadixGateway.RadixGatewayClient gatewayClient, CancellationToken cancellationToken)
        {
            var layer = new Access(PlanetCoreNativeDbContext);
            var processedIds = new List<Guid>();
            DateTime? creationDate = null;
            List<DAL.ORM.Token>? tokensToSync;
            bool overallResult = true;
            do
            {
                tokensToSync = await layer.GetNextTokensToSyncAsync(processedIds, creationDate, cancellationToken);
                await Task.Delay(Shared.Settings.Agents.DataSynchronizer.SingleOperationInterval);
                if (tokensToSync != null && tokensToSync.Any())
                {
                    // process
                    var result = await layer.SyncTokensDataAsync(tokensToSync, gatewayClient, cancellationToken);
                    if (!result)
                    {
                        overallResult = false;
                        // log failure but contiue to sync the rest of the pools
                        await Shared.CodeBase.Logger.LogErrorAsync($"Failed to sync token data, TokenId: ##");      //{tokenToSync.Id}
                    }

                    foreach (var tokenToSync in tokensToSync)
                    {
                        if (tokenToSync.CreationDate != creationDate)
                        {
                            creationDate = tokenToSync.CreationDate;
                            processedIds.Clear();
                        }
                        processedIds.Add(tokenToSync.Id);
                    }
                }
            } while (tokensToSync != null && tokensToSync.Any());
            return overallResult;
        }
        private async Task<bool> SyncTreasuriesDataAsync(RadixGateway.RadixGatewayClient gatewayClient, CancellationToken cancellationToken)
        {
            var layer = new Access(PlanetCoreNativeDbContext);
            var processedIds = new List<Guid>();
            DateTime? creationDate = null;
            DAL.ORM.Treasury? treasuryToSync;
            bool overallResult = true;
            do
            {
                treasuryToSync = await layer.GetNextTreasuryToSyncAsync(processedIds, creationDate, cancellationToken);
                await Task.Delay(Shared.Settings.Agents.DataSynchronizer.SingleOperationInterval);
                if (treasuryToSync != null)
                {
                    // process
                    var result = await layer.SyncTreasuryDataAsync(treasuryToSync, gatewayClient, cancellationToken);
                    if (!result)
                    {
                        overallResult = false;
                        // log failure but contiue to sync the rest of the pools
                        await Shared.CodeBase.Logger.LogErrorAsync($"Failed to sync treasury data, TreasuryId: {treasuryToSync.Id}");
                    }

                    if (treasuryToSync.CreationDate != creationDate)
                    {
                        creationDate = treasuryToSync.CreationDate;
                        processedIds.Clear();
                    }
                    processedIds.Add(treasuryToSync.Id);
                }
            } while (treasuryToSync != null);
            return overallResult;
        }
        private async Task<bool> SyncPrivatePoolsParticipantsAsync(RadixGateway.RadixGatewayClient gatewayClient, CancellationToken cancellationToken)
        {
            var layer = new Access(PlanetCoreNativeDbContext);
            var processedIds = new List<Guid>();
            DateTime? creationDate = null;
            DAL.ORM.LiquidityPool? poolToSync;
            bool overallResult = true;
            do
            {
                poolToSync = await layer.GetNextPoolToSyncParticipantsAsync(processedIds, creationDate, cancellationToken);
                await Task.Delay(Shared.Settings.Agents.DataSynchronizer.SingleOperationInterval);
                if (poolToSync != null)
                {
                    // process
                    var result = await layer.SyncPrivatePoolParticipantsAsync(poolToSync, gatewayClient, cancellationToken);
                    if (!result)
                    {
                        overallResult = false;
                        // log failure but contiue to sync the rest of the pools
                        await Shared.CodeBase.Logger.LogErrorAsync($"Failed to sync liquidity pool participants, LiquidityPoolIds: ##");        //{poolToSync.Id}
                    }
                    if (poolToSync.CreationDate != creationDate)
                    {
                        creationDate = poolToSync.CreationDate;
                        processedIds.Clear();
                    }
                    processedIds.Add(poolToSync.Id);
                }
            } while (poolToSync != null);
            return overallResult;
        }
    }
}
