namespace PlanetCoreNative.Gateway.API.CodeBase.Domain
{
    internal static class FeeRuleCollectionStrategy
    {
        internal static async Task<PlanetCoreNative.Domain.Models.Database.FeeRuleCollectionStrategy.Get.Response?> GetListAsync(List<Guid>? ids, int skip, int take, Models.BaseClasses.Response response)
        {
            var tokensRequest = new PlanetCoreNative.Domain.Models.Database.FeeRuleCollectionStrategy.Get.Request()
            {
                Ids = ids,
                Skip = skip,
                Take = take,
                OrderFields = new List<PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField>()
                {
                    new PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField() { FieldName = "Order", OrderType = "ASC" }
                },
                Timestamp = DateTime.Now
            };
            var FeeRuleCollectionStrategiesService = new PlanetCoreNative.Domain.BLL.Database.FeeRuleCollectionStrategy.Service(BasicData.DBOptions);
            var FeeRuleCollectionStrategiesResponse = await FeeRuleCollectionStrategiesService.GetAsync(tokensRequest);
            if (FeeRuleCollectionStrategiesResponse == null)
            {
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "FeeRuleCollectionStrategies Response is NULL"
                });
                return null;
            }
            else if (!FeeRuleCollectionStrategiesResponse.Success)
            {
                response.Errors.AddRange(await Helper.ConvertToAPIErrorsAsync(FeeRuleCollectionStrategiesResponse.Errors));
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Tokens Response is not successfull"
                });
                return null;
            }
            return FeeRuleCollectionStrategiesResponse;
        }
    }
}
