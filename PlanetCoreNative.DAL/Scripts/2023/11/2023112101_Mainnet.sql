DECLARE @PackageType_PlanetManagement UNIQUEIDENTIFIER = 'D515CE20-6D5D-4214-9A24-F2342CDDF805'
DECLARE @PackageType_PlanetSwap UNIQUEIDENTIFIER = 'AB541710-18FB-4F1B-925D-BB545B7B7F1B'


DECLARE @PackagePlanetSwap_V1 UNIQUEIDENTIFIER = '1B817435-E1A7-4E18-95F9-A02437EDF03E'
DECLARE @PackagePlanetManagement_V1 UNIQUEIDENTIFIER = '19E3C7EC-E2B3-464F-9671-BBFB98D21357'
DECLARE @Treasury_Treasury1 UNIQUEIDENTIFIER = 'A7D927C5-E32F-483F-BE38-85E77CE4E96A'
INSERT INTO [Package]
		([Id], [Name], [Address], [Order], [PackageType_Id], [CreationDate])
	VALUES
		(@PackagePlanetManagement_V1, N'PlanetManagement Version 1 (Mainnet)', N'package_rdx1p5pygs2cg5lmsgj0kuer2m2uezqzwxuxrlpwr54r9mdfv3h23vyy46', 1, @PackageType_PlanetManagement, GETUTCDATE()),
		(@PackagePlanetSwap_V1, N'PlanetSwap Version 1 (Mainnet)', N'package_rdx1p5cslsn0vvz7zkfkknq4297a3hudg9v9ey9e5nf6vle6c23wdfgk74', 2, @PackageType_PlanetSwap, GETUTCDATE())

INSERT INTO [Treasury]
		([Id], [Package_Id], [ComponentAddress], [Order], [CreationDate])
	VALUES
		(@Treasury_Treasury1, @PackagePlanetManagement_V1, 'component_rdx1cr4f7ld70t5lnex98tzlvu8672hqm6avwg6de82wh9l93fca5lanh3', 1, GETDATE())
GO