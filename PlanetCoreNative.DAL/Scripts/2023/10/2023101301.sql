USE master;
GO
CREATE DATABASE [PlanetCoreNativeDB] 
	ON      ( NAME = PlanetCoreNativeDB, FILENAME = N'E:\PlanetCoreNative\PlanetCoreNative.DAL\Database\PlanetCoreNativeDB.mdf' ) 
	LOG ON  ( NAME = PlanetCoreNativeDB_log, FILENAME = N'E:\PlanetCoreNative\PlanetCoreNative.DAL\Database\PlanetCoreNativeDB_log.ldf' ); 
GO
ALTER DATABASE [PlanetCoreNativeDB] SET RECOVERY FULL
GO
ALTER DATABASE [PlanetCoreNativeDB] ADD FILEGROUP [History]
GO
ALTER DATABASE [PlanetCoreNativeDB] ADD FILE ( NAME = N'PlanetCoreNativeDB_History', FILENAME = N'E:\PlanetCoreNative\PlanetCoreNative.DAL\Database\PlanetCoreNativeDB_History.ndf' ) TO FILEGROUP [History]
GO
USE [PlanetCoreNativeDB]
GO
CREATE SCHEMA [History] AUTHORIZATION [dbo]
GO
CREATE TABLE [PackageType]
(
	[Id]										UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_PackageType_Id] DEFAULT NEWID(),
	[Name]										NVARCHAR (250) NOT NULL,
	[ValidFrom]									DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]									DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_PackageType] PRIMARY KEY ([Id]) WITH (FILLFACTOR = 80),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[PackageTypeHistory]))
GO
DECLARE @PackageType_PlanetManagement UNIQUEIDENTIFIER = 'D515CE20-6D5D-4214-9A24-F2342CDDF805'
DECLARE @PackageType_PlanetSwap UNIQUEIDENTIFIER = 'AB541710-18FB-4F1B-925D-BB545B7B7F1B'
INSERT INTO [PackageType]
		([Id], [Name])
	VALUES
		(@PackageType_PlanetManagement, N'Planet Management'),
		(@PackageType_PlanetSwap, N'Planet Swap')
GO
CREATE CLUSTERED INDEX [ix_PackageTypeHistory] ON [History].[PackageTypeHistory]
	(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO
CREATE TABLE [Package]
(
	[Id]										UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_Package_Id] DEFAULT NEWID(),
	[Name]										NVARCHAR (250) NOT NULL,
	[Address]									NVARCHAR (250) NOT NULL,
	[Order]										INT NOT NULL,
	[PackageType_Id]							UNIQUEIDENTIFIER NOT NULL,
	[LastSyncTimestamp]							DATETIME2 NULL,
	[LastSyncTxId]								VARCHAR (250) NULL,
	[CreationDate]								DATETIME2 NOT NULL,
	[ValidFrom]									DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]									DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_Package] PRIMARY KEY ([Id]) WITH (FILLFACTOR = 80),
	CONSTRAINT [FK_Package_PackageType] FOREIGN KEY ([PackageType_Id]) REFERENCES [PackageType] ([Id]),
	CONSTRAINT [UC_Package_Address] UNIQUE ([Address]) WITH (FILLFACTOR = 80),
	CONSTRAINT [UC_Package_Order] UNIQUE ([Order]) WITH (FILLFACTOR = 80),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[PackageHistory]))
CREATE NONCLUSTERED INDEX [IX_Package_CreationDate] ON [Package] ([CreationDate]) WITH (FILLFACTOR = 80)
CREATE NONCLUSTERED INDEX [IX_Package_PackageTypeId] ON [Package] ([PackageType_Id]) WITH (FILLFACTOR = 80)
GO
CREATE CLUSTERED INDEX [ix_PackageHistory] ON [History].[PackageHistory]
	(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO
CREATE TABLE [PoolLiquidityType]
(
	[Id]										UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_PoolLiquidityType_Id] DEFAULT NEWID(),
	[Name]										NVARCHAR (250) NOT NULL,
	[Value]										INT NOT NULL,
	[Order]										INT NOT NULL,
	[IsDefaultSelection]						BIT NOT NULL,
	[ValidFrom]									DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]									DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_PoolLiquidityType] PRIMARY KEY ([Id]) WITH (FILLFACTOR = 80),
	CONSTRAINT [UC_PoolLiquidityType_Value] UNIQUE ([Value]) WITH (FILLFACTOR = 80),
	CONSTRAINT [UC_PoolLiquidityType_Order] UNIQUE ([Order]) WITH (FILLFACTOR = 80),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[PoolLiquidityTypeHistory]))
