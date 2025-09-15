namespace PlanetCoreNative.Gateway.API.CodeBase.Domain
{
    internal static class Token
    {
        internal static async Task<PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Response?> GetListAsync(List<Guid>? ids, bool? hasLiquidity, int skip, int take, Models.BaseClasses.Response response)
        {
            var tokensResponse = await GetListAsync(ids, null, hasLiquidity, null, skip, take, response);
            return tokensResponse;
        }
        internal static async Task<PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Response?> GetListAsync(List<Guid>? ids, bool? hasLiquidity, bool? existsInATreasury, int skip, int take, Models.BaseClasses.Response response)
        {
            var tokensResponse = await GetListAsync(null, null, hasLiquidity, existsInATreasury, skip, take, response);
            return tokensResponse;
        }
        internal static async Task<PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Response?> GetListAsync(List<Guid>? liquidityPoolsIds, bool? hasLiquidity, Models.BaseClasses.Response response)
        {
            var tokensResponse = await GetListAsync(null, liquidityPoolsIds, hasLiquidity, null, 0, int.MaxValue, response);
            return tokensResponse;
        }
        internal static async Task<PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Response?> GetListAsync(List<Guid>? ids, List<Guid>? liquidityPoolsIds, bool? hasLiquidity, bool? existsInATreasury, int skip, int take, Models.BaseClasses.Response response)
        {
            var tokensRequest = new PlanetCoreNative.Domain.Models.Database.Token.Get.GetList.Request()
            {
                Ids = ids,
                LiquidityPoolsIds = liquidityPoolsIds,
                HasLiquidity = hasLiquidity,
                ExistsInATreasury = existsInATreasury,
                Skip = skip,
                Take = take,
                OrderFields = new List<PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField>()
                {
                    new PlanetCoreNative.Domain.Models.BaseClasses.Get.GetList.OrderField() { FieldName = "Order", OrderType = "ASC" }
                },
                Timestamp = DateTime.Now
            };
            var tokensService = new PlanetCoreNative.Domain.BLL.Database.Token.Service(BasicData.DBOptions);
            var tokensResponse = await tokensService.GetListAsync(tokensRequest);
            if (tokensResponse == null)
            {
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Tokens Response is NULL"
                });
                return null;
            }
            else if (!tokensResponse.Success)
            {
                response.Errors.AddRange(await Helper.ConvertToAPIErrorsAsync(tokensResponse.Errors));
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Tokens Response is not successfull"
                });
                return null;
            }
            return tokensResponse;
        }
        internal static async Task<PlanetCoreNative.Domain.Models.Database.Token.Get.GetCount.Response?> GetCountAsync(Models.BaseClasses.Response response)
        {
            var tokensCountRequest = new PlanetCoreNative.Domain.Models.Database.Token.Get.GetCount.Request()
            {
                Timestamp = DateTime.Now
            };
            var tokensService = new PlanetCoreNative.Domain.BLL.Database.Token.Service(BasicData.DBOptions);
            var tokensResponse = await tokensService.GetCountAsync(tokensCountRequest);
            if (tokensResponse == null)
            {
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Tokens Count Response is NULL"
                });
                return null;
            }
            else if (!tokensResponse.Success)
            {
                response.Errors.AddRange(await Helper.ConvertToAPIErrorsAsync(tokensResponse.Errors));
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Tokens Count Response is not successfull"
                });
                return null;
            }
            return tokensResponse;
        }
    }
}
