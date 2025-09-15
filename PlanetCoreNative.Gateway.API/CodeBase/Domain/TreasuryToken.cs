namespace PlanetCoreNative.Gateway.API.CodeBase.Domain
{
    internal static class TreasuryToken
    {
        internal static async Task<PlanetCoreNative.Domain.Models.Database.TreasuryToken.Get.GetList.Response?> GetListAsync(int skip, int take, Models.BaseClasses.Response response)
        {
            var treasuriesTokensRequest = new PlanetCoreNative.Domain.Models.Database.TreasuryToken.Get.GetList.Request()
            {
                Skip = skip,
                Take = take,
                OrderFields = new List<PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField>()
                {
                    new PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField() { FieldName = "Order", OrderType = "ASC" }
                },
                Timestamp = DateTime.Now
            };
            var treasuriesTokensService = new PlanetCoreNative.Domain.BLL.Database.TreasuryToken.Service(BasicData.DBOptions);
            var treasuriesResponse = await treasuriesTokensService.GetListAsync(treasuriesTokensRequest);
            if (treasuriesResponse == null)
            {
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Treasuries Tokens Response is NULL"
                });
                return null;
            }
            else if (!treasuriesResponse.Success)
            {
                response.Errors.AddRange(await Helper.ConvertToAPIErrorsAsync(treasuriesResponse.Errors));
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Treasuries Tokens Response is not successfull"
                });
                return null;
            }
            return treasuriesResponse;
        }
    }
}
