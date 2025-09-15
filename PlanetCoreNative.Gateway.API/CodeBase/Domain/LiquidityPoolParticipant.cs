namespace PlanetCoreNative.Gateway.API.CodeBase.Domain
{
    internal static class LiquidityPoolParticipant
    {
        internal static async Task<PlanetCoreNative.Domain.Models.Database.LiquidityPoolParticipant.Get.GetList.Response?> GetListAsync(List<Guid>? liquidityPoolParticipantRolesIds, List<string> accountsAddresses, Models.BaseClasses.Response response)
        {
            var poolsResponse = await GetListAsync(null,null,liquidityPoolParticipantRolesIds, null, accountsAddresses, 0, int.MaxValue, response);
            return poolsResponse;
        }
        internal static async Task<PlanetCoreNative.Domain.Models.Database.LiquidityPoolParticipant.Get.GetList.Response?> GetListAsync(List<Guid>? ids, List<Guid>? liquidityPoolsIds, List<Guid>? liquidityPoolParticipantRolesIds, List<string>? badgesIds, List<string> accountsAddresses, int skip, int take, Models.BaseClasses.Response response)
        {
            var domainRequest = new PlanetCoreNative.Domain.Models.Database.LiquidityPoolParticipant.Get.GetList.Request()
            {
                Ids = ids,
                LiquidityPoolsIds = liquidityPoolsIds,
                LiquidityPoolParticipantRolesIds = liquidityPoolParticipantRolesIds,
                BadgesIds = badgesIds,
                AccountsAddresses = accountsAddresses,
                Skip = skip,
                Take = take,
                OrderFields = new List<PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField>()
                {
                    new PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField() { FieldName = "Id", OrderType = "ASC" }
                },
                Timestamp = DateTime.Now
            };
            var domainService = new PlanetCoreNative.Domain.BLL.Database.LiquidityPoolParticipant.Service(BasicData.DBOptions);
            var domainResponse = await domainService.GetListAsync(domainRequest);
            if (domainResponse == null)
            {
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Pools Response is NULL"
                });
                return null;
            }
            else if (!domainResponse.Success)
            {
                response.Errors.AddRange(await Helper.ConvertToAPIErrorsAsync(domainResponse.Errors));
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Pools Response is not successfull"
                });
                return null;
            }
            return domainResponse;
        }
    }
}
