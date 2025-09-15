CREATE TABLE [TokenPriceCalculationStage]
(
	[Id]						UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_TokenPriceCalculationStage_Id] DEFAULT NEWID(),
	[Name]						NVARCHAR (250) NOT NULL,
	[ValidFrom]					DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
	[ValidTo]					DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
	CONSTRAINT [PK_TokenPriceCalculationStage] PRIMARY KEY ([Id]),
	PERIOD FOR SYSTEM_TIME ([ValidFrom], [ValidTo])
)
 ON [Primary] WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [History].[TokenPriceCalculationStageHistory]))
GO
CREATE CLUSTERED INDEX [ix_TokenPriceCalculationStageHistory] ON [History].[TokenPriceCalculationStageHistory]
	(
		[ValidTo] ASC,
		[ValidFrom] ASC
	) WITH (DROP_EXISTING = ON) ON [History]
GO
DECLARE @TokenPriceCalculationStage_Transition UNIQUEIDENTIFIER = 'D4B8A41A-3D5A-453A-97DC-C54B64568CF0'
DECLARE @TokenPriceCalculationStage_Final UNIQUEIDENTIFIER = '7467602F-6C0A-4053-9A6D-656F80AC3F0F'
INSERT INTO [TokenPriceCalculationStage]
		([Id], [Name])
	VALUES
		(@TokenPriceCalculationStage_Transition, N'Transitional'),
		(@TokenPriceCalculationStage_Final, N'Final')
GO