CREATE TABLE [LiquidityPoolStatus]
(
	[Id]							UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_LiquidityPoolStatus_Id] DEFAULT NEWID(),
	[Name]							NVARCHAR (250) NOT NULL,
	[ValidFrom]					DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]					DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_LiquidityPoolStatus] PRIMARY KEY ([Id]),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
)
 ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[LiquidityPoolStatusHistory]))
GO
CREATE CLUSTERED INDEX [ix_LiquidityPoolStatusHistory] ON [History].[LiquidityPoolStatusHistory]
	(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO
DECLARE @LiquidityPoolStatus_Active UNIQUEIDENTIFIER = '678B0DA6-31AD-499F-93BA-2E75064CECA2'
DECLARE @LiquidityPoolStatus_Inactive UNIQUEIDENTIFIER = 'C2D5F557-F24D-4F6E-B556-4D40A424486C'
INSERT INTO [LiquidityPoolStatus]
		([Id], [Name])
	VALUES
		(@LiquidityPoolStatus_Active, N'Active'),
		(@LiquidityPoolStatus_Inactive, N'Inactive')
GO
ALTER TABLE [LiquidityPool] ADD [LiquidityPoolStatus_Id] UNIQUEIDENTIFIER NULL
GO
ALTER TABLE [LiquidityPool] ADD CONSTRAINT [FK_LiquidityPool_LiquidityPoolStatus] FOREIGN KEY ([LiquidityPoolStatus_Id]) REFERENCES [LiquidityPoolStatus] ([Id])
GO
ALTER TABLE [LiquidityPool] SET (SYSTEM_VERSIONING = OFF);
GO
DECLARE @LiquidityPoolStatus_Active UNIQUEIDENTIFIER = '678B0DA6-31AD-499F-93BA-2E75064CECA2'
UPDATE [LiquidityPool] SET [LiquidityPoolStatus_Id] = @LiquidityPoolStatus_Active
UPDATE [History].[LiquidityPoolHistory] SET [LiquidityPoolStatus_Id] = @LiquidityPoolStatus_Active
GO
ALTER TABLE [LiquidityPool] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[LiquidityPoolHistory]));
GO
ALTER TABLE [LiquidityPool] ALTER COLUMN [LiquidityPoolStatus_Id] UNIQUEIDENTIFIER NOT NULL
GO
CREATE NONCLUSTERED INDEX [IX_LiquidityPool_LiquidityPoolStatusId] ON [LiquidityPool] ([LiquidityPoolStatus_Id])
GO
ALTER TABLE [LiquidityPoolPart] ADD [Weight] VARCHAR (250) NULL;
GO
ALTER TABLE [LiquidityPool] ADD [EnableWeightsChanging] BIT NULL;
GO
