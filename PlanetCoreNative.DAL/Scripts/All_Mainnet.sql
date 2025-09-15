-- 2023101301.sql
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
-- 2023112101_Mainnet.sql
DECLARE @PackageType_PlanetManagement UNIQUEIDENTIFIER = 'D515CE20-6D5D-4214-9A24-F2342CDDF805'
DECLARE @PackageType_PlanetSwap UNIQUEIDENTIFIER = 'AB541710-18FB-4F1B-925D-BB545B7B7F1B'


DECLARE @PackagePlanetSwap_V1 UNIQUEIDENTIFIER = '1B817435-E1A7-4E18-95F9-A02437EDF03E'
DECLARE @PackagePlanetManagement_V1 UNIQUEIDENTIFIER = '19E3C7EC-E2B3-464F-9671-BBFB98D21357'
DECLARE @Treasury_Treasury1 UNIQUEIDENTIFIER = 'A7D927C5-E32F-483F-BE38-85E77CE4E96A'
INSERT INTO [Package]
		([Id], [Name], [Address], [Order], [PackageType_Id], [CreationDate])
	VALUES
		(@PackagePlanetManagement_V1, N'PlanetManagement Version 1 (Mainnet)', N'package_rdx1p5pygs2cg5lmsgj0kuer2m2uezqzwxuxrlpwr54r9mdfv3h23vyy46', 1, @PackageType_PlanetManagement, GETUTCDATE()),
		(@PackagePlanetSwap_V1, N'PlanetSwap Version 1 (Mainnet)', N'package_rdx1p5cslsn0vvz7zkfkknq4297a3hudg9v9ey9e5nf6vle6c23wdfgk74', 2, @PackageType_PlanetSwap, GETUTCDATE())

INSERT INTO [Treasury]
		([Id], [Package_Id], [ComponentAddress], [Order], [CreationDate])
	VALUES
		(@Treasury_Treasury1, @PackagePlanetManagement_V1, 'component_rdx1cr4f7ld70t5lnex98tzlvu8672hqm6avwg6de82wh9l93fca5lanh3', 1, GETDATE())
GO
-- 2023112302_Mainnet.sql
UPDATE [Package] SET [Name] = N'PlanetManagement v1.0.0 (Mainnet)' WHERE [Id] = '19E3C7EC-E2B3-464F-9671-BBFB98D21357'
UPDATE [Package] SET [Name] = N'PlanetSwap v1.0.0 (Mainnet)' WHERE [Id] = '1B817435-E1A7-4E18-95F9-A02437EDF03E'
INSERT INTO [Package]
		([Id], [Name], [Address], [Order], [PackageType_Id], [CreationDate])
	VALUES
		('A1F22947-701E-47AA-A51E-17578FD75EA4', N'PlanetSwap v1.1.0 (Mainnet)', N'package_rdx1ph225nrudrq0a0w90y9jqu5ns6dwg305ac4t9ya3rkxza79xsp7thp', 3, 'AB541710-18FB-4F1B-925D-BB545B7B7F1B', GETUTCDATE())
GO
-- 2023112303.sql
DECLARE @PoolRuleType_Custom UNIQUEIDENTIFIER = '6B1B078D-F310-4BDE-ABC1-6803D4DA0F5E'
INSERT INTO [PoolRuleType]
		([Id], [Name])
	VALUES
		(@PoolRuleType_Custom, N'Custom')

GO
DECLARE @FeeRuleCollectionStrategy_AddToRemoveTokensLiquidity UNIQUEIDENTIFIER = 'F8F2E72C-DCC7-4AE8-8550-2C1E24E2DBB2'
DECLARE @FeeRuleCollectionStrategy_AddToLiquidityMiningRewards UNIQUEIDENTIFIER = '44BCFED9-79F8-497C-9A09-475A0454B834'
INSERT INTO [FeeRuleCollectionStrategy]
		([Id], [Name], [Value], [Order], [IsEnabled], [IsDefaultSelection])
	VALUES
		(@FeeRuleCollectionStrategy_AddToRemoveTokensLiquidity, N'Add To Remove Tokens Liquidity', 5, 6, 0, 0),
		(@FeeRuleCollectionStrategy_AddToLiquidityMiningRewards, N'Add To Liquidity Mining Rewards', 6, 7, 0, 0)
