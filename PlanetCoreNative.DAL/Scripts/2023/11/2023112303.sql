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