CREATE UNIQUE NONCLUSTERED INDEX [UX_PoolLiquidityType_IsDefaultSelection_True] ON [PoolLiquidityType] ([IsDefaultSelection]) WHERE [IsDefaultSelection] = 1 WITH (FILLFACTOR = 80)
GO
CREATE CLUSTERED INDEX [ix_PoolLiquidityTypeHistory] ON [History].[PoolLiquidityTypeHistory]
	(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO
DECLARE @PoolLiquidityType_Private UNIQUEIDENTIFIER = '2F2836EB-16AB-4889-BF7F-9843ACD07D30'
DECLARE @PoolLiquidityType_Public UNIQUEIDENTIFIER = '0CB99589-BFBD-4295-AEE0-129FB109727E'
INSERT INTO [PoolLiquidityType]
		([Id], [Name], [Value], [Order], [IsDefaultSelection])
	VALUES
		(@PoolLiquidityType_Private, N'Private', 0, 2, 0),
		(@PoolLiquidityType_Public, N'Public', 1, 1, 1)
GO
CREATE TABLE [Token]
(
	[Id]										UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_Token_Id] DEFAULT NEWID(),
	[Name]										NVARCHAR (250) NULL,
	[Symbol]									NVARCHAR (250) NULL,
	[IconURL]									NVARCHAR (250) NULL,
	[ResourceAddress]							NVARCHAR (250) NOT NULL,
	[Order]										INT NOT NULL,
	[CreationDate]								DATETIME2 NOT NULL,
	[ValidFrom]									DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]									DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_Token] PRIMARY KEY ([Id]) WITH (FILLFACTOR = 80),
	CONSTRAINT [UC_Token_ResourceAddress] UNIQUE ([ResourceAddress]) WITH (FILLFACTOR = 80),
	CONSTRAINT [UC_Token_Order] UNIQUE ([Order]) WITH (FILLFACTOR = 80),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[TokenHistory]))
CREATE NONCLUSTERED INDEX [IX_Token_CreationDate] ON [Token] ([CreationDate]) WITH (FILLFACTOR = 80)
GO
CREATE CLUSTERED INDEX [ix_TokenHistory] ON [History].[TokenHistory]
	(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO
CREATE TABLE [LiquidityPool]
(
	[Id]										UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_LiquidityPool_Id] DEFAULT NEWID(),
	[Name]										NVARCHAR (250) NULL,
	[PoolLiquidityType_Id]						UNIQUEIDENTIFIER NULL,
	[ComponentAddress]							VARCHAR (250) NOT NULL,
	[Order]										INT NOT NULL,
	[PoolManagerBadgeAddress]					VARCHAR (250) NULL,
	[PoolMemberBadgeAddress]					VARCHAR (250) NULL,
	[LPBadgeAddress]							VARCHAR (250) NULL,
	[LiquidityMiningTokenAddress]				VARCHAR (250) NULL,
	[Package_Id]								UNIQUEIDENTIFIER NOT NULL,
	[TotalLPAmount]								VARCHAR (250) NULL,
	[CreationDate]								DATETIME2 NOT NULL,
	[ValidFrom]									DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]									DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_LiquidityPool] PRIMARY KEY ([Id]) WITH (FILLFACTOR = 80),
	CONSTRAINT [FK_LiquidityPool_PoolLiquidityType] FOREIGN KEY ([PoolLiquidityType_Id]) REFERENCES [PoolLiquidityType] ([Id]),
	CONSTRAINT [FK_LiquidityPool_Package] FOREIGN KEY ([Package_Id]) REFERENCES [Package] ([Id]),
	CONSTRAINT [UC_LiquidityPool_ComponentAddress] UNIQUE ([ComponentAddress]) WITH (FILLFACTOR = 80),
	CONSTRAINT [UC_LiquidityPool_Order] UNIQUE ([Order]) WITH (FILLFACTOR = 80),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[LiquidityPoolHistory]))
