using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Agents.Workers.TradesValuesCalculator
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

        public async Task CalculateTradesValuesAsync(CancellationToken cancellationToken)
        {
            try
            {
                var radixHttpClient = new HttpClient();
                var productValue = new ProductInfoHeaderValue("RadixPlanetDEX", "1.0");
                radixHttpClient.DefaultRequestHeaders.UserAgent.Add(productValue);
                var radixGatewayClient = new Domain.BLL.RadixGateway.RadixGatewayClient(radixHttpClient);
                radixGatewayClient.BaseUrl = Shared.Settings.RadixGateway.GatewayURL;
                var bitfinexGatewayClient = new RESTAPIClient(Shared.Settings.Bitfinex.GatewayURL);
                await CalculateTradesValuesAsync(radixGatewayClient, bitfinexGatewayClient, cancellationToken);
                await Task.Delay(Shared.Settings.Agents.TradesValuesCalculator.SingleOperationInterval);
            }
            catch (Exception ex)
            {
                await Shared.CodeBase.Logger.LogErrorAsync(ex);
            }
        }
        private async Task<bool> CalculateTradesValuesAsync(RadixGateway.RadixGatewayClient radixGatewayClient, RESTAPIClient bitfinexGatewayClient, CancellationToken cancellationToken)
        {
            var layer = new Access(PlanetCoreNativeDbContext);
            var processedIds = new List<Guid>();
            DateTime? timestamp = null;
            DAL.ORM.Trade? tradeToCalculateValuesFor;
            bool overallResult = true;
            do
            {
                tradeToCalculateValuesFor = await layer.GetNextTradeToCalculateValuesForAsync(processedIds, timestamp, cancellationToken);
                await Task.Delay(Shared.Settings.Agents.TradesValuesCalculator.SingleOperationInterval);
                if (tradeToCalculateValuesFor != null)
                {
                    // process
                    var result = await layer.CalculateTradeValuesAsync(radixGatewayClient, bitfinexGatewayClient, tradeToCalculateValuesFor, cancellationToken);
                    if (!result)
                    {
                        overallResult = false;
                        // log failure but contiue to sync the rest of the pools
                        await Shared.CodeBase.Logger.LogErrorAsync($"Failed to sync package data, PackageId: {tradeToCalculateValuesFor.Id}");
                    }

                    if (tradeToCalculateValuesFor.TimeStamp != timestamp)
                    {
                        timestamp = tradeToCalculateValuesFor.TimeStamp;
                        processedIds.Clear();
                    }
                    processedIds.Add(tradeToCalculateValuesFor.Id);
                }
            } while (tradeToCalculateValuesFor != null);
            await Task.Delay(Shared.Settings.Agents.TradesValuesCalculator.SingleOperationInterval);
            return overallResult;
        }
    }
}
