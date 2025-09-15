using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Agents.Workers.TokensPricesUpdater
{
    internal class Service
    {
        private DAL.ORM.PlanetCoreNativeDbContext PlanetCoreNativeDbContext { get; set; }
        internal Service(DbContextOptions<DAL.ORM.PlanetCoreNativeDbContext> planetCoreNativeDBContextOptions) : this(new DAL.ORM.PlanetCoreNativeDbContext(planetCoreNativeDBContextOptions))
        {
        }
        private Service(DAL.ORM.PlanetCoreNativeDbContext planetCoreNativeDbContext)
        {
            PlanetCoreNativeDbContext = planetCoreNativeDbContext;
        }

        internal async Task UpdateTokensPricesAsync(CancellationToken cancellationToken)
        {
            try
            {
                await UpdateRadixUSDPriceAsync(cancellationToken);
                await CalculatePoolsTokensPricesAsync(cancellationToken);
                await Task.Delay(Shared.Settings.Agents.TokensPricesUpdater.SingleOperationInterval);
            }
            catch (Exception ex)
            {
                await Shared.CodeBase.Logger.LogErrorAsync(ex);
            }
        }
        private async Task<bool> UpdateRadixUSDPriceAsync(CancellationToken cancellationToken)
        {
            var layer = new Access(PlanetCoreNativeDbContext);
            var result = await layer.UpdateRadixUSDPriceAsync(cancellationToken);
            return result;
        }
        private async Task<bool> CalculatePoolsTokensPricesAsync(CancellationToken cancellationToken)
        {
            // direct prices
            var directPricesResult = await CalculatePoolsTokensDirectPricesAsync(cancellationToken);
            if (!directPricesResult)
                return false;

            // Indirect prices, later
            // calculate indirect prices vs xrd for tokens that have no direct price with xrd
            // remove indirect prices vs xrd for tokens that does have direct price with xrd (that has been calculated before at the time when the token did not have direct price with xrd)

            // average prices
            // For all tokens other than xrd and usd, calculate average token price with xrd
            var layer = new Access(PlanetCoreNativeDbContext);
            var averagesResult = await layer.CalculateAverageTokensPricesInXRDAsync(cancellationToken);
            if (!averagesResult)
                return false;

            // tokens usd prices
            var usdResult = await layer.CalculateTokensUSDPricesAsync(cancellationToken);
            if (!usdResult)
                return false;

            return true;
        }
        private async Task<bool> CalculatePoolsTokensDirectPricesAsync(CancellationToken cancellationToken)
        {
            var layer = new Access(PlanetCoreNativeDbContext);
            var processedIds = new List<Guid>();
            DateTime? creationDate = null;
            DAL.ORM.LiquidityPool? poolToCalculate;
            bool overallResult = true;
            do
            {
                poolToCalculate = await layer.GetNextPoolToCalculateAsync(processedIds, creationDate, cancellationToken);
                await Task.Delay(Shared.Settings.Agents.TokensPricesUpdater.SingleOperationInterval);
                if (poolToCalculate != null)
                {
                    // process
                    var result = await layer.CalculatePoolTokensDirectPricesAsync(poolToCalculate, cancellationToken);
                    if (!result)
                    {
                        overallResult = false;
                        // log failure but contiue to sync the rest of the pools
                        await Shared.CodeBase.Logger.LogErrorAsync($"Failed to calculate tokens prices for pool, LiquidityPoolId: {poolToCalculate.Id}");
                    }

                    if (poolToCalculate.CreationDate != creationDate)
                    {
                        creationDate = poolToCalculate.CreationDate;
                        processedIds.Clear();
                    }
                    processedIds.Add(poolToCalculate.Id);
                }
            } while (poolToCalculate != null);
            await Task.Delay(Shared.Settings.Agents.DataSynchronizer.SingleOperationInterval);
            return overallResult;
        }
    }
}
