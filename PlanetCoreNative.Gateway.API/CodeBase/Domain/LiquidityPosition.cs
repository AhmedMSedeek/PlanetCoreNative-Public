namespace PlanetCoreNative.Gateway.API.CodeBase.Domain
{
    internal static class LiquidityPosition
    {
        internal static async Task<PlanetCoreNative.Domain.Models.Database.LiquidityPosition.Get.Response?> GetListAsync(List<Guid>? ids, int skip, int take, List<string>? liquidityProvidersAddresses, List<Guid>? liquidityPoolsIds, Models.BaseClasses.Response response)
        {
            var poolsRequest = new PlanetCoreNative.Domain.Models.Database.LiquidityPosition.Get.Request()
            {
                Ids = ids,
                Skip = skip,
                Take = take,
                LiquidityPoolsIds = liquidityPoolsIds,
                LiquidityProvidersAddresses = liquidityProvidersAddresses,
                OrderFields = new List<PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField>()
                {
                    new PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField() { FieldName = "Order", OrderType = "ASC" }
                },
                Timestamp = DateTime.Now
            };
            var positionsService = new PlanetCoreNative.Domain.BLL.Database.LiquidityPosition.Service(BasicData.DBOptions);
            var positionsResponse = await positionsService.GetListAsync(poolsRequest);
            if (positionsResponse == null)
            {
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Positions Response is NULL"
                });
                return null;
            }
            else if (!positionsResponse.Success)
            {
                response.Errors.AddRange(await Helper.ConvertToAPIErrorsAsync(positionsResponse.Errors));
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Positions Response is not successfull"
                });
                return null;
            }
            return positionsResponse;
        }
    }
}
