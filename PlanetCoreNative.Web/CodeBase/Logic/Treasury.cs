using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace PlanetCoreNative.Web.CodeBase.Logic
{
    public static class Treasury
    {
        internal static async Task FillIndexModelDataAsync(HttpContext context, Models.Treasury.Index.Model model, ModelStateDictionary modelState)
        {
            var tasks = new List<Task<bool>>();
            var treasuriesTask = GatewayData.Treasury.GetAsync(context, modelState);
            var treasuriesTokensTask = GatewayData.TreasuryToken.GetAsync(context, modelState);
            var tokensTask = GatewayData.Token.GetExistsInATreasuryAsync(context, modelState);
            var dataFillTask = treasuriesTask.ContinueWith(async previousTask =>
            {
                var response = await previousTask;
                if (response == null)
                    return false;
                model.Treasuries = response.Treasuries;
                return true;
            });
            tasks.Add(dataFillTask.Unwrap());
            dataFillTask = treasuriesTokensTask.ContinueWith(async previousTask =>
            {
                var response = await previousTask;
                if (response == null)
                    return false;
                model.TreasuriesTokens = response.TreasuryTokens;
                return true;
            });
            tasks.Add(dataFillTask.Unwrap());
            dataFillTask = tokensTask.ContinueWith(async previousTask =>
            {
                var response = await previousTask;
                if (response == null)
                    return false;
                model.Tokens = response.Tokens;
                return true;
            });
            tasks.Add(dataFillTask.Unwrap());
            await Task.WhenAll(tasks);
        }
    }
}
