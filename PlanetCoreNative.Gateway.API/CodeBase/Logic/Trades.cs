namespace PlanetCoreNative.Gateway.API.CodeBase.Logic
{
    internal static class Trades
    {
        internal static async Task<Models.Trades.Get.GetList.Response> GetListAsync(Models.Trades.Get.GetList.Request request)
        {
            var response = new Models.Trades.Get.GetList.Response();
            var tokensTask = CodeBase.Domain.Trade.GetListAsync(request.Ids, request.LiquidityPoolsIds, request.TokensIds, request.Skip, request.Take, response);

            var tokensResponse = await tokensTask;
            if (tokensResponse == null || !tokensResponse.Success)
                return response;

            var getListTrades = new List<Models.Trades.Get.GetList.Trade>();
            foreach (var responseToken in tokensResponse.Trades)
            {
                var getListTrade = await ConstructGetListTradeAsync(responseToken);
                getListTrades.Add(getListTrade);
            }

            response.Trades = getListTrades;
            response.TotalItemsCount = tokensResponse.TotalItemsCount;
            response.Success = true;
            response.Timestamp = DateTime.Now;
            return response;
        }
        private static async Task<Models.Trades.Get.GetList.Trade> ConstructGetListTradeAsync(PlanetCoreNative.Domain.Models.Database.Trade.Get.GetList.Trade trade)
        {
            var getListTrade = new Models.Trades.Get.GetList.Trade()
            {
                Id = trade.Id,
                LiquidityPoolId = trade.LiquidityPoolId,
                LiquidityPoolName = trade.LiquidityPoolName,
                LiquidityPoolComponentAddress = trade.LiquidityPoolComponentAddress,
                FromTokenId = trade.FromTokenId,
                FromTokenName = trade.FromTokenName,
                FromTokenSymbol = trade.FromTokenSymbol,
                FromTokenIconURL = trade.FromTokenIconURL,
                FromTokenResourceAddress = trade.FromTokenResourceAddress,
                FromAmount = trade.FromAmount,
                ToTokenId = trade.ToTokenId,
                ToTokenName = trade.ToTokenName,
                ToTokenSymbol = trade.ToTokenSymbol,
                ToTokenIconURL = trade.ToTokenIconURL,
                ToTokenResourceAddress = trade.ToTokenResourceAddress,
                ToAmount = trade.ToAmount,
                TransactionHash = trade.TransactionHash,
                Timestamp = trade.Timestamp
            };
            return getListTrade;
        }
    }
}