CREATE NONCLUSTERED INDEX [IX_LiquidityPool_PoolLiquidityTypeId] ON [LiquidityPool] ([PoolLiquidityType_Id]) WITH (FILLFACTOR = 80)
CREATE NONCLUSTERED INDEX [IX_LiquidityPool_PackageId] ON [LiquidityPool] ([Package_Id]) WITH (FILLFACTOR = 80)
CREATE UNIQUE NONCLUSTERED INDEX [UX_LiquidityPool_PoolManagerBadgeAddress] ON [LiquidityPool] ([PoolManagerBadgeAddress]) WHERE [PoolManagerBadgeAddress] IS NOT NULL WITH (FILLFACTOR = 80)
CREATE UNIQUE NONCLUSTERED INDEX [UX_LiquidityPool_PoolMemberBadgeAddress] ON [LiquidityPool] ([PoolMemberBadgeAddress]) WHERE [PoolMemberBadgeAddress] IS NOT NULL WITH (FILLFACTOR = 80)
CREATE UNIQUE NONCLUSTERED INDEX [UX_LiquidityPool_LPBadgeAddress] ON [LiquidityPool] ([LPBadgeAddress]) WHERE [LPBadgeAddress] IS NOT NULL WITH (FILLFACTOR = 80)
CREATE UNIQUE NONCLUSTERED INDEX [UX_LiquidityPool_LiquidityMiningTokenAddress] ON [LiquidityPool] ([LiquidityMiningTokenAddress]) WHERE [LiquidityMiningTokenAddress] IS NOT NULL WITH (FILLFACTOR = 80)
CREATE NONCLUSTERED INDEX [IX_LiquidityPool_CreationDate] ON [LiquidityPool] ([CreationDate]) WITH (FILLFACTOR = 80)
GO
CREATE CLUSTERED INDEX [ix_LiquidityPoolHistory] ON [History].[LiquidityPoolHistory]
	(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO
CREATE TABLE [LiquidityPoolPartType]
(
	[Id]										UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_LiquidityPoolPartType_Id] DEFAULT NEWID(),
	[Name]										NVARCHAR (250) NOT NULL,
	[ValidFrom]									DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]									DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_LiquidityPoolPartType] PRIMARY KEY ([Id]) WITH (FILLFACTOR = 80),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[LiquidityPoolPartTypeHistory]))
GO
CREATE CLUSTERED INDEX [ix_LiquidityPoolPartTypeHistory] ON [History].[LiquidityPoolPartTypeHistory]
	(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO
DECLARE @PoolPartType_Liquidity UNIQUEIDENTIFIER = '88ADDE73-2239-406A-9465-B2C6D59CD4F0'
DECLARE @PoolPartType_LiquidityProvidersFee UNIQUEIDENTIFIER = '7E4CC731-C11F-4E56-B350-C8911847B89B'
DECLARE @PoolPartType_PoolManagerFee UNIQUEIDENTIFIER = 'EF16AFE7-02C4-4CE8-9B31-9F05A5E6BA32'
DECLARE @PoolPartType_PackageOwnerFee UNIQUEIDENTIFIER = '3AAAA9AF-52F7-4D13-81B4-75094878C66E'
DECLARE @PoolPartType_Treasury UNIQUEIDENTIFIER = '50B45864-01E0-4AB3-ABB0-DE22B283FAD7'
DECLARE @PoolPartType_LiquidityProvidersDueLiquidity UNIQUEIDENTIFIER = 'CB518DEF-EA5E-4CF1-A518-9060DA915091'
DECLARE @PoolPartType_LiquidityMiningRewards UNIQUEIDENTIFIER = '451C47B5-EA19-49A6-A8A6-9F7B7D1D57A0'
INSERT INTO [LiquidityPoolPartType]
		([Id], [Name])
	VALUES
		(@PoolPartType_Liquidity, N'Liquidity'),
		(@PoolPartType_LiquidityProvidersFee, N'LiquidityProvidersFee'),
		(@PoolPartType_PoolManagerFee, N'PoolManagerFee'),
		(@PoolPartType_PackageOwnerFee, N'PackageOwnerFee'),
		(@PoolPartType_Treasury, N'Treasury'),
		(@PoolPartType_LiquidityProvidersDueLiquidity, N'LiquidityProvidersDueLiquidity'),
		(@PoolPartType_LiquidityMiningRewards, N'LiquidityMiningRewards')
GO
CREATE TABLE [LiquidityPoolPart]
(
	[Id]										UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_LiquidityPoolPart_Id] DEFAULT NEWID(),
	[LiquidityPool_Id]							UNIQUEIDENTIFIER NOT NULL,
	[LiquidityPoolPartType_Id]					UNIQUEIDENTIFIER NOT NULL,
	[Token_Id]									UNIQUEIDENTIFIER NOT NULL,
	[Amount]									VARCHAR (250) NOT NULL,
	[Order]										INT NOT NULL,
	[ValidFrom]									DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]									DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_LiquidityPoolPart] PRIMARY KEY ([Id]) WITH (FILLFACTOR = 80),
	CONSTRAINT [FK_LiquidityPoolPart_LiquidityPool] FOREIGN KEY ([LiquidityPool_Id]) REFERENCES [LiquidityPool] ([Id]),
	CONSTRAINT [FK_LiquidityPoolPart_LiquidityPoolPartType] FOREIGN KEY ([LiquidityPoolPartType_Id]) REFERENCES [LiquidityPoolPartType] ([Id]),
	CONSTRAINT [FK_LiquidityPoolPart_Token] FOREIGN KEY ([Token_Id]) REFERENCES [Token] ([Id]),
	CONSTRAINT [UC_LiquidityPoolPart_LiquidityPoolId_LiquidityPoolPartTypeId_TokenId] UNIQUE ([LiquidityPool_Id], [LiquidityPoolPartType_Id], [Token_Id]) WITH (FILLFACTOR = 80),
	CONSTRAINT [UC_LiquidityPoolPart_LiquidityPoolId_Order] UNIQUE ([LiquidityPool_Id], [Order]) WITH (FILLFACTOR = 80),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[LiquidityPoolPartHistory]))
