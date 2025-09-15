namespace PlanetCoreNative.Gateway.API.CodeBase.Domain
{
    public static class Trade
    {
        internal static async Task<PlanetCoreNative.Domain.Models.Database.Trade.Get.GetList.Response?> GetListAsync(List<Guid>? ids, List<Guid>? liquidityPoolsIds, List<Guid>? tokensIds, int skip, int take, Models.BaseClasses.Response response)
        {
            var tradesRequest = new PlanetCoreNative.Domain.Models.Database.Trade.Get.GetList.Request()
            {
                Ids = ids,
                LiquidityPoolsIds = liquidityPoolsIds,
                TokensIds = tokensIds,
                Skip = skip,
                Take = take,
                OrderFields = new List<PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField>()
                {
                    new PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField() { FieldName = "Timestamp", OrderType = "DESC" }
                },
                Timestamp = DateTime.Now
            };
            var tradesService = new PlanetCoreNative.Domain.BLL.Database.Trade.Service(BasicData.DBOptions);
            var tradesResponse = await tradesService.GetListAsync(tradesRequest);
            if (tradesResponse == null)
            {
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Trades Response is NULL"
                });
                return null;
            }
            else if (!tradesResponse.Success)
            {
                response.Errors.AddRange(await Helper.ConvertToAPIErrorsAsync(tradesResponse.Errors));
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Trades Response is not successfull"
                });
                return null;
            }
            return tradesResponse;
        }
    }
}
