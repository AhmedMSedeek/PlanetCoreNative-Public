namespace PlanetCoreNative.Gateway.API.CodeBase.Domain
{
    internal static class Setting
    {
        internal static async Task<PlanetCoreNative.Domain.Models.Database.Setting.Get.GetList.Response?> GetListAsync(List<Guid>? ids, int skip, int take, Models.BaseClasses.Response response)
        {
            var settingsRequest = new PlanetCoreNative.Domain.Models.Database.Setting.Get.GetList.Request()
            {
                Ids = ids,
                Skip = skip,
                Take = take,
                OrderFields = null,
                Timestamp = DateTime.Now
            };
            var settingsService = new PlanetCoreNative.Domain.BLL.Database.Setting.Service(BasicData.DBOptions);
            var settingsResponse = await settingsService.GetListAsync(settingsRequest);
            if (settingsResponse == null)
            {
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Settings Response is NULL"
                });
                return null;
            }
            else if (!settingsResponse.Success)
            {
                response.Errors.AddRange(await Helper.ConvertToAPIErrorsAsync(settingsResponse.Errors));
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Settings Response is not successfull"
                });
                return null;
            }
            return settingsResponse;
        }
    }
}
