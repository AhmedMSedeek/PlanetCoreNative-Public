ALTER TABLE [Package] ADD [Version] NVARCHAR (100) NULL;
GO
UPDATE [Package] SET [Version] = REPLACE(REPLACE(REPLACE(REPLACE([Name], N'PlanetManagement v', N''), N'PlanetSwap v', N''), N' (Stokenet)', N''), N' (Mainnet)', N'')
GO
ALTER TABLE [Package] ADD CONSTRAINT [UC_Package_PackageTypeId_Version] UNIQUE ([PackageType_Id], [Version])
GO