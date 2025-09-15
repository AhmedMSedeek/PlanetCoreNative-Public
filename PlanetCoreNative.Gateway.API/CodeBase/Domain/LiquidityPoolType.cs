namespace PlanetCoreNative.Gateway.API.CodeBase.Domain
{
    internal static class LiquidityPoolType
    {
        internal static async Task<PlanetCoreNative.Domain.Models.Database.LiquidityPoolType.Get.GetList.Response?> GetListAsync(List<Guid>? ids, int skip, int take, Models.BaseClasses.Response response)
        {
            var tokensRequest = new PlanetCoreNative.Domain.Models.Database.LiquidityPoolType.Get.GetList.Request()
            {
                Ids = ids,
                Skip = skip,
                Take = take,
                OrderFields = new List<PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField>()
                {
                    //new PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField() { FieldName = "Order", OrderType = "ASC" }
                    new PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField() { FieldName = "Name", OrderType = "DESC" }
                },
                Timestamp = DateTime.Now
            };
            var LiquidityPoolTypesService = new PlanetCoreNative.Domain.BLL.Database.LiquidityPoolType.Service(BasicData.DBOptions);
            var LiquidityPoolTypesResponse = await LiquidityPoolTypesService.GetListAsync(tokensRequest);
            if (LiquidityPoolTypesResponse == null)
            {
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "LiquidityPoolTypes Response is NULL"
                });
                return null;
            }
            else if (!LiquidityPoolTypesResponse.Success)
            {
                response.Errors.AddRange(await Helper.ConvertToAPIErrorsAsync(LiquidityPoolTypesResponse.Errors));
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Tokens Response is not successfull"
                });
                return null;
            }
            return LiquidityPoolTypesResponse;
        }
    }
}
