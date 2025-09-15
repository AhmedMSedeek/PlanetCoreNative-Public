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
