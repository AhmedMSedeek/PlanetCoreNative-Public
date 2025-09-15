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