CREATE NONCLUSTERED INDEX [IX_LiquidityPoolPart_LiquidityPoolPartTypeId] ON [LiquidityPoolPart] ([LiquidityPoolPartType_Id]) WITH (FILLFACTOR = 80)
CREATE NONCLUSTERED INDEX [IX_LiquidityPoolPart_TokenId] ON [LiquidityPoolPart] ([Token_Id]) WITH (FILLFACTOR = 80)
GO
CREATE CLUSTERED INDEX [ix_LiquidityPoolPartHistory] ON [History].[LiquidityPoolPartHistory]
	(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO
CREATE TABLE [PoolRuleType]
(
	[Id]										UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_PoolRuleType_Id] DEFAULT NEWID(),
	[Name]										NVARCHAR (250) NOT NULL,
	[ValidFrom]									DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]									DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_PoolRuleType] PRIMARY KEY ([Id]) WITH (FILLFACTOR = 80),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[PoolRuleTypeHistory]))
GO
CREATE CLUSTERED INDEX [ix_PoolRuleTypeHistory] ON [History].[PoolRuleTypeHistory]
	(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO
DECLARE @PoolRuleType_FeeRule UNIQUEIDENTIFIER = 'BF5A9904-5E46-4BBD-B285-98E67D203E04'
INSERT INTO [PoolRuleType]
		([Id], [Name])
	VALUES
		(@PoolRuleType_FeeRule, N'Fee Rule')
GO
CREATE TABLE [PoolRule]
(
	[Id]										UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_PoolRule_Id] DEFAULT NEWID(),
	[LiquidityPool_Id]							UNIQUEIDENTIFIER NOT NULL,
	[PoolRuleType_Id]							UNIQUEIDENTIFIER NOT NULL,
	[Order]										INT NOT NULL,
	[ValidFrom]									DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]									DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_PoolRule] PRIMARY KEY ([Id]) WITH (FILLFACTOR = 80),
	CONSTRAINT [FK_PoolRule_LiquidityPool] FOREIGN KEY ([LiquidityPool_Id]) REFERENCES [LiquidityPool] ([Id]),
	CONSTRAINT [FK_PoolRule_PoolRuleType] FOREIGN KEY ([PoolRuleType_Id]) REFERENCES [PoolRuleType] ([Id]),
	CONSTRAINT [UC_PoolRule_LiquidityPoolId_Order] UNIQUE ([LiquidityPool_Id], [Order]) WITH (FILLFACTOR = 80),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[PoolRuleHistory]))
