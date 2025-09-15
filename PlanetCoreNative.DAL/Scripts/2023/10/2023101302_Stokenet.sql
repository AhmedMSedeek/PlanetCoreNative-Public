DECLARE @PackageType_PlanetManagement UNIQUEIDENTIFIER = 'D515CE20-6D5D-4214-9A24-F2342CDDF805'
DECLARE @PackageType_PlanetSwap UNIQUEIDENTIFIER = 'AB541710-18FB-4F1B-925D-BB545B7B7F1B'


DECLARE @PackagePlanetSwap_V1 UNIQUEIDENTIFIER = '33ECFB8E-8E44-4217-ABA3-97EE0AA2BEBD'
DECLARE @PackagePlanetManagement_V1 UNIQUEIDENTIFIER = '610C25E1-B14C-486A-B66F-05D760F77EBD'
DECLARE @Treasury_Treasury1 UNIQUEIDENTIFIER = 'E0536DC5-70BA-48E8-AFEB-57DD0C731BC0'
INSERT INTO [Package]
		([Id], [Name], [Address], [Order], [PackageType_Id], [CreationDate])
	VALUES
		(@PackagePlanetManagement_V1, N'PlanetManagement Version 1 (Stokenet)', N'package_tdx_2_1p5cd5m2qvyeqm28drkg8p5alfvjhxx0d9lq7jq7cwddphqtvedz6nr', 1, @PackageType_PlanetManagement, GETUTCDATE()),
		(@PackagePlanetSwap_V1, N'PlanetSwap Version 1 (Stokenet)', N'package_tdx_2_1ph2ppqxz5mxex0fcee0lmgmjdzc350e6csccwl7m3ec4tth7r88hkk', 2, @PackageType_PlanetSwap, GETUTCDATE())

INSERT INTO [Treasury]
		([Id], [Package_Id], [ComponentAddress], [Order], [CreationDate])
	VALUES
		(@Treasury_Treasury1, @PackagePlanetManagement_V1, 'component_tdx_2_1cp44te8geqq7fuzg6d0apsau7mjm76uae6qj3e34l3lnnx9pr3j98t', 1, GETDATE())
GO