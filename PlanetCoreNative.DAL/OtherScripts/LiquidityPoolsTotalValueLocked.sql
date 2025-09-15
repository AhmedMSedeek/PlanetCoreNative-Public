SELECT
	--[LiquidityPool].[Name] AS [LiquidityPoolName],
	SUM(
		CONVERT(DECIMAL(38, 18), [LiquidityPoolPart].[Amount])
		* CONVERT(DECIMAL(38, 18), [TokenPrice].[Price])
	) AS [TotalValueLocked]
FROM
	[LiquidityPool]
	INNER JOIN [LiquidityPoolPart] ON [LiquidityPool].[Id] = [LiquiditypoolPart].[LiquidityPool_Id]
	INNER JOIN [LiquidityPoolPartType] ON [LiquidityPoolPart].[LiquidityPoolPartType_Id] = [LiquidityPoolPartType].[Id]
	INNER JOIN [Token] ON [LiquidityPoolPart].[Token_Id] = [Token].[Id]
	INNER JOIN [TokenPrice]
		ON
			[Token].[Id] = [TokenPrice].[Token_Id]
			AND [TokenPrice].[ReferenceToken_Id] ='322A6D21-80F6-42E4-ACBB-6D856AD18FB1' AND [TokenPrice].[TokenPriceCalculationMethod_Id] = '07D91A2F-6A56-443B-951B-C10EB56282A2'	-- Prices Averaging		-- XRD
			
			--AND [TokenPrice].[ReferenceToken_Id] ='42ECF2C1-7BF6-4481-8EA2-F94F63F8FEAE'		-- USD
WHERE
	[LiquidityPoolPartType].[Name] = N'Liquidity'
--GROUP BY
--	[LiquidityPool].[Name]
--ORDER BY
--	SUM(
--		CONVERT(DECIMAL(38, 18), [LiquidityPoolPart].[Amount])
--		* CONVERT(DECIMAL(38, 18), [TokenPrice].[Price])
--	) DESC
