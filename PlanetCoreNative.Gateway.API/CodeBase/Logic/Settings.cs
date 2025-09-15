using PlanetCoreNative.Shared.CodeBase.Extensions;

namespace PlanetCoreNative.Gateway.API.CodeBase.Logic
{
    internal static class Settings
    {
        internal static async Task<Models.Settings.Get.GetUISettings.Response> GetUISettingsAsync(Models.Settings.Get.GetUISettings.Request request)
        {
            var response = new Models.Settings.Get.GetUISettings.Response();

            var uiSettingsIds = new List<Guid>()
                {
                    Shared.Keys.Database.Setting.ApplicationName,
                    Shared.Keys.Database.Setting.NetworkId,
                    Shared.Keys.Database.Setting.GatewayURL,
                    Shared.Keys.Database.Setting.DAppId
                };
            var settingsTask = CodeBase.Domain.Setting.GetListAsync(uiSettingsIds,0, int.MaxValue, response);
            var lastPackageTask = CodeBase.Domain.Package.GetListAsync(null, 0, 1, null, new List<PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField>() { new PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField() { FieldName = "Order", OrderType = "DESC" } }, response);

            var settingsResponse = await settingsTask;
            if (settingsResponse == null || !settingsResponse.Success)
                return response;
            var settings = new List<Models.Settings.Get.Setting>();
            foreach (var responseSetting in settingsResponse.Settings)
            {
                var setting = new Models.Settings.Get.Setting();
                responseSetting.CopyPropertiesTo(setting, MultiObjects.CopyPropertiesToPropertiesTypes.ValueTypesWithString);
                settings.Add(setting);
            }
            var lastPackageResponse = await lastPackageTask;
            if (lastPackageResponse == null || !lastPackageResponse.Success)
                return response;
            if(lastPackageResponse.Packages != null && lastPackageResponse.Packages.Any())
            {
                var lastPackage = lastPackageResponse.Packages.First();
                settings.Add(new Models.Settings.Get.Setting()
                {
                    Id = Shared.Keys.API.Setting.ApplicationVersion.Id,
                    Name = Shared.Keys.API.Setting.ApplicationVersion.Name,
                    Value = lastPackage.Version
                });
            }

            response.Settings = settings;
            response.TotalItemsCount = settingsResponse.TotalItemsCount;
            response.Success = true;
            response.Timestamp = DateTime.Now;

            return response;
        }
    }
}
