using PlanetCoreNative.Shared.CodeBase.Extensions;

namespace PlanetCoreNative.Gateway.API.CodeBase.Logic
{
    internal static class LiquidityTypes
    {
        internal static async Task<Models.LiquidityTypes.Get.GetList.Response> GetListAsync(Models.LiquidityTypes.Get.GetList.Request request)
        {
            var response = new Models.LiquidityTypes.Get.GetList.Response();
            var PoolLiquidityTypesTask = CodeBase.Domain.PoolLiquidityType.GetListAsync(null, request.Skip, request.Take, response);

            var PoolLiquidityTypesResponse = await PoolLiquidityTypesTask;
            if (PoolLiquidityTypesResponse == null || !PoolLiquidityTypesResponse.Success)
                return response;

            var getListItems = new List<Models.LiquidityTypes.Get.LiquidityType>();
            foreach (var responseItem in PoolLiquidityTypesResponse.PoolLiquidityTypes)
            {
                var getListItem = new Models.LiquidityTypes.Get.LiquidityType();
                responseItem.CopyPropertiesTo(getListItem, MultiObjects.CopyPropertiesToPropertiesTypes.ValueTypesWithString);
                getListItems.Add(getListItem);
            }

            response.LiquidityTypes = getListItems;
            response.TotalItemsCount = PoolLiquidityTypesResponse.TotalItemsCount;
            response.Success = true;
            response.Timestamp = DateTime.Now;
            return response;
        }
    }
}
