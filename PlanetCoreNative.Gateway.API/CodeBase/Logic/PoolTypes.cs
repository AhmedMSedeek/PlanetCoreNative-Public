using PlanetCoreNative.Shared.CodeBase.Extensions;

namespace PlanetCoreNative.Gateway.API.CodeBase.Logic
{
    internal static class PoolTypes
    {
        internal static async Task<Models.PoolTypes.Get.GetList.Response> GetListAsync(Models.PoolTypes.Get.GetList.Request request)
        {
            var response = new Models.PoolTypes.Get.GetList.Response();
            var LiquidityPoolTypesTask = CodeBase.Domain.LiquidityPoolType.GetListAsync(null, request.Skip, request.Take, response);

            var LiquidityPoolTypesResponse = await LiquidityPoolTypesTask;
            if (LiquidityPoolTypesResponse == null || !LiquidityPoolTypesResponse.Success)
                return response;

            var getListItems = new List<Models.PoolTypes.Get.PoolType>();
            foreach (var responseItem in LiquidityPoolTypesResponse.LiquidityPoolTypes)
            {
                var getListItem = new Models.PoolTypes.Get.PoolType();
                responseItem.CopyPropertiesTo(getListItem, MultiObjects.CopyPropertiesToPropertiesTypes.ValueTypesWithString);
                getListItems.Add(getListItem);
            }

            response.PoolTypes = getListItems;
            response.TotalItemsCount = LiquidityPoolTypesResponse.TotalItemsCount;
            response.Success = true;
            response.Timestamp = DateTime.Now;
            return response;
        }
    }
}
