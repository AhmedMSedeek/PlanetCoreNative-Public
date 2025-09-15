CREATE TABLE [LiquidityPoolParticipantRole] (
	[Id] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_LiquidityPoolParticipantRole_Id] DEFAULT NEWID(),
	[Name] NVARCHAR(50) NULL,
	[ValidFrom]									DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]									DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_LiquidityPoolParticipantRole] PRIMARY KEY ([Id]) WITH (FILLFACTOR = 80),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[LiquidityPoolParticipantRoleHistory]))
GO
CREATE CLUSTERED INDEX [ix_LiquidityPoolParticipantRoleHistory] ON [History].[LiquidityPoolParticipantRoleHistory]
	(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO

INSERT INTO [LiquidityPoolParticipantRole] ([Id], [Name])
VALUES
('c51d1b2f-0bc9-47d0-be2d-df3688915d51', 'Pool Member'),
('fba34816-61ca-4af3-b666-0d8e7c7a72c0', 'Pool Manager')
GO

CREATE TABLE [LiquidityPoolParticipant] (
	[Id] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_LiquidityPoolParticipant_Id] DEFAULT NEWID(),
	[LiquidityPool_Id] UNIQUEIDENTIFIER NOT NULL,
	[LiquidityPoolParticipantRole_Id] UNIQUEIDENTIFIER NOT NULL,
	[BadgeId] NVARCHAR(250) NOT NULL,
	[AccountAddress] NVARCHAR(250) NULL,
	[ValidFrom]									DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]									DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_LiquidityPoolParticipant] PRIMARY KEY ([Id]) WITH (FILLFACTOR = 80),
	CONSTRAINT [FK_LiquidityPoolPaticipant_LiquidityPool] FOREIGN KEY ([LiquidityPool_Id]) REFERENCES [LiquidityPool] ([Id]),
	CONSTRAINT [FK_LiquidityPoolPaticipant_LiquidityPoolParticipantRole] FOREIGN KEY ([LiquidityPoolParticipantRole_Id]) REFERENCES [LiquidityPoolParticipantRole] ([Id]),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
) ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[LiquidityPoolParticipantHistory]))
CREATE NONCLUSTERED INDEX [IX_LiquidityPoolParticipant_LiquidityPoolId] ON [LiquidityPoolParticipant] ([LiquidityPool_Id]) WITH (FILLFACTOR = 80)
CREATE NONCLUSTERED INDEX [IX_LiquidityPoolParticipant_LiquidityPoolParticipantRoleId] ON [LiquidityPoolParticipant] ([LiquidityPoolParticipantRole_Id]) WITH (FILLFACTOR = 80)
GO
CREATE CLUSTERED INDEX [ix_LiquidityPoolParticipantHistory] ON [History].[LiquidityPoolParticipantHistory]
	(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO