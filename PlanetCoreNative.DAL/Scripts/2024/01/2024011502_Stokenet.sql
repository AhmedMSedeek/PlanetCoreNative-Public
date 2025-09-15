DECLARE @Setting_GatewayURL UNIQUEIDENTIFIER = 'C482CB16-E41C-4ABF-9A6E-CBC9B88DB9F7'
DECLARE @Setting_NetworkId UNIQUEIDENTIFIER = 'E3A9314C-50DC-453C-BE48-37FBAFF04ED5'
DECLARE @Setting_ApplicationName UNIQUEIDENTIFIER = 'A5AB8698-283A-4157-9E96-370E36D2260A'
DECLARE @Setting_dAppId UNIQUEIDENTIFIER = '841BF21E-DBF8-414A-B40D-1B912BE80E75'
DECLARE @Setting_NetworkEnvironment UNIQUEIDENTIFIER = '9F5AF175-043E-431F-ADEE-C27CA540E6B8'

INSERT INTO [Setting]
		([Id], [Name], [Value])
	VALUES
		(@Setting_GatewayURL, N'GatewayURL', N'https://babylon-stokenet-gateway.radixdlt.com/'),
		(@Setting_NetworkId, N'NetworkId', N'2'),
		(@Setting_ApplicationName, N'ApplicationName', N'RadixPlanet DEX (Stokenet)'),
		(@Setting_dAppId, N'dAppId', N'account_tdx_2_128ly7s6494uasmggf9rxy6th2e6zu53hj7p0uxgq2ucdmzf43gqkus'),
		(@Setting_NetworkEnvironment, N'NetworkEnvironment', N'Stokenet')
GO