GO

ALTER TABLE [FeeRule] DROP CONSTRAINT [FK_FeeRule_FeeRuleType]
GO
ALTER TABLE [FeeRule] ADD CONSTRAINT [FK_FeeRule_FeeRuleType] FOREIGN KEY ([FeeRuleType_Id]) REFERENCES [FeeRuleType] ([Id])
GO
-- 2023112501_Mainnet.sql
INSERT INTO [Package]
		([Id], [Name], [Address], [Order], [PackageType_Id], [CreationDate])
	VALUES
		('A2E38E7C-A93A-4001-AE87-C0E3C5351B15', N'PlanetSwap v1.1.1 (Mainnet)', N'package_rdx1p4ven4ewcsptxug0jd5gmsnzkdyevfm43gjwwx02asjschq6ajmfm7', 4, 'AB541710-18FB-4F1B-925D-BB545B7B7F1B', GETUTCDATE())
GO
-- 2023122601.sql
ALTER INDEX [IX_FeeRuleCollectionStrategy_IsEnabled] ON [FeeRuleCollectionStrategy] REBUILD WITH (FILLFACTOR = 80)
GO
ALTER TABLE [Token] ALTER COLUMN [ResourceAddress] NVARCHAR (250) NULL;
GO
DECLARE @Token_USD UNIQUEIDENTIFIER = '42ECF2C1-7BF6-4481-8EA2-F94F63F8FEAE'
DECLARE @Order INT;
SELECT @Order = ISNULL(MAX([Order]), 0) + 1 FROM [Token]
INSERT INTO [Token]
		([Id], [Name], [Symbol], [Order], [CreationDate])
	VALUES
		(@Token_USD, N'United States Dollar', N'USD', @Order, GETDATE())
GO
CREATE TABLE [PriceSource]
(
	[Id]								UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_PriceSource_Id] DEFAULT NEWID(),
	[Name]								NVARCHAR (250) NOT NULL,
	[ValidFrom]							DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]							DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_PriceSource] PRIMARY KEY ([Id]) WITH (FILLFACTOR = 80),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[PriceSourceHistory]))
GO
CREATE CLUSTERED INDEX [ix_PriceSourceHistory] ON [History].[PriceSourceHistory]
	(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO
DECLARE @PriceSource_LiquidityPools UNIQUEIDENTIFIER = '050C9FC7-01F7-4EB1-85BD-8498C018170E'
DECLARE @PriceSource_Bitfinex UNIQUEIDENTIFIER = '1503DAF9-410F-4388-BCF0-60722024FA2B'
DECLARE @PriceSource_MultiSource UNIQUEIDENTIFIER = 'D9A036D2-5554-40AD-B418-AD518E6C712B'
INSERT INTO [PriceSource]
		([Id], [Name])
	VALUES
		(@PriceSource_LiquidityPools, N'Liquidity Pools'),
		(@PriceSource_Bitfinex, N'Bitfinex'),
		(@PriceSource_MultiSource, N'Multi Source')
GO
CREATE TABLE [TokenPriceCalculationMethod]
(
	[Id]								UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_TokenPriceCalculationMethod_Id] DEFAULT NEWID(),
	[Name]								NVARCHAR (250) NOT NULL,
	[ValidFrom]							DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]							DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_TokenPriceCalculationMethod] PRIMARY KEY ([Id]) WITH (FILLFACTOR = 80),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[TokenPriceCalculationMethodHistory]))
