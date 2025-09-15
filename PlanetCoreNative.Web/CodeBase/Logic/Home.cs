using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace PlanetCoreNative.Web.CodeBase.Logic
{
    internal static class Home
    {
        internal static async Task FillIndexModelDataAsync(HttpContext context, Models.Home.Index.Model model, ModelStateDictionary modelState)
        {
            var tasks = new List<Task<bool>>();
            var dashboardTask = GatewayData.Dashboard.GetAsync(context, modelState);
            var dataFillTask = dashboardTask.ContinueWith(async previousTask =>
            {
                var response = await previousTask;
                if (response == null)
                    return false;
                model.Dashboard = response.Dashboard;
                return true;
            });
            tasks.Add(dataFillTask.Unwrap());
            await Task.WhenAll(tasks);
        }
    }
}
