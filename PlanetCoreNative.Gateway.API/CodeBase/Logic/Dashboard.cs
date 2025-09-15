using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.API.CodeBase.Logic
{
    internal static class Dashboard
    {
        internal static async Task<Models.Dashboard.Get.Response> GetAsync(Models.Dashboard.Get.Request request)
        {
            var tasks = new List<Task<bool>>();
            var response = new Models.Dashboard.Get.Response();
            var dashboard = new Models.Dashboard.Get.Dashboard();
            var poolsCountTask = CodeBase.Domain.LiquidityPool.GetCountAsync(response);
            var tokensCountTask = CodeBase.Domain.Token.GetCountAsync(response);
            var totalValueLockedTask = CodeBase.Domain.LiquidityPool.GetTotalValueLockedAsync(response);

            var treasuriesTask = CodeBase.Domain.Treasury.GetListAsync(0, int.MaxValue, response);
            var treasuriesTokensTask = CodeBase.Domain.TreasuryToken.GetListAsync(0, int.MaxValue, response);
            var tokensInTreasuriesTask = CodeBase.Domain.Token.GetListAsync(null, null, true, 0, int.MaxValue, response);

            var dataFillTask = poolsCountTask.ContinueWith(async previousTask =>
            {
                var previousTaskResponse = await previousTask;
                if (previousTaskResponse == null)
                    throw new Exception("Failed to fill Liquidity Pools Count");
                dashboard.LiquidityPoolsCount = previousTaskResponse.LiquidityPoolsCount;
                return true;
            });
            tasks.Add(dataFillTask.Unwrap());

            dataFillTask = tokensCountTask.ContinueWith(async previousTask =>
            {
                var previousTaskResponse = await previousTask;
                if (previousTaskResponse == null)
                    throw new Exception("Failed to fill Liquidity Tokens Count");
                dashboard.LiquidityTokensCount = previousTaskResponse.TokensCount;
                return true;
            });
            tasks.Add(dataFillTask.Unwrap());
            dataFillTask = totalValueLockedTask.ContinueWith(async previousTask =>
            {
                var previousTaskResponse = await previousTask;
                if (previousTaskResponse == null)
                    throw new Exception("Failed to fill Total Valeu Locked");
                dashboard.TotalValueLockedUSD = previousTaskResponse.TotalValueLockedUSD;
                dashboard.TotalValueLockedXRD = previousTaskResponse.TotalValueLockedXRD;
                return true;
            });
            tasks.Add(dataFillTask.Unwrap());

            dataFillTask = treasuriesTokensTask.ContinueWith(async previousTask =>
            {
                var previousTaskResponse = await previousTask;
                if (previousTaskResponse == null)
                    throw new Exception("Failed to retreive treasuries tokens");
                var tokensIds = previousTaskResponse.TreasuryTokens.Select(i => i.TokenId).ToList();
                var tokensPricesTask = Domain.TokenPrice.GetListAsync(tokensIds, Shared.Keys.Database.Token.UnitedStatesDollar, 0, int.MaxValue, response);

                var internalDataFillTask = Task.WhenAll(treasuriesTask, tokensInTreasuriesTask, tokensPricesTask).ContinueWith(async previousTask =>
                {
                    var treasuriesResponse = await treasuriesTask;
                    if (treasuriesResponse == null)
                        throw new Exception("Failed to retreive treasuries");
                    var tokensInTreasuriesResponse = await tokensInTreasuriesTask;
                    if (tokensInTreasuriesResponse == null)
                        throw new Exception("Failed to retreive treasury tokens");
                    var tokensPricesResponse = await tokensPricesTask;
                    if (tokensPricesResponse == null)
                        throw new Exception("Failed to retreive tokens prices");

                    dashboard.TreasuriesSummaries = await CodeBase.Logic.Treasuries.ConstructTreasuriesSummariesAsync(treasuriesResponse.Treasuries, previousTaskResponse.TreasuryTokens, tokensInTreasuriesResponse.Tokens, tokensPricesResponse.TokensPrices);
                    return true;
                });
                await internalDataFillTask.Unwrap();
                return true;
            });
            tasks.Add(dataFillTask.Unwrap());

            // Add dummy trending tokens until it's implemented
            dashboard.TrendingTokens = new List<Models.Tokens.Get.TokenSummary>()
            {
                new Models.Tokens.Get.TokenSummary() { Id = Guid.NewGuid(), Name = "Dummy Name", Symbol = "Dummy Symbol", ResourceAddress = "Dummy Address", IconURL = "Dummy Icon URL" },
                new Models.Tokens.Get.TokenSummary() { Id = Guid.NewGuid(), Name = "Dummy Name", Symbol = "Dummy Symbol", ResourceAddress = "Dummy Address", IconURL = "Dummy Icon URL" },
                new Models.Tokens.Get.TokenSummary() { Id = Guid.NewGuid(), Name = "Dummy Name", Symbol = "Dummy Symbol", ResourceAddress = "Dummy Address", IconURL = "Dummy Icon URL" },
                new Models.Tokens.Get.TokenSummary() { Id = Guid.NewGuid(), Name = "Dummy Name", Symbol = "Dummy Symbol", ResourceAddress = "Dummy Address", IconURL = "Dummy Icon URL" }
            };

            // Add dummy proposals until it's implemented
            dashboard.Proposals = new List<Models.Proposals.Get.ProposalSummary>()
            {
                new Models.Proposals.Get.ProposalSummary()
                {
                    Id = Guid.NewGuid(), Name = "Dummy Proposal #1",
                    TotalNumberOfVotes = 100, TotalVotesPercentages = 50,
                    Options = new List<Models.Proposals.Get.ProposalSummaryOption>()
                    { 
                        new Models.Proposals.Get.ProposalSummaryOption() { Id = Guid.NewGuid(), Name = "Yes", VotesPercentage = 20 },
                        new Models.Proposals.Get.ProposalSummaryOption() { Id = Guid.NewGuid(), Name = "No", VotesPercentage = 30 }
                    } 
                },
                new Models.Proposals.Get.ProposalSummary()
                {
                    Id = Guid.NewGuid(), Name = "Dummy Proposal #2",
                    TotalNumberOfVotes = 150, TotalVotesPercentages = 50,
                    Options = new List<Models.Proposals.Get.ProposalSummaryOption>()
                    {
                        new Models.Proposals.Get.ProposalSummaryOption() { Id = Guid.NewGuid(), Name = "Yes", VotesPercentage = 30 },
                        new Models.Proposals.Get.ProposalSummaryOption() { Id = Guid.NewGuid(), Name = "No", VotesPercentage = 20 }
                    }
                },
                new Models.Proposals.Get.ProposalSummary()
                {
                    Id = Guid.NewGuid(), Name = "Dummy Proposal #3",
                    TotalNumberOfVotes = 200, TotalVotesPercentages = 90,
                    Options = new List<Models.Proposals.Get.ProposalSummaryOption>()
                    {
                        new Models.Proposals.Get.ProposalSummaryOption() { Id = Guid.NewGuid(), Name = "Option #1", VotesPercentage = 20 },
                        new Models.Proposals.Get.ProposalSummaryOption() { Id = Guid.NewGuid(), Name = "Option #2", VotesPercentage = 30 },
                        new Models.Proposals.Get.ProposalSummaryOption() { Id = Guid.NewGuid(), Name = "Option #3", VotesPercentage = 40 }
                    }
                }
            };

            await Task.WhenAll(tasks);
            if(tasks.Any(i => !i.IsCompletedSuccessfully))
                return response;

            response.Dashboard = dashboard;
            response.Success = true;
            response.Timestamp = DateTime.Now;
            return response;
        }
    }
}
