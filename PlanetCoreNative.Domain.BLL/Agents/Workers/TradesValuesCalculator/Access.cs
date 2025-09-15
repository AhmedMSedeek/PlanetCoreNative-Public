using Microsoft.EntityFrameworkCore;
using Singulink.Numerics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Agents.Workers.TradesValuesCalculator
{
    internal class Access
    {
        private DAL.ORM.PlanetCoreNativeDbContext dbContext { get; set; }
        internal Access(DAL.ORM.PlanetCoreNativeDbContext planetCoreNativeDbContext)
        {
            dbContext = planetCoreNativeDbContext;
        }
        internal async Task<DAL.ORM.Trade?> GetNextTradeToCalculateValuesForAsync(List<Guid> processedIds, DateTime? timestamp, CancellationToken cancellationToken)
        {
            var tradesQueryable = dbContext.Trades
                                                .Include(i => i.LiquidityPool)
                                                //.ThenInclude(i => i.LiquidityPoolParts)
                                                .Where(i => !i.TradeValues.Any())
                                                .AsQueryable();
            tradesQueryable = tradesQueryable.Where(i => !processedIds.Contains(i.Id));
            if (timestamp.HasValue)
                tradesQueryable = tradesQueryable.Where(i => i.TimeStamp >= timestamp.Value);
            tradesQueryable = tradesQueryable
                                .OrderBy(i => i.TimeStamp)
                                .ThenBy(i => i.TransactionTradeNumber)
                                .ThenBy(i => i.Id);
            var tradeToSync = await tradesQueryable
                                        .FirstOrDefaultAsync(cancellationToken);
            return tradeToSync;
        }
        internal async Task<bool> CalculateTradeValuesAsync(RadixGateway.RadixGatewayClient radixGatewayClient, RESTAPIClient bitfinexGatewayClient, DAL.ORM.Trade trade, CancellationToken cancellationToken)
        {
            DAL.ORM.TradeValue? tradeValueInXRD = null;
            if (trade.FromTokenId == Shared.Keys.Database.Token.Radix)
            {
                tradeValueInXRD = new DAL.ORM.TradeValue()
                {
                    TradeId = trade.Id,
                    ReferenceTokenId = Shared.Keys.Database.Token.Radix,
                    Value = trade.FromAmount
                };
            }
            else if (trade.ToTokenId == Shared.Keys.Database.Token.Radix)
            {
                tradeValueInXRD = new DAL.ORM.TradeValue()
                {
                    TradeId = trade.Id,
                    ReferenceTokenId = Shared.Keys.Database.Token.Radix,
                    Value = trade.ToAmount
                };
            }
            else
            {
                //var poolLiquidityContainsXRD = call api at trade timestamp to check pool contents
                //if (poolLiquidityContainsXRD)
                //{
                        // calculate using average price
                //}
                //else
                //{
                //    // to be determined
                //}
            }
            if (tradeValueInXRD != null)
            {
                DateTimeOffset timestampUTCOffset = DateTime.SpecifyKind(trade.TimeStamp, DateTimeKind.Utc);
                var epochTime = timestampUTCOffset.ToUnixTimeMilliseconds();

                var bitfininxController = "tickers";
                var bitfininxAction = $"hist?symbols=tXRDUSD&end={epochTime}&limit=1";

                var response = await bitfinexGatewayClient.SendAPIRequestAsync<List<List<string>>>(bitfininxController, bitfininxAction, null);
                if (!(response is List<List<string>>))
                    return false;
                var listResponse = (List<List<string>>)response;
                if (!listResponse.Any())
                    return false;
                var XRDPriceInUSD = listResponse
                                        .First()
                                        .Skip(1)
                                        .First();

                var valueInUSD = BigDecimal.Parse(tradeValueInXRD.Value) * BigDecimal.Parse(XRDPriceInUSD);
                valueInUSD = BigDecimal.Truncate(valueInUSD * (decimal)Math.Pow(10, 18)) / (decimal)Math.Pow(10, 18);

                var tradeValueInUSD = new DAL.ORM.TradeValue()
                {
                    TradeId = trade.Id,
                    ReferenceTokenId = Shared.Keys.Database.Token.UnitedStatesDollar,
                    Value = valueInUSD.ToString()
                };

                await dbContext.TradeValues.AddRangeAsync(tradeValueInXRD, tradeValueInUSD);
                var rowsAffected = await dbContext.SaveChangesAsync();
                if (rowsAffected == 0)
                    return false;
            }
            return true;
        }
    }
}
