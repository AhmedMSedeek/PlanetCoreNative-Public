DECLARE @PackageType_PlanetSwap UNIQUEIDENTIFIER = 'AB541710-18FB-4F1B-925D-BB545B7B7F1B'
DECLARE @Package_PlanetSwapV2 UNIQUEIDENTIFIER = '740453A8-8F98-48B0-AA19-898808632E5A'
INSERT INTO [Package]
		([Id], [Name], [Address], [Order], [PackageType_Id], [CreationDate], [Version])
	VALUES
		(@Package_PlanetSwapV2, N'PlanetSwap v2.0.0 (Stokenet)', N'package_tdx_2_1pke3f2t4jt2cuwteglva4geq74pfshjemxrrlzvc5lc3m8arkvywdh', 3, @PackageType_PlanetSwap, GETDATE(), N'2.0.0')
GO

