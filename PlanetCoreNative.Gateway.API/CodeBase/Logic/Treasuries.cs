using Singulink.Numerics;

namespace PlanetCoreNative.Gateway.API.CodeBase.Logic
{
    internal static class Treasuries
    {
        internal static async Task<Models.Treasuries.Get.Response> GetAsync(Models.Treasuries.Get.Request request)
        {
            var tasks = new List<Task<bool>>();
            var response = new Models.Treasuries.Get.Response();
            List<Models.Treasuries.Get.Treasury> treasuries = null;
            var treasuriesTask = CodeBase.Domain.Treasury.GetListAsync(0, int.MaxValue, response);
            var treasuriesTokensTask = CodeBase.Domain.TreasuryToken.GetListAsync(0, int.MaxValue, response);
            var tokensInTreasuriesTask = CodeBase.Domain.Token.GetListAsync(null, null, true, 0, int.MaxValue, response);
            
            var dataFillTask = treasuriesTokensTask.ContinueWith(async previousTask =>
            {
                var previousTaskResponse = await previousTask;
                if (previousTaskResponse == null)
                    throw new Exception("Failed to retreive treasuries tokens");
                var tokensIds = previousTaskResponse.TreasuryTokens.Select(i => i.TokenId).ToList();

                var internalDataFillTask = Task.WhenAll(treasuriesTask, tokensInTreasuriesTask).ContinueWith(async previousTask =>
                {
                    var treasuriesResponse = await treasuriesTask;
                    if (treasuriesResponse == null)
                        throw new Exception("Failed to retreive treasuries");
                    var tokensInTreasuriesResponse = await tokensInTreasuriesTask;
                    if (tokensInTreasuriesResponse == null)
                        throw new Exception("Failed to retreive treasury tokens");

                    treasuries = await CodeBase.Logic.Treasuries.ConstructTreasuriesAsync(treasuriesResponse.Treasuries, previousTaskResponse.TreasuryTokens, tokensInTreasuriesResponse.Tokens);
                    return true;
                });
                await internalDataFillTask.Unwrap();
                return true;
            });
            tasks.Add(dataFillTask.Unwrap());

            await Task.WhenAll(tasks);
            if (tasks.Any(i => !i.IsCompletedSuccessfully))
                return response;

            response.Treasuries = treasuries;
            response.Success = true;
            response.Timestamp = DateTime.Now;
            return response;
        }
        private static async Task<List<Models.Treasuries.Get.Treasury>> ConstructTreasuriesAsync(List<PlanetCoreNative.Domain.Models.Database.Treasury.Get.GetList.Treasury> treasuries, List<PlanetCoreNative.Domain.Models.Database.TreasuryToken.Get.GetList.TreasuryToken> treasuriesTokens, List<PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Token> tokens)
        {
            var treasuriesItems = new List<Models.Treasuries.Get.Treasury>();
            foreach (var treasury in treasuries)
            {
                var treasuryTokens = treasuriesTokens.Where(i => i.TreasuryId == treasury.Id).ToList();
                var summary = await ConstructTreasuryAsync(treasury, treasuryTokens, tokens);
                treasuriesItems.Add(summary);
            }
            return treasuriesItems;
        }
        private static async Task<Models.Treasuries.Get.Treasury> ConstructTreasuryAsync(PlanetCoreNative.Domain.Models.Database.Treasury.Get.GetList.Treasury treasury, List<PlanetCoreNative.Domain.Models.Database.TreasuryToken.Get.GetList.TreasuryToken> treasuryTokens, List<PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Token> tokens)
        {
            var treasuryItem = new Models.Treasuries.Get.Treasury()
            {
                Id = treasury.Id,
                ComponentAddress = treasury.ComponentAddress,
                TreasuryTokens = new List<Models.Treasuries.Get.TreasuryToken>()
            };
            foreach (var treasuryToken in treasuryTokens)
            {
                var token = tokens.First(i => i.Id == treasuryToken.TokenId);
                var treasuryTokenItem = new Models.Treasuries.Get.TreasuryToken()
                {
                    Id = treasuryToken.Id,
                    TokenId = treasuryToken.TokenId,
                    TokenResourceAddress = token.ResourceAddress,
                    TokenName = token.Name,
                    TokenSymbol = token.Symbol,
                    TokenIconURL = token.IconURL,
                    Amount = treasuryToken.Amount
                };
                treasuryItem.TreasuryTokens.Add(treasuryTokenItem);
            }
            return treasuryItem;
        }
        internal static async Task<List<Models.Treasuries.Get.TreasurySummary>> ConstructTreasuriesSummariesAsync(List<PlanetCoreNative.Domain.Models.Database.Treasury.Get.GetList.Treasury> treasuries, List<PlanetCoreNative.Domain.Models.Database.TreasuryToken.Get.GetList.TreasuryToken> treasuriesTokens, List<PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Token> tokens, List<PlanetCoreNative.Domain.Models.Database.TokenPrice.Get.GetList.TokenPrice> tokensprices)
        {
            var summaries = new List<Models.Treasuries.Get.TreasurySummary>();
            foreach (var treasury in treasuries)
            {
                var treasuryTokens = treasuriesTokens.Where(i => i.TreasuryId == treasury.Id).ToList();
                var summary = await ConstructTreasurySummaryAsync(treasury, treasuryTokens, tokens, tokensprices);
                summaries.Add(summary);
            }
            return summaries;
        }
        private static async Task<Models.Treasuries.Get.TreasurySummary> ConstructTreasurySummaryAsync(PlanetCoreNative.Domain.Models.Database.Treasury.Get.GetList.Treasury treasury, List<PlanetCoreNative.Domain.Models.Database.TreasuryToken.Get.GetList.TreasuryToken> treasuryTokens, List<PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Token> tokens, List<PlanetCoreNative.Domain.Models.Database.TokenPrice.Get.GetList.TokenPrice> tokensprices)
        {
            var summary = new Models.Treasuries.Get.TreasurySummary()
            {
                Id = treasury.Id,
                ComponentAddress = treasury.ComponentAddress,
                SummaryItems = new List<Models.Treasuries.Get.TreasuryChartSummaryItem>()
            };
            var valuesMap = new Dictionary<Guid, BigDecimal>();
            BigDecimal totalValue = 0;
            foreach (var treasuryToken in treasuryTokens)
            {
                var tokenPrice = tokensprices.Find(i => i.TokenId == treasuryToken.TokenId);
                BigDecimal tokenValue;
                if (tokenPrice == null)
                    tokenValue = 0;
                else
                    tokenValue = BigDecimal.Parse(treasuryToken.Amount) * BigDecimal.Parse(tokenPrice.Price);
                valuesMap.Add(treasuryToken.TokenId, tokenValue);
                totalValue += tokenValue;
            }

            // order values, take top 4, and add node "Other"
            var orderedItems = valuesMap.OrderByDescending(i => i.Value).ToList();
            int topItemsCount;
            if (orderedItems.Count() >= 4)
                topItemsCount = 4;
            else
                topItemsCount = orderedItems.Count();
            decimal totalPercentages = 0;
            for (int i = 0; i < topItemsCount; i++)
            {
                var summaryItem = new Models.Treasuries.Get.TreasuryChartSummaryItem();
                var token = tokens.Find(item => item.Id == orderedItems[i].Key);
                if (token != null)
                    summaryItem.Label = string.Format("{0} ({1})", token.Name, token.Symbol);
                var holdingsPercentage = orderedItems[i].Value / totalValue * 100;
                holdingsPercentage = BigDecimal.Truncate(holdingsPercentage * (decimal)Math.Pow(10, 2)) / (decimal)Math.Pow(10, 2);
                summaryItem.Value = (decimal)holdingsPercentage;
                summary.SummaryItems.Add(summaryItem);
                totalPercentages += summaryItem.Value;
            }
            if (orderedItems.Count() > topItemsCount)
            {
                var summaryItem = new Models.Treasuries.Get.TreasuryChartSummaryItem();
                summaryItem.Label = "Other";
                summaryItem.Value = 100 - totalPercentages;
                summary.SummaryItems.Add(summaryItem);
            }
            return summary;
        }
    }
}