GO
CREATE CLUSTERED INDEX [ix_TokenPriceCalculationMethodHistory] ON [History].[TokenPriceCalculationMethodHistory]
	(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO
DECLARE @TokenPriceCalculationMethod_DirectCalculation UNIQUEIDENTIFIER = 'B9518818-68F2-4619-B08D-313E2695A612'
DECLARE @TokenPriceCalculationMethod_IndirectCalculation UNIQUEIDENTIFIER = '5929ABE1-39FA-4557-B253-371AE7730FC5'
DECLARE @TokenPriceCalculationMethod_PricesAveraging UNIQUEIDENTIFIER = '07D91A2F-6A56-443B-951B-C10EB56282A2'
DECLARE @TokenPriceCalculationMethod_RemoteSourceQuerying UNIQUEIDENTIFIER = 'D7F72F64-16CC-40A5-BEAC-D754046B1352'
INSERT INTO [TokenPriceCalculationMethod]
		([Id], [Name])
	VALUES
		(@TokenPriceCalculationMethod_DirectCalculation, N'Direct Calculation'),
		(@TokenPriceCalculationMethod_IndirectCalculation, N'Indirect Calculation'),
		(@TokenPriceCalculationMethod_PricesAveraging, N'Prices Averaging'),
		(@TokenPriceCalculationMethod_RemoteSourceQuerying, N'Remote Source Querying')
GO
CREATE TABLE [TokenPrice]
(
	[Id]								UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_TokenPrice_Id] DEFAULT NEWID(),
	[Token_Id]							UNIQUEIDENTIFIER NOT NULL,
	[ReferenceToken_Id]					UNIQUEIDENTIFIER NOT NULL,
	[PriceSource_Id]					UNIQUEIDENTIFIER NOT NULL,
	[LiquidityPool_Id]					UNIQUEIDENTIFIER NULL,
	[TokenPriceCalculationMethod_Id]	UNIQUEIDENTIFIER NOT NULL,
	[Price]								VARCHAR (250) NOT NULL,
	[UpdateDate]						DATETIME2 NOT NULL,
	[ValidFrom]							DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]							DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_TokenPrice] PRIMARY KEY ([Id]) WITH (FILLFACTOR = 80),
	CONSTRAINT [FK_TokenPrice_Token] FOREIGN KEY ([Token_Id]) REFERENCES [Token] ([Id]),
	CONSTRAINT [FK_TokenPrice_ReferenceToken] FOREIGN KEY ([ReferenceToken_Id]) REFERENCES [Token] ([Id]),
	CONSTRAINT [FK_TokenPrice_PriceSource] FOREIGN KEY ([PriceSource_Id]) REFERENCES [PriceSource] ([Id]),
	CONSTRAINT [FK_TokenPrice_LiquidityPool] FOREIGN KEY ([LiquidityPool_Id]) REFERENCES [LiquidityPool] ([Id]),
	CONSTRAINT [FK_TokenPrice_TokenPriceCalculationMethod] FOREIGN KEY ([TokenPriceCalculationMethod_Id]) REFERENCES [TokenPriceCalculationMethod] ([Id]),
	CONSTRAINT [UC_TokenPrice_PriceAttributes] UNIQUE ([Token_Id], [ReferenceToken_Id], [PriceSource_Id], [LiquidityPool_Id], [TokenPriceCalculationMethod_Id]) WITH (FILLFACTOR = 80),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[TokenPriceHistory]))
