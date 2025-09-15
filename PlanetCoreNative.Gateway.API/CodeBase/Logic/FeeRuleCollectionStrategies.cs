using PlanetCoreNative.Shared.CodeBase.Extensions;

namespace PlanetCoreNative.Gateway.API.CodeBase.Logic
{
    internal static class FeeRuleCollectionStrategies
    {
        internal static async Task<Models.FeeRuleCollectionStrategies.Get.GetList.Response> GetListAsync(Models.FeeRuleCollectionStrategies.Get.GetList.Request request)
        {
            var ids = new List<Guid>()
            {
                Shared.Keys.Database.FeeRuleCollectionStrategy.AddToLiquidity,
                Shared.Keys.Database.FeeRuleCollectionStrategy.AddToWithdrawableProfits,
            };
            if (request.PoolLiquidityTypeId == Shared.Keys.Database.PoolLiquidityType.Private)
                ids.Add(Shared.Keys.Database.FeeRuleCollectionStrategy.AddToPoolManagerFees);
            var response = new Models.FeeRuleCollectionStrategies.Get.GetList.Response();
            var FeeRuleCollectionStrategiesTask = CodeBase.Domain.FeeRuleCollectionStrategy.GetListAsync(ids, request.Skip, request.Take, response);

            var FeeRuleCollectionStrategiesResponse = await FeeRuleCollectionStrategiesTask;
            if (FeeRuleCollectionStrategiesResponse == null || !FeeRuleCollectionStrategiesResponse.Success)
                return response;

            var getListItems = new List<Models.FeeRuleCollectionStrategies.Get.FeeRuleCollectionStrategy>();
            foreach (var responseItem in FeeRuleCollectionStrategiesResponse.FeeRuleCollectionStrategies)
            {
                var getListItem = new Models.FeeRuleCollectionStrategies.Get.FeeRuleCollectionStrategy();
                responseItem.CopyPropertiesTo(getListItem, MultiObjects.CopyPropertiesToPropertiesTypes.ValueTypesWithString);
                getListItems.Add(getListItem);
            }

            response.FeeRuleCollectionStrategies = getListItems;
            response.TotalItemsCount = FeeRuleCollectionStrategiesResponse.TotalItemsCount;
            response.Success = true;
            response.Timestamp = DateTime.Now;
            return response;
        }
    }
}