CREATE NONCLUSTERED INDEX [IX_PoolRule_LiquidityPoolId] ON [PoolRule] ([LiquidityPool_Id]) WITH (FILLFACTOR = 80)
CREATE NONCLUSTERED INDEX [IX_PoolRule_PoolRuleTypeId] ON [PoolRule] ([PoolRuleType_Id]) WITH (FILLFACTOR = 80)
GO
CREATE CLUSTERED INDEX [ix_PoolRuleHistory] ON [History].[PoolRuleHistory]
	(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO
CREATE TABLE [FeeRuleType]
(
	[Id]										UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_FeeRuleType_Id] DEFAULT NEWID(),
	[Name]										NVARCHAR (250) NOT NULL,
	[Value]										INT NOT NULL,
	[Order]										INT NOT NULL,
	[IsDefaultSelection]						BIT NOT NULL,
	[ValidFrom]									DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]									DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_FeeRuleType] PRIMARY KEY ([Id]) WITH (FILLFACTOR = 80),
	CONSTRAINT [UC_FeeRuleType_Value] UNIQUE ([Value]) WITH (FILLFACTOR = 80),
	CONSTRAINT [UC_FeeRuleType_Order] UNIQUE ([Order]) WITH (FILLFACTOR = 80),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[FeeRuleTypeHistory]))
CREATE UNIQUE NONCLUSTERED INDEX [UX_FeeRuleType_IsDefaultSelection_True] ON [FeeRuleType] ([IsDefaultSelection]) WHERE [IsDefaultSelection] = 1 WITH (FILLFACTOR = 80)
GO
CREATE CLUSTERED INDEX [ix_FeeRuleTypeHistory] ON [History].[FeeRuleTypeHistory]
	(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO
DECLARE @FeeRuleType_Percentage UNIQUEIDENTIFIER = '7F2CB506-3C32-49B0-ADE4-7A585324DBAD'
DECLARE @FeeRuleType_Fixed UNIQUEIDENTIFIER = 'BA7B745D-86E1-45BE-99C6-E24F3CE54FC0'
INSERT INTO [FeeRuleType]
		([Id], [Name], [Value], [Order], [IsDefaultSelection])
	VALUES
		(@FeeRuleType_Percentage, N'Percentage', 0, 1, 1),
		(@FeeRuleType_Fixed, N'Fixed', 1, 2, 0)
GO
CREATE TABLE [FeeRuleCollectionStrategy]
(
	[Id]										UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_FeeRuleCollectionStrategy_Id] DEFAULT NEWID(),
	[Name]										NVARCHAR (250) NOT NULL,
	[Value]										INT NOT NULL,
	[Order]										INT NOT NULL,
	[IsEnabled]									BIT NOT NULL,
	[IsDefaultSelection]						BIT NOT NULL,
	[ValidFrom]									DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]									DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_FeeRuleCollectionStrategy] PRIMARY KEY ([Id]) WITH (FILLFACTOR = 80),
	CONSTRAINT [UC_FeeRuleCollectionStrategy_Value] UNIQUE ([Value]) WITH (FILLFACTOR = 80),
	CONSTRAINT [UC_FeeRuleCollectionStrategy_Order] UNIQUE ([Order]) WITH (FILLFACTOR = 80),
	CONSTRAINT [CK_FeeRuleCollectionStrategy_IsEnabled_IsDefaultSelection] CHECK
	(
		([IsEnabled] = 1 AND ([IsDefaultSelection] = 0 OR [IsDefaultSelection] = 1))
		OR
		([IsEnabled] = 0 AND [IsDefaultSelection] = 0)
	),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[FeeRuleCollectionStrategyHistory]))
