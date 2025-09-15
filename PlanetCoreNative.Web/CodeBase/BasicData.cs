using Microsoft.EntityFrameworkCore;
using PlanetCoreNative.Shared.Settings;

namespace PlanetCoreNative.Web.CodeBase
{
    internal static class BasicData
    {
        internal static async Task InitializeAsync()
        {
            if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
            {
                // waiting for 30 seconds so the API is completely loaded
                await Task.Delay(30000);
            }
            await ConfigureEnvironmentAsync();
        }
        internal static async Task ConfigureEnvironmentAsync()
        {
            var ids = new List<Guid>()
                {
                    Shared.Keys.Database.Setting.NetworkEnvironment,
                    Shared.Keys.Database.Setting.ApplicationName,
                    Shared.Keys.Database.Setting.NetworkId,
                    Shared.Keys.Database.Setting.GatewayURL,
                    Shared.Keys.Database.Setting.DAppId
                };
            var settingsResponse = await CodeBase.GatewayData.Setting.GetListAsync(ids);
            var networkEnvironment = settingsResponse.Settings.Single(i => i.Id == Shared.Keys.Database.Setting.NetworkEnvironment).Value;
            var applicationName = settingsResponse.Settings.Single(i => i.Id == Shared.Keys.Database.Setting.ApplicationName).Value;
            var networkId = int.Parse(settingsResponse.Settings.Single(i => i.Id == Shared.Keys.Database.Setting.NetworkId).Value);
            var gatewayURL = settingsResponse.Settings.Single(i => i.Id == Shared.Keys.Database.Setting.GatewayURL).Value;
            var dAppId = settingsResponse.Settings.Single(i => i.Id == Shared.Keys.Database.Setting.DAppId).Value;

           


            await PlanetCoreNative.Shared.Settings.RadixGateway.ConfigureAsync(networkEnvironment, applicationName, networkId, gatewayURL, dAppId);
        }
    }
}
