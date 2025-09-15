DECLARE @PackageType_PlanetSwap UNIQUEIDENTIFIER = 'AB541710-18FB-4F1B-925D-BB545B7B7F1B'

DECLARE @Package_PlanetSwap_v2_1_0 UNIQUEIDENTIFIER = 'E699BD4F-C964-4CA7-9C1B-7CC24930550A'
DECLARE @Package_PlanetSwap_v2_1_1 UNIQUEIDENTIFIER = 'A5719E60-5203-4B8C-B495-674A9F56DCAA'

INSERT INTO [Package]
		([Id], [Name], [Address], [Order], [PackageType_Id], [CreationDate], [Version])
	VALUES
		(@Package_PlanetSwap_v2_1_0, N'PlanetSwap v2.1.0 (Mainnet)', N'package_rdx1p499hn7svmsq4z6zzkfe76lxng2tstvc4u63xmrp2tjzmychr0u5f9', 5, @PackageType_PlanetSwap, GETDATE(), N'2.1.0'),
		(@Package_PlanetSwap_v2_1_1, N'PlanetSwap v2.1.1 (Mainnet)', N'package_rdx1phdw0xl30ltzsa80ayf8rc93ukcahh3udezuk5pj0jj0j74fzru2sp', 6, @PackageType_PlanetSwap, GETDATE(), N'2.1.1')
GO
