namespace PlanetCoreNative.Gateway.API.CodeBase.Domain
{
    internal static class PoolLiquidityType
    {
        internal static async Task<PlanetCoreNative.Domain.Models.Database.PoolLiquidityType.Get.Response?> GetListAsync(List<Guid>? ids, int skip, int take, Models.BaseClasses.Response response)
        {
            var tokensRequest = new PlanetCoreNative.Domain.Models.Database.PoolLiquidityType.Get.Request()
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
            var PoolLiquidityTypesService = new PlanetCoreNative.Domain.BLL.Database.PoolLiquidityType.Service(BasicData.DBOptions);
            var PoolLiquidityTypesResponse = await PoolLiquidityTypesService.GetAsync(tokensRequest);
            if (PoolLiquidityTypesResponse == null)
            {
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "PoolLiquidityTypes Response is NULL"
                });
                return null;
            }
            else if (!PoolLiquidityTypesResponse.Success)
            {
                response.Errors.AddRange(await Helper.ConvertToAPIErrorsAsync(PoolLiquidityTypesResponse.Errors));
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Tokens Response is not successfull"
                });
                return null;
            }
            return PoolLiquidityTypesResponse;
        }
    }
}
