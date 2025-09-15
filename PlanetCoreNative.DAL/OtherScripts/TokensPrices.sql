SELECT DISTINCT
	[Token].[Symbol] AS [TokenSymbol],
	[ReferenceToken].[Symbol] AS [ReferenceTokenSymbol],
	[PriceSource].[Name] AS [PriceSourceName],
	[TokenPriceCalculationMethod].[Name] AS [TokenPriceCalculationMethodName],
	[Token].[Order],
	[TokenPrice].[Price],
	[ReferenceToken].[Order]
FROM
	[TokenPrice]
	INNER JOIN [Token] ON [TokenPrice].[Token_Id] = [Token].[Id]
	INNER JOIN [Token] AS [ReferenceToken] ON [TokenPrice].[ReferenceToken_Id] = [ReferenceToken].[Id]
	INNER JOIN [PriceSource] ON [TokenPrice].[PriceSource_Id] = [PriceSource].[Id]
	INNER JOIN [TokenPriceCalculationMethod] ON [TokenPrice].[TokenPriceCalculationMethod_Id] = [TokenPriceCalculationMethod].[Id]
WHERE
	[Token].[Symbol] = 'Planet'
	AND [ReferenceToken].[Symbol] = 'XRD'
	AND [TokenPriceCalculationMethod].[Name] = 'Prices Averaging'
ORDER BY
	[Token].[Order],
	[ReferenceToken].[Order],
	[PriceSource].[Name],
	[TokenPriceCalculationMethod].[Name]
