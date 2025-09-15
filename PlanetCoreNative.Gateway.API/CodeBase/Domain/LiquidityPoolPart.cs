using PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList;
using PlanetCoreNative.Shared.CodeBase.Extensions;

namespace PlanetCoreNative.Gateway.API.CodeBase.Domain
{
    internal static class LiquidityPoolPart
    {
        internal static async Task<PlanetCoreNative.Domain.Models.Database.LiquidityPoolPart.Get.Response?> GetAsync(List<Guid>? liquidityPoolsIds, List<Guid>? liquidityPoolPartTypesIds, int skip, int take, Models.BaseClasses.Response response)
        {
            var poolsPartsRequest = new PlanetCoreNative.Domain.Models.Database.LiquidityPoolPart.Get.Request()
            {
                LiquidityPoolsIds = liquidityPoolsIds,
                LiquidityPoolPartTypesIds = liquidityPoolPartTypesIds,
                Skip = skip,
                Take = take,
                OrderFields = null,
                Timestamp = DateTime.Now
            };
            var poolsPartsService = new PlanetCoreNative.Domain.BLL.Database.LiquidityPoolPart.Service(BasicData.DBOptions);
            var poolsPartsResponse = await poolsPartsService.GetAsync(poolsPartsRequest);
            if (poolsPartsResponse == null)
            {
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Pools Parts Response is NULL"
                });
                return null;
            }
            else if (!poolsPartsResponse.Success)
            {
                response.Errors.AddRange(await Helper.ConvertToAPIErrorsAsync(poolsPartsResponse.Errors));
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Pools Parts Response is not successfull"
                });
                return null;
            }
            return poolsPartsResponse;
        }
    }
}
