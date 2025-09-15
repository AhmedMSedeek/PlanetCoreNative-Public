using Microsoft.AspNetCore.Mvc.ModelBinding;
using PlanetCoreNative.Domain.Models.Database.Setting.Get.GetList;

namespace PlanetCoreNative.Web.CodeBase.GatewayData
{
    internal static class Setting
    {
        internal static async Task<Response?> GetListAsync(List<Guid>? ids)
        {
            var apiRequest = new Domain.Models.Database.Setting.Get.GetList.Request()
            {
                Skip = 0,
                Take = int.MaxValue,
                Ids = ids
            };
            var apiResponse = await CodeBase.RESTAPIClient.SendAPIRequestAsync<Response>(Shared.Keys.API.Setting.Controller, Shared.Keys.API.Setting.Actions.GetList, apiRequest);
            return apiResponse;
        }
    }
}
