DECLARE @PackageType_PlanetSwap UNIQUEIDENTIFIER = 'AB541710-18FB-4F1B-925D-BB545B7B7F1B'

DELETE
	[TokenPrice]
FROM
	[TokenPrice]
	INNER JOIN [LiquidityPool] ON [TokenPrice].[LiquidityPool_Id] = [LiquidityPool].[Id]
	INNER JOIN [Package] ON [LiquidityPool].[Package_Id] = [Package].[Id]
WHERE
	[Package].[PackageType_Id] = @PackageType_PlanetSwap
	AND ([Package].[Version] = N'1.0.0' OR [Package].[Version] = N'2.0.0')
DELETE
	[TradeValue]
FROM
	[TradeValue]
	INNER JOIN [Trade] ON [TradeValue].[Trade_Id] = [Trade].[Id]
	INNER JOIN [LiquidityPool] ON [Trade].[LiquidityPool_Id] = [LiquidityPool].[Id]
	INNER JOIN [Package] ON [LiquidityPool].[Package_Id] = [Package].[Id]
WHERE
	[Package].[PackageType_Id] = @PackageType_PlanetSwap
	AND ([Package].[Version] = N'1.0.0' OR [Package].[Version] = N'2.0.0')
DELETE
	[Trade]
FROM
	[Trade]
	INNER JOIN [LiquidityPool] ON [Trade].[LiquidityPool_Id] = [LiquidityPool].[Id]
	INNER JOIN [Package] ON [LiquidityPool].[Package_Id] = [Package].[Id]
WHERE
	[Package].[PackageType_Id] = @PackageType_PlanetSwap
	AND ([Package].[Version] = N'1.0.0' OR [Package].[Version] = N'2.0.0')
DELETE
	[LiquidityPoolPart]
FROM
	[LiquidityPoolPart]
	INNER JOIN [LiquidityPool] ON [LiquidityPoolPart].[LiquidityPool_Id] = [LiquidityPool].[Id]
	INNER JOIN [Package] ON [LiquidityPool].[Package_Id] = [Package].[Id]
WHERE
	[Package].[PackageType_Id] = @PackageType_PlanetSwap
	AND ([Package].[Version] = N'1.0.0' OR [Package].[Version] = N'2.0.0')
DELETE
	[FeeRule]
FROM
	[FeeRule]
	INNER JOIN [PoolRule] ON [FeeRule].[Id] = [PoolRule].[Id]
	INNER JOIN [LiquidityPool] ON [PoolRule].[LiquidityPool_Id] = [LiquidityPool].[Id]
	INNER JOIN [Package] ON [LiquidityPool].[Package_Id] = [Package].[Id]
WHERE
	[Package].[PackageType_Id] = @PackageType_PlanetSwap
	AND ([Package].[Version] = N'1.0.0' OR [Package].[Version] = N'2.0.0')
DELETE
	[PoolRule]
FROM
	[PoolRule]
	INNER JOIN [LiquidityPool] ON [PoolRule].[LiquidityPool_Id] = [LiquidityPool].[Id]
	INNER JOIN [Package] ON [LiquidityPool].[Package_Id] = [Package].[Id]
WHERE
	[Package].[PackageType_Id] = @PackageType_PlanetSwap
	AND ([Package].[Version] = N'1.0.0' OR [Package].[Version] = N'2.0.0')
DELETE
	[LiquidityPoolParticipant]
FROM
	[LiquidityPoolParticipant]
	INNER JOIN [LiquidityPool] ON [LiquidityPoolParticipant].[LiquidityPool_Id] = [LiquidityPool].[Id]
	INNER JOIN [Package] ON [LiquidityPool].[Package_Id] = [Package].[Id]
WHERE
	[Package].[PackageType_Id] = @PackageType_PlanetSwap
	AND ([Package].[Version] = N'1.0.0' OR [Package].[Version] = N'2.0.0')
DELETE
	[LiquidityPosition]
FROM
	[LiquidityPosition]
	INNER JOIN [LiquidityPool] ON [LiquidityPosition].[LiquidityPool_Id] = [LiquidityPool].[Id]
	INNER JOIN [Package] ON [LiquidityPool].[Package_Id] = [Package].[Id]
WHERE
	[Package].[PackageType_Id] = @PackageType_PlanetSwap
	AND ([Package].[Version] = N'1.0.0' OR [Package].[Version] = N'2.0.0')
DELETE
	[LiquidityPool]
FROM
	[LiquidityPool]
	INNER JOIN [Package] ON [LiquidityPool].[Package_Id] = [Package].[Id]
WHERE
	[Package].[PackageType_Id] = @PackageType_PlanetSwap
	AND ([Package].[Version] = N'1.0.0' OR [Package].[Version] = N'2.0.0')
DELETE
FROM
	[Package]
WHERE
	[Package].[PackageType_Id] = @PackageType_PlanetSwap
	AND ([Package].[Version] = N'1.0.0' OR [Package].[Version] = N'2.0.0')
	
GO

DECLARE @Package_OldPlanetManagement UNIQUEIDENTIFIER = '610C25E1-B14C-486A-B66F-05D760F77EBD'

DELETE
	[TreasuryToken]
FROM
	[Treasury]
	INNER JOIN [Package] ON [Treasury].[Package_Id] = [Package].[Id]
	INNER JOIN [TreasuryToken] ON [Treasury].[Id] = [TreasuryToken].[Treasury_Id]
WHERE
	[Package].[Id] = @Package_OldPlanetManagement
DELETE
	[Treasury]
FROM
	[Treasury]
	INNER JOIN [Package] ON [Treasury].[Package_Id] = [Package].[Id]
WHERE
	[Package].[Id] = @Package_OldPlanetManagement

DELETE FROM [Package] WHERE [Id] = @Package_OldPlanetManagement

GO

DECLARE @Package_NewPlanetManagement UNIQUEIDENTIFIER = '558EDF6A-2683-405D-A054-FFC890021D80'
DECLARE @Treasury_2 UNIQUEIDENTIFIER = '68EFA6BA-E719-4B1B-85E3-1C3D0AEF485B'

INSERT INTO [Treasury]
		([Id], [Package_Id], [ComponentAddress], [Order], [CreationDate])
	VALUES
		(@Treasury_2, @Package_NewPlanetManagement, N'component_tdx_2_1cz07mvc2ck9373mvj3xwnnr00rn2t92synv2gw445ryyf9l76zvvxz', 2, GETUTCDATE())

GO