CREATE NONCLUSTERED INDEX [IX_FeeRuleCollectionStrategy_IsEnabled] ON [FeeRuleCollectionStrategy] ([IsEnabled])
CREATE UNIQUE NONCLUSTERED INDEX [UX_FeeRuleCollectionStrategy_IsDefaultSelection_True] ON [FeeRuleCollectionStrategy] ([IsDefaultSelection]) WHERE [IsDefaultSelection] = 1 WITH (FILLFACTOR = 80)
GO
CREATE CLUSTERED INDEX [ix_FeeRuleCollectionStrategyHistory] ON [History].[FeeRuleCollectionStrategyHistory]
(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO
DECLARE @FeeRuleCollectionStrategy_AddToLiquidity UNIQUEIDENTIFIER = 'BD3EA224-A77B-455D-8C09-65A4695A2C73'
DECLARE @FeeRuleCollectionStrategy_AddToWithdrawableProfits UNIQUEIDENTIFIER = 'FE858F69-AA56-4FF2-BCB5-C95FC8872843'
DECLARE @FeeRuleCollectionStrategy_AddToPoolManagerFees UNIQUEIDENTIFIER = '7A61962D-52BC-4DD5-81C1-8D28AF733044'
DECLARE @FeeRuleCollectionStrategy_AddToPackageOwnerFees UNIQUEIDENTIFIER = '39ED1900-D3E3-4C3D-BD0D-4912BEF8F777'
DECLARE @FeeRuleCollectionStrategy_AddToTreasury UNIQUEIDENTIFIER = 'E34BE622-3B6C-492E-A0A8-78C687504316'
INSERT INTO [FeeRuleCollectionStrategy]
		([Id], [Name], [Value], [Order], [IsEnabled], [IsDefaultSelection])
	VALUES
		(@FeeRuleCollectionStrategy_AddToLiquidity, N'Add To Liquidity', 0, 1, 1, 1),
		(@FeeRuleCollectionStrategy_AddToWithdrawableProfits, N'Add To Withdrawable Profits', 1, 2, 1, 0),
		(@FeeRuleCollectionStrategy_AddToPoolManagerFees, N'Add To Pool Manager Fees', 2, 3, 1, 0),
		(@FeeRuleCollectionStrategy_AddToPackageOwnerFees, N'Add To Package Owner Fees', 3, 4, 0, 0),
		(@FeeRuleCollectionStrategy_AddToTreasury, N'Add To Treasury', 4, 5, 0, 0)
GO
CREATE TABLE [FeeRule]
(
	[Id]										UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_FeeRule_Id] DEFAULT NEWID(),
	[FeeRuleType_Id]							UNIQUEIDENTIFIER NOT NULL,
	[Value]										VARCHAR (250) NULL,
	[Token_Id]									UNIQUEIDENTIFIER NULL,
	[FeeRuleCollectionStrategy_Id]				UNIQUEIDENTIFIER NOT NULL,
	[ValidFrom]									DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]									DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_FeeRule] PRIMARY KEY ([Id]) WITH (FILLFACTOR = 80),
	CONSTRAINT [FK_FeeRule_PoolRule] FOREIGN KEY ([Id]) REFERENCES [PoolRule] ([Id]),
	CONSTRAINT [FK_FeeRule_FeeRuleType] FOREIGN KEY ([FeeRuleType_Id]) REFERENCES [FeeRule] ([Id]),
	CONSTRAINT [FK_FeeRule_Token] FOREIGN KEY ([Token_Id]) REFERENCES [Token] ([Id]),
	CONSTRAINT [FK_FeeRule_FeeRuleCollectionStrategy] FOREIGN KEY ([FeeRuleCollectionStrategy_Id]) REFERENCES [FeeRuleCollectionStrategy] ([Id]),
	CONSTRAINT [CK_FeeRule_FeeRuleTypeId_TokenId] CHECK
	(
		([FeeRuleType_Id] = '7F2CB506-3C32-49B0-ADE4-7A585324DBAD' AND [Token_Id] IS NULL)			-- Percentage
		OR
		([FeeRuleType_Id] = 'BA7B745D-86E1-45BE-99C6-E24F3CE54FC0' AND [Token_Id] IS NOT NULL)		-- Fixed
	),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[FeeRuleHistory]))
