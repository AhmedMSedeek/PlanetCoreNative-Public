using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Tests.CodeBase
{
    internal static class BasicData
    {
        internal static DbContextOptions<DAL.ORM.PlanetCoreNativeDbContext>? PlanetCoreNativeDBContextOptions { get; set; }
        internal static async Task InitializeAsync(DbContextOptions<DAL.ORM.PlanetCoreNativeDbContext> planetCoreNativeDBContextOptions)
        {
            PlanetCoreNativeDBContextOptions = planetCoreNativeDBContextOptions;
            await ConfigureEnvironmentAsync();
        }
        internal static async Task ConfigureEnvironmentAsync()
        {
            var settingsRequest = new Domain.Models.Database.Setting.Get.GetList.Request()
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
            var settingsService = new Domain.BLL.Database.Setting.Service(PlanetCoreNativeDBContextOptions);
            var settingsResponse = await settingsService.GetListAsync(settingsRequest);
            var networkEnvironment = settingsResponse.Settings.Single(i => i.Id == Shared.Keys.Database.Setting.NetworkEnvironment).Value;
            var applicationName = settingsResponse.Settings.Single(i => i.Id == Shared.Keys.Database.Setting.ApplicationName).Value;
            var networkId = int.Parse(settingsResponse.Settings.Single(i => i.Id == Shared.Keys.Database.Setting.NetworkId).Value);
            var gatewayURL = settingsResponse.Settings.Single(i => i.Id == Shared.Keys.Database.Setting.GatewayURL).Value;
            var dAppId = settingsResponse.Settings.Single(i => i.Id == Shared.Keys.Database.Setting.DAppId).Value;
            await PlanetCoreNative.Shared.Settings.RadixGateway.ConfigureAsync(networkEnvironment, applicationName, networkId, gatewayURL, dAppId);
        }
    }
}
