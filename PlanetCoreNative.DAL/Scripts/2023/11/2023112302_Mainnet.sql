UPDATE [Package] SET [Name] = N'PlanetManagement v1.0.0 (Mainnet)' WHERE [Id] = '19E3C7EC-E2B3-464F-9671-BBFB98D21357'
UPDATE [Package] SET [Name] = N'PlanetSwap v1.0.0 (Mainnet)' WHERE [Id] = '1B817435-E1A7-4E18-95F9-A02437EDF03E'
INSERT INTO [Package]
		([Id], [Name], [Address], [Order], [PackageType_Id], [CreationDate])
	VALUES
		('A1F22947-701E-47AA-A51E-17578FD75EA4', N'PlanetSwap v1.1.0 (Mainnet)', N'package_rdx1ph225nrudrq0a0w90y9jqu5ns6dwg305ac4t9ya3rkxza79xsp7thp', 3, 'AB541710-18FB-4F1B-925D-BB545B7B7F1B', GETUTCDATE())
GO