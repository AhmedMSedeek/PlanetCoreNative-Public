namespace PlanetCoreNative.Gateway.API.CodeBase.Domain
{
    internal static class TokenPrice
    {
        internal static async Task<PlanetCoreNative.Domain.Models.Database.TokenPrice.Get.GetList.Response?> GetListAsync(List<Guid>? tokensIds, Guid referenceTokenId, int skip, int take, Models.BaseClasses.Response response)
        {
            var referenceTokensIds = new List<Guid>() { referenceTokenId };
            var tokensPricesResponse = await GetListAsync(tokensIds, referenceTokensIds, null, null, null, skip, take, response);
            return tokensPricesResponse;
        }
        internal static async Task<PlanetCoreNative.Domain.Models.Database.TokenPrice.Get.GetList.Response?> GetListAsync(List<Guid>? tokensIds, List<Guid>? referenceTokensIds, List<Guid>? priceSourcesIds, List<Guid?>? liquidityPoolsIds, List<Guid>? TokenPriceCalculationMethodsIds, int skip, int take, Models.BaseClasses.Response response)
        {
            var tokensPricesRequest = new PlanetCoreNative.Domain.Models.Database.TokenPrice.Get.GetList.Request()
            {
                TokensIds = tokensIds,
                ReferenceTokensIds = referenceTokensIds,
                PriceSourcesIds = priceSourcesIds,
                LiquidityPoolsIds = liquidityPoolsIds,
                TokenPriceCalculationMethodsIds = TokenPriceCalculationMethodsIds,
                Skip = skip,
                Take = take,
                OrderFields = null,
                Timestamp = DateTime.Now
            };
            var tokensPricesService = new PlanetCoreNative.Domain.BLL.Database.TokenPrice.Service(BasicData.DBOptions);
            var tokensPricesResponse = await tokensPricesService.GetListAsync(tokensPricesRequest);
            if (tokensPricesResponse == null)
            {
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Tokens Prices Response is NULL"
                });
                return null;
            }
            else if (!tokensPricesResponse.Success)
            {
                response.Errors.AddRange(await Helper.ConvertToAPIErrorsAsync(tokensPricesResponse.Errors));
                response.Errors.Add(new Models.BaseClasses.ErrorModel()
                {
                    Message = "Tokens Prices Response is not successfull"
                });
                return null;
            }
            return tokensPricesResponse;
        }
    }
}
