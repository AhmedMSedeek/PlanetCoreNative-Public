namespace PlanetCoreNative.Gateway.API.CodeBase.Domain
{
    internal static class FeeRuleType
    {
        internal static async Task<PlanetCoreNative.Domain.Models.Database.FeeRuleType.Get.Response?> GetListAsync(List<Guid>? ids, int skip, int take, Models.BaseClasses.Response response)
        {
            var tokensRequest = new PlanetCoreNative.Domain.Models.Database.FeeRuleType.Get.Request()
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
            var feeRuleTypesService = new PlanetCoreNative.Domain.BLL.Database.FeeRuleType.Service(BasicData.DBOptions);
            var feeRuleTypesResponse = await feeRuleTypesService.GetAsync(tokensRequest);
            if (feeRuleTypesResponse == null)
            {
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "FeeRuleTypes Response is NULL"
                });
                return null;
            }
            else if (!feeRuleTypesResponse.Success)
            {
                response.Errors.AddRange(await Helper.ConvertToAPIErrorsAsync(feeRuleTypesResponse.Errors));
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Tokens Response is not successfull"
                });
                return null;
            }
            return feeRuleTypesResponse;
        }
    }
}