CREATE NONCLUSTERED INDEX [IX_TokenPrice_ReferenceTokenId] ON [TokenPrice] ([ReferenceToken_Id]) WITH (FILLFACTOR = 80)
CREATE NONCLUSTERED INDEX [IX_TokenPrice_PriceSourceId] ON [TokenPrice] ([PriceSource_Id]) WITH (FILLFACTOR = 80)
CREATE NONCLUSTERED INDEX [IX_TokenPrice_LiquidityPoolId] ON [TokenPrice] ([LiquidityPool_Id]) WITH (FILLFACTOR = 80)
CREATE NONCLUSTERED INDEX [IX_TokenPrice_TokenPriceCalculationMethodId] ON [TokenPrice] ([TokenPriceCalculationMethod_Id]) WITH (FILLFACTOR = 80)
CREATE NONCLUSTERED INDEX [IX_TokenPrice_UpdateDate] ON [TokenPrice] ([UpdateDate]) WITH (FILLFACTOR = 80)
GO
CREATE CLUSTERED INDEX [ix_TokenPriceHistory] ON [History].[TokenPriceHistory]
	(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO
-- 2024011501.sql
CREATE TABLE [Setting]
(
	[Id]										UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_Setting_Id] DEFAULT NEWID(),
	[Name]										NVARCHAR (250) NOT NULL,
	[Value]										NVARCHAR (MAX) NOT NULL,
	[ValidFrom]									DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]									DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_Setting] PRIMARY KEY ([Id]) WITH (FILLFACTOR = 80),
	CONSTRAINT [UC_Setting_Name] UNIQUE ([Name]) WITH (FILLFACTOR = 80),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[SettingHistory]))
