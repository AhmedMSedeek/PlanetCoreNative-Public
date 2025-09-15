using PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList;

namespace PlanetCoreNative.Gateway.API.CodeBase.Domain
{
    internal static class PoolRule
    {
        internal static async Task<PlanetCoreNative.Domain.Models.Database.PoolRule.Get.Response?> GetAsync(List<Guid>? liquidityPoolsIds, int skip, int take, Models.BaseClasses.Response response)
        {
            var poolsRulesRequest = new PlanetCoreNative.Domain.Models.Database.PoolRule.Get.Request()
            {
                LiquidityPoolsIds = liquidityPoolsIds,
                Skip = skip,
                Take = take,
                OrderFields = null,
                Timestamp = DateTime.Now
            };
            var poolsRulesService = new PlanetCoreNative.Domain.BLL.Database.PoolRule.Service(BasicData.DBOptions);
            var poolsRulesResponse = await poolsRulesService.GetAsync(poolsRulesRequest);
            if (poolsRulesResponse == null)
            {
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Pools Rules Response is NULL"
                });
                return null;
            }
            else if (!poolsRulesResponse.Success)
            {
                response.Errors.AddRange(await Helper.ConvertToAPIErrorsAsync(poolsRulesResponse.Errors));
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Pools Rules Response is not successfull"
                });
                return null;
            }
            return poolsRulesResponse;
        }
    }
}
