namespace PlanetCoreNative.Gateway.API.CodeBase.Domain
{
    internal static class Treasury
    {
        internal static async Task<PlanetCoreNative.Domain.Models.Database.Treasury.Get.GetList.Response?> GetListAsync(int skip, int take, Models.BaseClasses.Response response)
        {
            var treasuriesRequest = new PlanetCoreNative.Domain.Models.Database.Treasury.Get.GetList.Request()
            {
                Skip = skip,
                Take = take,
                OrderFields = new List<PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField>()
                {
                    new PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField() { FieldName = "Order", OrderType = "ASC" }
                },
                Timestamp = DateTime.Now
            };
            var treasuriesService = new PlanetCoreNative.Domain.BLL.Database.Treasury.Service(BasicData.DBOptions);
            var treasuriesResponse = await treasuriesService.GetListAsync(treasuriesRequest);
            if (treasuriesResponse == null)
            {
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Treasuries Response is NULL"
                });
                return null;
            }
            else if (!treasuriesResponse.Success)
            {
                response.Errors.AddRange(await Helper.ConvertToAPIErrorsAsync(treasuriesResponse.Errors));
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Treasuries Response is not successfull"
                });
                return null;
            }
            return treasuriesResponse;
        }
    }
}
