SELECT
	[LiquidityPool].[Name] AS [LiquidityPoolName],
	[FromToken].[Symbol] AS [FromTokenSymbol],
	[Trade].[FromAmount],
	[ToToken].[Symbol] AS [ToTokenSymbol],
	[Trade].[ToAmount],
	[Trade].[Transaction_Id],
	[Trade].[TransactionTradeNumber],
	[Trade].[TimeStamp]
FROM
	[LiquidityPool]
	INNER JOIN [Trade] ON [LiquidityPool].[Id] = [Trade].[LiquidityPool_Id]
	INNER JOIN [Token] AS [FromToken] ON [Trade].[FromToken_Id] = [FromToken].[Id]
	INNER JOIN [Token] AS [ToToken] ON [Trade].[ToToken_Id] = [ToToken].[Id]
ORDER BY
	[Trade].[TimeStamp],
	[Trade].[Transaction_Id],
	[TransactionTradeNumber]
OFFSET 9000 ROWS 
--FETCH NEXT 1000 ROWS ONLY