CREATE NONCLUSTERED INDEX [IX_FeeRule_FeeRuleTypeId] ON [FeeRule] ([FeeRuleType_Id]) WITH (FILLFACTOR = 80)
CREATE NONCLUSTERED INDEX [IX_FeeRule_TokenId] ON [FeeRule] ([Token_Id]) WITH (FILLFACTOR = 80)
CREATE NONCLUSTERED INDEX [IX_FeeRule_FeeRuleCollectionStrategyId] ON [FeeRule] ([FeeRuleCollectionStrategy_Id]) WITH (FILLFACTOR = 80)
GO
CREATE CLUSTERED INDEX [ix_FeeRuleHistory] ON [History].[FeeRuleHistory]
(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO
CREATE TABLE [LiquidityPosition]
(
	[Id]										UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_LiquidityPosition_Id] DEFAULT NEWID(),
	[LiquidityPool_Id]							UNIQUEIDENTIFIER NOT NULL,
	[LPBadgeId]									NVARCHAR (250) NOT NULL,
	[LPAmount]									VARCHAR (250) NOT NULL,
	[Order]										INT NOT NULL,
	[ValidFrom]									DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]									DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_LiquidityPosition] PRIMARY KEY ([Id]) WITH (FILLFACTOR = 80),
	CONSTRAINT [FK_LiquidityPosition_LiquidityPool] FOREIGN KEY ([LiquidityPool_Id]) REFERENCES [LiquidityPool] ([Id]),
	CONSTRAINT [UC_LiquidityPosition_LPBadgeId] UNIQUE ([LPBadgeId]) WITH (FILLFACTOR = 80),
	CONSTRAINT [UC_LiquidityPosition_LiquidityPoolId_Order] UNIQUE ([LiquidityPool_Id], [Order]) WITH (FILLFACTOR = 80),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[LiquidityPositionHistory]))
GO
CREATE CLUSTERED INDEX [ix_LiquidityPositionHistory] ON [History].[LiquidityPositionHistory]
(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO
CREATE TABLE [Treasury]
(
	[Id]										UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_Treasury_Id] DEFAULT NEWID(),
	[Package_Id]								UNIQUEIDENTIFIER NOT NULL,
	[ComponentAddress]							VARCHAR (250) NOT NULL,
	[Order]										INT NOT NULL,
	[CreationDate]								DATETIME2 NOT NULL,
	[ValidFrom]									DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]									DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_Treasury] PRIMARY KEY ([Id]) WITH (FILLFACTOR = 80),
	CONSTRAINT [FK_Treasury_Package] FOREIGN KEY ([Package_Id]) REFERENCES [Package] ([Id]),
	CONSTRAINT [UC_Treasury_ComponentAddress] UNIQUE ([ComponentAddress]) WITH (FILLFACTOR = 80),
	CONSTRAINT [UC_Treasury_Order] UNIQUE ([Order]) WITH (FILLFACTOR = 80),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[TreasuryHistory]))
CREATE NONCLUSTERED INDEX [IX_Treasury_PackageId] ON [Treasury] ([Package_Id]) WITH (FILLFACTOR = 80)
CREATE NONCLUSTERED INDEX [IX_Treasury_CreationDate] ON [Treasury] ([CreationDate]) WITH (FILLFACTOR = 80)
GO
CREATE CLUSTERED INDEX [ix_TreasuryHistory] ON [History].[TreasuryHistory]
(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO
CREATE TABLE [TreasuryToken]
(
	[Id]										UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_TreasuryToken_Id] DEFAULT NEWID(),
	[Treasury_Id]								UNIQUEIDENTIFIER NOT NULL,
	[Token_Id]									UNIQUEIDENTIFIER NOT NULL,
	[Amount]									VARCHAR (250) NOT NULL,
	[Order]										INT NOT NULL,
	[ValidFrom]									DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]									DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_TreasuryToken] PRIMARY KEY ([Id]) WITH (FILLFACTOR = 80),
	CONSTRAINT [FK_TreasuryToken_Treasury] FOREIGN KEY ([Treasury_Id]) REFERENCES [Treasury] ([Id]),
	CONSTRAINT [FK_TreasuryToken_Token] FOREIGN KEY ([Token_Id]) REFERENCES [Token] ([Id]),
	CONSTRAINT [UC_TreasuryToken_TreasuryId_TokenId] UNIQUE ([Treasury_Id], [Token_Id]) WITH (FILLFACTOR = 80),
	CONSTRAINT [UC_TreasuryToken_Order] UNIQUE ([Order]) WITH (FILLFACTOR = 80),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[TreasuryTokenHistory]))
CREATE NONCLUSTERED INDEX [IX_TreasuryToken_TokenId] ON [TreasuryToken] ([Token_Id]) WITH (FILLFACTOR = 80)
GO
CREATE CLUSTERED INDEX [ix_TreasuryTokenHistory] ON [History].[TreasuryTokenHistory]
(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO
