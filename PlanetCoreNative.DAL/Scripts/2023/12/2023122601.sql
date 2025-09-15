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
