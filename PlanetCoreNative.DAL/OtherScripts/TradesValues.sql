SELECT
	--[LiquidityPool].[Name],
	--[LiquidityPool].[LiquidityMiningTokenAddress],
	SUM(CONVERT(DECIMAL(38, 18), [Trade].[FromAmount]) * CASE WHEN [Trade].[FromToken_Id] = '322A6D21-80F6-42E4-ACBB-6D856AD18FB1' THEN 1 ELSE CONVERT(DECIMAL(38, 18), [TokenPriceInXRD].[Price]) END) AS [SumTradesXRD]
FROM
	[LiquidityPool]
	INNER JOIN [Trade] ON [LiquidityPool].[Id] = [Trade].[LiquidityPool_Id]
	LEFT OUTER JOIN [TokenPrice] AS [TokenPriceInXRD]
		ON
			(
				[Trade].[FromToken_Id] = '322A6D21-80F6-42E4-ACBB-6D856AD18FB1'		-- XRD
				AND 1 = 2
			)
			OR
			(
				[Trade].[FromToken_Id] = [TokenPriceInXRD].[Token_Id]
				AND [TokenPriceInXRD].[ReferenceToken_Id] = '322A6D21-80F6-42E4-ACBB-6D856AD18FB1'		-- XRD
				AND [TokenPriceInXRD].[TokenPriceCalculationMethod_Id] = '07D91A2F-6A56-443B-951B-C10EB56282A2'		-- Prices Averaging
			)
--WHERE
--	[LiquidityPool].[Name] = 'ASTRL_IDA V2'
--GROUP BY
--	[LiquidityPool].[Name],
--	[LiquidityPool].[LiquidityMiningTokenAddress]
--ORDER BY
--	CASE WHEN [LiquidityPool].[Name] = 'XRD_PLANET' THEN 1 ELSE 2 END,
--	SUM(CONVERT(DECIMAL(38, 18), [Trade].[FromAmount]) * CASE WHEN [Trade].[FromToken_Id] = '322A6D21-80F6-42E4-ACBB-6D856AD18FB1' THEN 1 ELSE CONVERT(DECIMAL(38, 18), [TokenPriceInXRD].[Price]) END) DESC
