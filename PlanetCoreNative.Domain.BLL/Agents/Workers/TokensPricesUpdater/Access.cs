using Microsoft.EntityFrameworkCore;
using Singulink.Numerics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.BLL.Agents.Workers.TokensPricesUpdater
{
    internal class Access
    {
        private DAL.ORM.PlanetCoreNativeDbContext dbContext { get; set; }
        internal Access(DAL.ORM.PlanetCoreNativeDbContext planetCoreNativeDbContext)
        {
            dbContext = planetCoreNativeDbContext;
        }
        internal async Task<bool> UpdateRadixUSDPriceAsync(CancellationToken cancellationToken)
        {
            var client = new RESTAPIClient(Shared.Settings.Bitfinex.GatewayURL);
            var controller = "ticker";
            var action = "tXRDUSD";
            var response = await client.SendAPIRequestAsync<List<string>>(controller, action, null);
            if (!(response is List<string>))
                return false;
            var listResponse = (List<string>)response;
            if (!listResponse.Any())
                return false;
            var price = listResponse.First();
            var priceRecord = await dbContext.TokenPrices
                                                    .Where(i =>
                                                                    i.TokenId == Shared.Keys.Database.Token.Radix
                                                                    && i.ReferenceTokenId == Shared.Keys.Database.Token.UnitedStatesDollar
                                                                    && i.PriceSourceId == Shared.Keys.Database.PriceSource.Bitfinex
                                                                    && i.TokenPriceCalculationMethodId == Shared.Keys.Database.TokenPriceCalculationMethod.RemoteSourceQuerying
                                                            )
                                                    .SingleOrDefaultAsync(cancellationToken);
            bool changesMade = false;
            if (priceRecord == null)
            {
                priceRecord = new DAL.ORM.TokenPrice()
                {
                    TokenId = Shared.Keys.Database.Token.Radix,
                    ReferenceTokenId = Shared.Keys.Database.Token.UnitedStatesDollar,
                    PriceSourceId = Shared.Keys.Database.PriceSource.Bitfinex,
                    TokenPriceCalculationMethodId = Shared.Keys.Database.TokenPriceCalculationMethod.RemoteSourceQuerying
                };
                await dbContext.TokenPrices.AddAsync(priceRecord, cancellationToken);
                changesMade = true;
            }

            if (priceRecord.Price != price)
            {
                priceRecord.Price = price;
                priceRecord.UpdateDate = DateTime.UtcNow;
                changesMade = true;
            }

            bool result = true;
            if (changesMade)
            {
                var rowsAffected = await dbContext.SaveChangesAsync(cancellationToken);
                result = rowsAffected > 0;
            }
            return result;
        }
        internal async Task<DAL.ORM.LiquidityPool?> GetNextPoolToCalculateAsync(List<Guid> processedIds, DateTime? CreationDate, CancellationToken cancellationToken)
        {
            var poolsQueryable = dbContext.LiquidityPools.AsQueryable();
            poolsQueryable = poolsQueryable.Where(i => !processedIds.Contains(i.Id));
            if (CreationDate.HasValue)
                poolsQueryable = poolsQueryable.Where(i => i.CreationDate >= CreationDate.Value);
            poolsQueryable = poolsQueryable.OrderBy(i => i.CreationDate).ThenBy(i => i.Id);
            var poolToSync = await poolsQueryable
                                        .Include(i => i.LiquidityPoolParts)
                                        .FirstOrDefaultAsync(cancellationToken);
            return poolToSync;
        }
        internal async Task<bool> CalculatePoolTokensDirectPricesAsync(DAL.ORM.LiquidityPool liquidityPool, CancellationToken cancellationToken)
        {
            var poolLiquidityParts = liquidityPool.LiquidityPoolParts
                                                        .Where(i => i.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity)
                                                        .ToList();
            var liquidityTokensIds = poolLiquidityParts
                                        .Select(i => i.TokenId)
                                        .ToList();

            bool changesMade = false;
            for (int i = 0; i < liquidityTokensIds.Count; i++)
            {
                for (int x = 0; x < liquidityTokensIds.Count; x++)
                {
                    if (i != x)
                    {
                        var tokenId = liquidityTokensIds[i];
                        var referenceTokenId = liquidityTokensIds[x];

                        var tokenLiquidityPart = poolLiquidityParts.Single(i => i.TokenId == tokenId);
                        var tokenLiquidityAmount = BigDecimal.Parse(tokenLiquidityPart.Amount);

                        var referenceTokenLiquidityPart = poolLiquidityParts.Single(i => i.TokenId == referenceTokenId);
                        var referenceTokenLiquidityAmount = BigDecimal.Parse(referenceTokenLiquidityPart.Amount);

                        if (referenceTokenLiquidityAmount == 0 || tokenLiquidityAmount == 0)
                            continue;

                        var tokenPrice = referenceTokenLiquidityAmount / tokenLiquidityAmount;
                        tokenPrice = BigDecimal.Truncate(tokenPrice * (decimal)Math.Pow(10, 18)) / (decimal)Math.Pow(10, 18);

                        var priceRecord = await dbContext.TokenPrices
                                                            .Where(i =>
                                                                        i.TokenId == tokenId
                                                                        && i.ReferenceTokenId == referenceTokenId
                                                                        && i.PriceSourceId == Shared.Keys.Database.PriceSource.LiquidityPools
                                                                        && i.LiquidityPoolId == liquidityPool.Id
                                                                        && i.TokenPriceCalculationMethodId == Shared.Keys.Database.TokenPriceCalculationMethod.DirectCalculation
                                                                    )
                                                            .SingleOrDefaultAsync();
                        if (priceRecord == null)
                        {
                            priceRecord = new DAL.ORM.TokenPrice()
                            {
                                TokenId = tokenId,
                                ReferenceTokenId = referenceTokenId,
                                PriceSourceId = Shared.Keys.Database.PriceSource.LiquidityPools,
                                LiquidityPoolId = liquidityPool.Id,
                                TokenPriceCalculationMethodId = Shared.Keys.Database.TokenPriceCalculationMethod.DirectCalculation
                            };
                            await dbContext.TokenPrices.AddAsync(priceRecord, cancellationToken);
                            changesMade = true;
                        }

                        var stringPrice = tokenPrice.ToString();
                        if (priceRecord.Price != stringPrice)
                        {
                            priceRecord.Price = stringPrice;
                            priceRecord.UpdateDate = DateTime.UtcNow;
                            changesMade = true;
                        }
                    }
                }
            }

            bool result = true;
            if (changesMade)
            {
                var rowsAffected = await dbContext.SaveChangesAsync(cancellationToken);
                result = rowsAffected > 0;
            }
            return result;
        }
        internal async Task<bool> CalculateAverageTokensPricesInXRDAsync(CancellationToken cancellationToken)
        {
            var tokens = dbContext.Tokens.AsQueryable();

            // has liquidity
            tokens = tokens
                        .Where(i => i.LiquidityPoolParts.Any(p => p.LiquidityPoolPartTypeId == Shared.Keys.Database.LiquidityPoolPartType.Liquidity));

            // has direct/indirect (non-average) xrd price
            tokens = tokens
                        .Where(i => i.TokenPriceTokens.Any(p => 
                                                                p.TokenId != Shared.Keys.Database.Token.Radix
                                                                && p.TokenId != Shared.Keys.Database.Token.UnitedStatesDollar
                                                                && p.ReferenceTokenId == Shared.Keys.Database.Token.Radix
                                                                &&
                                                                (
                                                                    p.TokenPriceCalculationMethodId == Shared.Keys.Database.TokenPriceCalculationMethod.DirectCalculation
                                                                    || p.TokenPriceCalculationMethodId == Shared.Keys.Database.TokenPriceCalculationMethod.IndirectCalculation
                                                                )
                                                            ));

            var tokensIds = await tokens.Select(i => i.Id).ToListAsync(cancellationToken);

            bool changesMade = false;
            foreach (var tokenId in tokensIds)
            {
                var vsXRDPriceRecords = await dbContext.TokenPrices
                                                            .Where(i =>
                                                                        i.TokenId == tokenId
                                                                        && i.ReferenceTokenId == Shared.Keys.Database.Token.Radix
                                                                        &&
                                                                        (
                                                                            i.TokenPriceCalculationMethodId == Shared.Keys.Database.TokenPriceCalculationMethod.DirectCalculation
                                                                            || i.TokenPriceCalculationMethodId == Shared.Keys.Database.TokenPriceCalculationMethod.IndirectCalculation
                                                                        )
                                                                    )
                                                            .ToListAsync(cancellationToken);

                BigDecimal TotalPrices = 0;
                foreach (var item in vsXRDPriceRecords)
                {
                    TotalPrices += BigDecimal.Parse(item.Price);
                }
                var averagePrice = TotalPrices / vsXRDPriceRecords.Count;
                averagePrice = BigDecimal.Truncate(averagePrice * (decimal)Math.Pow(10, 18)) / (decimal)Math.Pow(10, 18);



                var averagePriceRecord = await dbContext.TokenPrices
                                                            .Where(i =>
                                                                        i.TokenId == tokenId
                                                                        && i.ReferenceTokenId == Shared.Keys.Database.Token.Radix
                                                                        && i.PriceSourceId == Shared.Keys.Database.PriceSource.LiquidityPools
                                                                        && i.TokenPriceCalculationMethodId == Shared.Keys.Database.TokenPriceCalculationMethod.PricesAveraging
                                                                    )
                                                            .SingleOrDefaultAsync(cancellationToken);

                if(averagePriceRecord == null)
                {
                    averagePriceRecord = new DAL.ORM.TokenPrice()
                    {
                        TokenId = tokenId,
                        ReferenceTokenId = Shared.Keys.Database.Token.Radix,
                        PriceSourceId = Shared.Keys.Database.PriceSource.LiquidityPools,
                        TokenPriceCalculationMethodId = Shared.Keys.Database.TokenPriceCalculationMethod.PricesAveraging
                    };
                    await dbContext.TokenPrices.AddAsync(averagePriceRecord);
                    changesMade = true;
                }

                var stringPrice = averagePrice.ToString();
                if (averagePriceRecord.Price != stringPrice)
                {
                    averagePriceRecord.Price = stringPrice;
                    averagePriceRecord.UpdateDate = DateTime.UtcNow;
                    changesMade = true;
                }
            }

            bool result = true;
            if (changesMade)
            {
                var rowsAffected = await dbContext.SaveChangesAsync(cancellationToken);
                result = rowsAffected > 0;
            }
            return result;
        }
        internal async Task<bool> CalculateTokensUSDPricesAsync(CancellationToken cancellationToken)
        {
            var tokens = dbContext.Tokens.AsQueryable();

            var pricesRecords = await dbContext.TokenPrices
                                                    .Where(i =>
                                                                (
                                                                    i.TokenId == Shared.Keys.Database.Token.Radix
                                                                    && i.ReferenceTokenId == Shared.Keys.Database.Token.UnitedStatesDollar
                                                                    && i.PriceSourceId == Shared.Keys.Database.PriceSource.Bitfinex
                                                                )
                                                                ||
                                                                (
                                                                    i.TokenId != Shared.Keys.Database.Token.Radix
                                                                    && i.TokenId != Shared.Keys.Database.Token.UnitedStatesDollar
                                                                    && i.ReferenceTokenId == Shared.Keys.Database.Token.Radix
                                                                    && i.TokenPriceCalculationMethodId == Shared.Keys.Database.TokenPriceCalculationMethod.PricesAveraging
                                                                )
                                                            )
                                                    .ToListAsync(cancellationToken);

            var xrdPriceRecord = pricesRecords
                                    .Where(i =>
                                                i.TokenId == Shared.Keys.Database.Token.Radix
                                                && i.ReferenceTokenId == Shared.Keys.Database.Token.UnitedStatesDollar
                                                && i.PriceSourceId == Shared.Keys.Database.PriceSource.Bitfinex
                                            )
                                    .FirstOrDefault();
            if (xrdPriceRecord == null)
                return false;

            var xrdUSDPrice = BigDecimal.Parse(xrdPriceRecord.Price);

            var otherTokensRecords = pricesRecords.Where(i => i.Id != xrdPriceRecord.Id).ToList();

            bool changesMade = false;
            foreach (var item in otherTokensRecords)
            {
                var tokenXRDPrice = BigDecimal.Parse(item.Price);
                var tokenUSDPrice = tokenXRDPrice * xrdUSDPrice;
                tokenUSDPrice = BigDecimal.Truncate(tokenUSDPrice * (decimal)Math.Pow(10, 18)) / (decimal)Math.Pow(10, 18);

                var tokenUSDPriceRecord = await dbContext.TokenPrices
                                                            .Where(i =>
                                                                        i.TokenId == item.TokenId
                                                                        && i.ReferenceTokenId == Shared.Keys.Database.Token.UnitedStatesDollar
                                                                        && i.PriceSourceId == Shared.Keys.Database.PriceSource.MultiSource
                                                                        && i.TokenPriceCalculationMethodId == Shared.Keys.Database.TokenPriceCalculationMethod.IndirectCalculation
                                                                    )
                                                            .SingleOrDefaultAsync(cancellationToken);
                if(tokenUSDPriceRecord == null)
                {
                    tokenUSDPriceRecord = new DAL.ORM.TokenPrice()
                    {
                        TokenId = item.TokenId,
                        ReferenceTokenId = Shared.Keys.Database.Token.UnitedStatesDollar,
                        PriceSourceId = Shared.Keys.Database.PriceSource.MultiSource,
                        TokenPriceCalculationMethodId = Shared.Keys.Database.TokenPriceCalculationMethod.IndirectCalculation
                    };
                    await dbContext.TokenPrices.AddAsync(tokenUSDPriceRecord, cancellationToken);
                    changesMade = true;
                }

                var stringUSDPrice = tokenUSDPrice.ToString();
                if (tokenUSDPriceRecord.Price != stringUSDPrice)
                {
                    tokenUSDPriceRecord.Price = stringUSDPrice;
                    tokenUSDPriceRecord.UpdateDate = DateTime.UtcNow;
                    changesMade = true;
                }
            }

            bool result = true;
            if (changesMade)
            {
                var rowsAffected = await dbContext.SaveChangesAsync(cancellationToken);
                result = rowsAffected > 0;
            }
            return result;
        }
    }
}
