using Microsoft.EntityFrameworkCore;
using PlanetCoreNative.Domain.BLL.Agents;

namespace PlanetCoreNative.Gateway.API.CodeBase
{
    internal static class BasicData
    {
        internal static DbContextOptions<PlanetCoreNative.DAL.ORM.PlanetCoreNativeDbContext>? DBOptions { get; set; }
        private static PlanetCoreNative.Domain.BLL.Agents.ManagerAgent ManagerAgent { get; set; }
        private static CancellationToken ApplicationStartedCancellationToken { get; set; }
        private static CancellationToken ApplicationStoppingCancellationToken { get; set; }
        private static Task managerAgentTask;
        internal static async Task InitializeAsync(CancellationToken applicationStartedCancellationToken, CancellationToken applicationStoppingCancellationToken, string planetCoreNativeDBConncetionString, bool startAgents)
        {
            DBOptions = new DbContextOptionsBuilder<DAL.ORM.PlanetCoreNativeDbContext>()
                .UseSqlServer(
                        planetCoreNativeDBConncetionString
                        , sqlServerOptions =>
                                sqlServerOptions.CommandTimeout((int)TimeSpan.FromMinutes(1).TotalSeconds)
                    )
                .Options;

            await ConfigureEnvironmentAsync();

            ApplicationStartedCancellationToken = applicationStartedCancellationToken;
            ApplicationStoppingCancellationToken = applicationStoppingCancellationToken;

            if (startAgents)
                await StartAgentAsync();
        }

        internal static async Task ConfigureEnvironmentAsync()
        {
            var settingsRequest = new PlanetCoreNative.Domain.Models.Database.Setting.Get.GetList.Request()
            {
                Ids = new List<Guid>()
                {
                    Shared.Keys.Database.Setting.NetworkEnvironment,
                    Shared.Keys.Database.Setting.ApplicationName,
                    Shared.Keys.Database.Setting.NetworkId,
                    Shared.Keys.Database.Setting.GatewayURL,
                    Shared.Keys.Database.Setting.DAppId
                },
                Skip = 0,
                Take = int.MaxValue
            };
            var settingsService = new PlanetCoreNative.Domain.BLL.Database.Setting.Service(DBOptions);
            var settingsResponse = await settingsService.GetListAsync(settingsRequest);
            var networkEnvironment = settingsResponse.Settings.Single(i => i.Id == Shared.Keys.Database.Setting.NetworkEnvironment).Value;
            var applicationName = settingsResponse.Settings.Single(i => i.Id == Shared.Keys.Database.Setting.ApplicationName).Value;
            var networkId = int.Parse(settingsResponse.Settings.Single(i => i.Id == Shared.Keys.Database.Setting.NetworkId).Value);
            var gatewayURL = settingsResponse.Settings.Single(i => i.Id == Shared.Keys.Database.Setting.GatewayURL).Value;
            var dAppId = settingsResponse.Settings.Single(i => i.Id == Shared.Keys.Database.Setting.DAppId).Value;
            await PlanetCoreNative.Shared.Settings.RadixGateway.ConfigureAsync(networkEnvironment, applicationName, networkId, gatewayURL, dAppId);
        }
        internal static async Task StartAgentAsync()
        {
            ManagerAgent = new PlanetCoreNative.Domain.BLL.Agents.ManagerAgent(DBOptions);
            ApplicationStartedCancellationToken.Register(async () =>
                await StartManagerAgentAsync()
            );
            ApplicationStoppingCancellationToken.Register(async () =>
                await WaitForManagerAgentTaskAsync()
            );
        }
        private static async Task StartManagerAgentAsync()
        {
            managerAgentTask = ManagerAgent.RunWorkersAsync(ApplicationStoppingCancellationToken);
            await Shared.CodeBase.Logger.LogInformationAsync("Manager agent started");
        }
        private static async Task WaitForManagerAgentTaskAsync()
        {
            await managerAgentTask;
            await Shared.CodeBase.Logger.LogInformationAsync("Manager agent stopped");
        }
    }
}
