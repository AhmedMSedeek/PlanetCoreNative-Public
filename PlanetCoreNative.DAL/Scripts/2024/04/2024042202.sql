DELETE FROM [Trade]
GO
UPDATE
	[Package]
SET
	LastSyncTxId = NULL,
	LastSyncTimestamp = NULL,
	Trade_LastSyncTxId = NULL,
	Trade_LastSyncTimestamp = NULL
WHERE
	LastSyncTxId IS NOT NULL
	OR LastSyncTimestamp IS NOT NULL
	OR Trade_LastSyncTxId IS NOT NULL
	OR Trade_LastSyncTimestamp IS NOT NULL
GO