GO
CREATE CLUSTERED INDEX [ix_SettingHistory] ON [History].[SettingHistory]
	(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO
-- 2024011503_Mainnet.sql
DECLARE @Setting_GatewayURL UNIQUEIDENTIFIER = 'C482CB16-E41C-4ABF-9A6E-CBC9B88DB9F7'
DECLARE @Setting_NetworkId UNIQUEIDENTIFIER = 'E3A9314C-50DC-453C-BE48-37FBAFF04ED5'
DECLARE @Setting_ApplicationName UNIQUEIDENTIFIER = 'A5AB8698-283A-4157-9E96-370E36D2260A'
DECLARE @Setting_dAppId UNIQUEIDENTIFIER = '841BF21E-DBF8-414A-B40D-1B912BE80E75'
DECLARE @Setting_NetworkEnvironment UNIQUEIDENTIFIER = '9F5AF175-043E-431F-ADEE-C27CA540E6B8'

INSERT INTO [Setting]
		([Id], [Name], [Value])
	VALUES
		(@Setting_GatewayURL, N'GatewayURL', N'https://mainnet.radixdlt.com/'),
		(@Setting_NetworkId, N'NetworkId', N'1'),
		(@Setting_ApplicationName, N'ApplicationName', N'RadixPlanet DEX'),
		(@Setting_dAppId, N'dAppId', N'account_rdx12xjdx9ntkjl60r7fuv9az8uzmad0d05mqmjstrpkpvtcew87crahw6'),
		(@Setting_NetworkEnvironment, N'NetworkEnvironment', N'Mainnet')
GO
-- 2024012302_Mainnet.sql
DECLARE @Radix_Id UNIQUEIDENTIFIER = '322A6D21-80F6-42E4-ACBB-6D856AD18FB1';
DECLARE @Radix_ResourceAddress NVARCHAR(250) = 'resource_rdx1tknxxxxxxxxxradxrdxxxxxxxxx009923554798xxxxxxxxxradxrd';

DECLARE @Radix_DB_Id UNIQUEIDENTIFIER;
SELECT @Radix_DB_Id = [Id] FROM [Token] WHERE [ResourceAddress] = @Radix_ResourceAddress;

IF @Radix_DB_Id IS NULL
BEGIN
	DECLARE @TokenOrder INT;
	SELECT @TokenOrder = ISNULL(MAX([Order]), 0) + 1 FROM [Token]
	SELECT @TokenOrder

	INSERT INTO [Token]
			([Id], [ResourceAddress], [Order], [CreationDate])
		VALUES
			(@Radix_Id, @Radix_ResourceAddress, @TokenOrder, GETDATE())
END
ELSE
BEGIN
	IF @Radix_DB_Id <> @Radix_Id
	BEGIN
		ALTER TABLE [dbo].[FeeRule] NOCHECK CONSTRAINT [FK_FeeRule_Token];
		ALTER TABLE [dbo].[LiquidityPoolPart] NOCHECK CONSTRAINT [FK_LiquidityPoolPart_Token];
		ALTER TABLE [dbo].[TokenPrice] NOCHECK CONSTRAINT [FK_TokenPrice_Token];
		ALTER TABLE [dbo].[TokenPrice] NOCHECK CONSTRAINT [FK_TokenPrice_ReferenceToken];
		ALTER TABLE [dbo].[TreasuryToken] NOCHECK CONSTRAINT [FK_TreasuryToken_Token];
	END
END

GO

ALTER TABLE [Token] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [FeeRule] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [LiquidityPoolPart] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [TokenPrice] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [TreasuryToken] SET (SYSTEM_VERSIONING = OFF)

GO

DECLARE @Radix_Id UNIQUEIDENTIFIER = '322A6D21-80F6-42E4-ACBB-6D856AD18FB1';
DECLARE @Radix_ResourceAddress NVARCHAR(250) = 'resource_rdx1tknxxxxxxxxxradxrdxxxxxxxxx009923554798xxxxxxxxxradxrd';

DECLARE @Radix_DB_Id UNIQUEIDENTIFIER;
SELECT @Radix_DB_Id = [Id] FROM [Token] WHERE [ResourceAddress] = @Radix_ResourceAddress;


IF @Radix_DB_Id <> @Radix_Id
BEGIN
	UPDATE [Token] SET [Id] = @Radix_Id WHERE [Id] = @Radix_DB_Id;
	UPDATE [History].[TokenHistory] SET [Id] = @Radix_Id WHERE [Id] = @Radix_DB_Id;
	UPDATE [FeeRule] SET [Token_Id] = @Radix_Id WHERE [Token_Id] = @Radix_DB_Id;
	UPDATE [History].[FeeRuleHistory] SET [Token_Id] = @Radix_Id WHERE [Token_Id] = @Radix_DB_Id;
	UPDATE [LiquidityPoolPart] SET [Token_Id] = @Radix_Id WHERE [Token_Id] = @Radix_DB_Id;
	UPDATE [History].[LiquidityPoolPartHistory] SET [Token_Id] = @Radix_Id WHERE [Token_Id] = @Radix_DB_Id;
	UPDATE [TokenPrice] SET [Token_Id] = @Radix_Id WHERE [Token_Id] = @Radix_DB_Id;
	UPDATE [History].[TokenPriceHistory] SET [Token_Id] = @Radix_Id WHERE [Token_Id] = @Radix_DB_Id;
	UPDATE [TokenPrice] SET [ReferenceToken_Id] = @Radix_Id WHERE [ReferenceToken_Id] = @Radix_DB_Id;
	UPDATE [History].[TokenPriceHistory] SET [ReferenceToken_Id] = @Radix_Id WHERE [ReferenceToken_Id] = @Radix_DB_Id;
	UPDATE [TreasuryToken] SET [Token_Id] = @Radix_Id WHERE [Token_Id] = @Radix_DB_Id;
	UPDATE [History].[TreasuryTokenHistory] SET [Token_Id] = @Radix_Id WHERE [Token_Id] = @Radix_DB_Id;
	
	ALTER TABLE [dbo].[FeeRule] CHECK CONSTRAINT [FK_FeeRule_Token];
	ALTER TABLE [dbo].[LiquidityPoolPart] CHECK CONSTRAINT [FK_LiquidityPoolPart_Token];
	ALTER TABLE [dbo].[TokenPrice] CHECK CONSTRAINT [FK_TokenPrice_Token];
	ALTER TABLE [dbo].[TokenPrice] CHECK CONSTRAINT [FK_TokenPrice_ReferenceToken];
	ALTER TABLE [dbo].[TreasuryToken] CHECK CONSTRAINT [FK_TreasuryToken_Token];
END

GO

ALTER TABLE [Token] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[TokenHistory]))
ALTER TABLE [FeeRule] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[FeeRuleHistory]))
ALTER TABLE [LiquidityPoolPart] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[LiquidityPoolPartHistory]))
ALTER TABLE [TokenPrice] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[TokenPriceHistory]))
ALTER TABLE [TreasuryToken] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[TreasuryTokenHistory]))

GO
-- 2024032401.sql
CREATE TABLE [LiquidityPoolType]
(
	[Id]										UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_LiquidityPoolType_Id] DEFAULT NEWID(),
	[Name]										NVARCHAR (250) NOT NULL,
	[ValidFrom]									DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]									DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_LiquidityPoolType] PRIMARY KEY ([Id]) WITH (FILLFACTOR = 80),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[LiquidityPoolTypeHistory]))
GO
CREATE CLUSTERED INDEX [ix_LiquidityPoolTypeHistory] ON [History].[LiquidityPoolTypeHistory]
	(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO
DECLARE @LiquidityPoolType_StandardPool UNIQUEIDENTIFIER = '340F05AE-C7A1-47FA-BE6E-9188CA2C93C0'
DECLARE @LiquidityPoolType_IndexPool UNIQUEIDENTIFIER = 'DD1A4758-74D5-459A-A0B3-0E0A49F2CE0A'
INSERT INTO [LiquidityPoolType]
		([Id], [Name])
	VALUES
		(@LiquidityPoolType_StandardPool, N'Standard Pool'),
		(@LiquidityPoolType_IndexPool, N'Index Pool')
GO
ALTER TABLE [LiquidityPool] ADD [LiquidityPoolType_Id] UNIQUEIDENTIFIER NULL;
GO
ALTER TABLE [LiquidityPool] ADD CONSTRAINT [FK_LiquidityPool_LiquidityPoolType] FOREIGN KEY ([LiquidityPoolType_Id]) REFERENCES [LiquidityPoolType] ([Id])
CREATE NONCLUSTERED INDEX [IX_LiquidityPool_LiquidityPoolTypeId] ON [LiquidityPool] ([LiquidityPoolType_Id])
GO
-- 2024032402.sql
ALTER TABLE [Package] ADD [Version] NVARCHAR (100) NULL;
GO
UPDATE [Package] SET [Version] = REPLACE(REPLACE(REPLACE(REPLACE([Name], N'PlanetManagement v', N''), N'PlanetSwap v', N''), N' (Stokenet)', N''), N' (Mainnet)', N'')
GO
ALTER TABLE [Package] ADD CONSTRAINT [UC_Package_PackageTypeId_Version] UNIQUE ([PackageType_Id], [Version])
GO
-- 2024032801.sql
ALTER TABLE LiquidityPoolPart ADD Vault NVARCHAR(50)
GO
UPDATE Package SET LastSyncTimeStamp = null, LastSyncTxId = null
GO
CREATE TABLE [Trade] (
	[Id] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_Trade_Id] DEFAULT NEWID(),
	[LiquidityPool_Id] UNIQUEIDENTIFIER NULL,
	[FromToken_Id] UNIQUEIDENTIFIER NULL,
	[ToToken_Id] UNIQUEIDENTIFIER NULL,
	[FromAmount] NVARCHAR(50),
	[ToAmount] NVARCHAR(50),
	[Transaction_Id] NVARCHAR(MAX) NOT NULL,
	[TimeStamp] DATETIME2 NULL,
	[TransactionTradeNumber] NVARCHAR(50) NULL,
	[ValidFrom]									DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]									DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_Trade] PRIMARY KEY ([Id]) WITH (FILLFACTOR = 80),
	CONSTRAINT [FK_LiquidityPool_Trade] FOREIGN KEY ([LiquidityPool_Id]) REFERENCES [LiquidityPool] ([Id]),
	CONSTRAINT [FK_FROMTOKEN_Trade] FOREIGN KEY ([FromToken_Id]) REFERENCES [Token] ([Id]),
	CONSTRAINT [FK_TOTOKEN_Trade] FOREIGN KEY ([ToToken_Id]) REFERENCES [Token] ([Id]),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[TradeHistory]))
CREATE NONCLUSTERED INDEX [ix_Trade_Id] ON [Trade] ([Id]) WITH (FILLFACTOR = 80)
GO
CREATE CLUSTERED INDEX [ix_TradeHistory] ON [History].[TradeHistory]
	(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO
-- 2024040601.sql
ALTER TABLE [LiquidityPoolPart] ALTER COLUMN [Vault] NVARCHAR(250) NULL
ALTER TABLE [Trade] ALTER COLUMN [Transaction_Id] NVARCHAR(250) NOT NULL
GO
-- 2024041401.sql
ALTER TABLE [LiquidityPosition] ADD [AccountAddress] NVARCHAR(250) NULL;
GO
-- 2024042201.sql
ALTER TABLE Package ADD 
	Trade_LastSyncTxId NVARCHAR(250),
	Trade_LastSyncTimestamp datetime2
Go
-- 2024042202.sql
DELETE FROM [Trade]
GO
UPDATE
	[Package]
SET
	LastSyncTxId = NULL,
	LastSyncTimestamp = NULL,
	Trade_LastSyncTxId = NULL,
	Trade_LastSyncTimestamp = NULL
WHERE
	LastSyncTxId IS NOT NULL
	OR LastSyncTimestamp IS NOT NULL
	OR Trade_LastSyncTxId IS NOT NULL
	OR Trade_LastSyncTimestamp IS NOT NULL
GO
-- 2024042401_Mainnet.sql
DECLARE @PackageType_PlanetSwap UNIQUEIDENTIFIER = 'AB541710-18FB-4F1B-925D-BB545B7B7F1B'

DECLARE @Package_PlanetSwap_v2_1_0 UNIQUEIDENTIFIER = 'E699BD4F-C964-4CA7-9C1B-7CC24930550A'
DECLARE @Package_PlanetSwap_v2_1_1 UNIQUEIDENTIFIER = 'A5719E60-5203-4B8C-B495-674A9F56DCAA'

INSERT INTO [Package]
		([Id], [Name], [Address], [Order], [PackageType_Id], [CreationDate], [Version])
	VALUES
		(@Package_PlanetSwap_v2_1_0, N'PlanetSwap v2.1.0 (Mainnet)', N'package_rdx1p499hn7svmsq4z6zzkfe76lxng2tstvc4u63xmrp2tjzmychr0u5f9', 5, @PackageType_PlanetSwap, GETDATE(), N'2.1.0'),
		(@Package_PlanetSwap_v2_1_1, N'PlanetSwap v2.1.1 (Mainnet)', N'package_rdx1phdw0xl30ltzsa80ayf8rc93ukcahh3udezuk5pj0jj0j74fzru2sp', 6, @PackageType_PlanetSwap, GETDATE(), N'2.1.1')
GO
-- 2024042402.sql
CREATE TABLE [TradeValue]
(
	[Id]						UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_TradeValue_Id] DEFAULT NEWID(),
	[Trade_Id]					UNIQUEIDENTIFIER NOT NULL,
	[ReferenceToken_Id]			UNIQUEIDENTIFIER NOT NULL,
	[Value]						VARCHAR (250) NOT NULL,
	[ValidFrom]					DATETIME2 GENERATED ALWAYS AS ROW START,
	[ValidTo]					DATETIME2 GENERATED ALWAYS AS ROW END,
	CONSTRAINT [PK_TradeValue] PRIMARY KEY ([Id]),
	CONSTRAINT [FK_TradeValue_Trade] FOREIGN KEY ([Trade_Id]) REFERENCES [Trade] ([Id]),
	CONSTRAINT [FK_TradeValue_ReferenceToken] FOREIGN KEY ([ReferenceToken_Id]) REFERENCES [Token] ([Id]),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[TradeValueHistory]))
CREATE NONCLUSTERED INDEX [IX_TradeValue_TradeId] ON [TradeValue] ([Trade_Id])
CREATE NONCLUSTERED INDEX [IX_TradeValue_ReferenceTokenId] ON [TradeValue] ([ReferenceToken_Id])
GO
CREATE CLUSTERED INDEX [ix_TradeValueHistory] ON [History].[TradeValueHistory]
	(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO