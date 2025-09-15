CREATE VIEW [V_ModifiedTokenPrice]
AS
SELECT
	*
FROM
	[TokenPrice]
WHERE
	([TokenPrice].[ReferenceToken_Id] = '322A6D21-80F6-42E4-ACBB-6D856AD18FB1'	/*XRD*/ AND [TokenPrice].[TokenPriceCalculationMethod_Id] = '07D91A2F-6A56-443B-951B-C10EB56282A2')	-- Prices Averaging
	OR
	[TokenPrice].[ReferenceToken_Id] != '322A6D21-80F6-42E4-ACBB-6D856AD18FB1'	/*XRD*/
UNION
SELECT
	NEWID() AS [Id],
	'322A6D21-80F6-42E4-ACBB-6D856AD18FB1' AS [Token_Id],	-- XRD
	'322A6D21-80F6-42E4-ACBB-6D856AD18FB1' AS [ReferenceToken_Id],	-- XRD
	NULL AS [PriceSource_Id],
	NULL AS [LiquidityPool_Id],
	'07D91A2F-6A56-443B-951B-C10EB56282A2' AS [TokenPriceCalculationMethod_Id],		-- Prices Averaging
	N'1' AS [Price],
	GETUTCDATE() AS [UpdateDate],
	GETUTCDATE() AS [ValidFrom],
	GETUTCDATE() AS [ValidTo]

GO
