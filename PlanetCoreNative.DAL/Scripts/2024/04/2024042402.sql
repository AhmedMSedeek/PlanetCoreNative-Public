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