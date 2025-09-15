using PlanetCoreNative.Shared.CodeBase.Extensions;

namespace PlanetCoreNative.Gateway.API.CodeBase.Logic
{
    internal static class FeeRuleTypes
    {
        internal static async Task<Models.FeeRuleTypes.Get.GetList.Response> GetListAsync(Models.FeeRuleTypes.Get.GetList.Request request)
        {
            var response = new Models.FeeRuleTypes.Get.GetList.Response();
            var feeRuleTypesTask = CodeBase.Domain.FeeRuleType.GetListAsync(null, request.Skip, request.Take, response);

            var feeRuleTypesResponse = await feeRuleTypesTask;
            if (feeRuleTypesResponse == null || !feeRuleTypesResponse.Success)
                return response;

            var getListItems = new List<Models.FeeRuleTypes.Get.FeeRuleType>();
            foreach (var responseItem in feeRuleTypesResponse.FeeRuleTypes)
            {
                var getListItem = new Models.FeeRuleTypes.Get.FeeRuleType();
                responseItem.CopyPropertiesTo(getListItem, MultiObjects.CopyPropertiesToPropertiesTypes.ValueTypesWithString);
                getListItems.Add(getListItem);
            }

            response.FeeRuleTypes = getListItems;
            response.TotalItemsCount = feeRuleTypesResponse.TotalItemsCount;
            response.Success = true;
            response.Timestamp = DateTime.Now;
            return response;
        }
    }
}
