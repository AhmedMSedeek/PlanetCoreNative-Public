
SELECT
	--[LiquidityPool].[Name],
	--[Token].[Name],
	SUM(
		CONVERT(DECIMAL(38, 18), [LiquidityPoolPart].[Amount])
		* CONVERT(DECIMAL(38, 18), [LiquidityPosition].[LPAmount]) / CONVERT(DECIMAL(38, 18), [LiquidityPool].[TotalLPAmount])
		--* CONVERT(DECIMAL(38, 18), [TokenPrice].[Price])
	)
	--SUM(CONVERT(DECIMAL(38, 18), [LiquidityPoolPart].[Amount]) * CONVERT(DECIMAL(38, 18), [LiquidityPosition].[LPAmount]) / CONVERT(DECIMAL(38, 18), [LiquidityPool].[TotalLPAmount]))
FROM
	[LiquidityPool]
	INNER JOIN [LiquidityPosition] ON [LiquidityPool].[Id] = [LiquidityPosition].[LiquidityPool_Id]
	INNER JOIN [LiquidityPoolPart] ON [LiquidityPool].[Id] = [LiquidityPoolPart].[LiquidityPool_Id]
	INNER JOIN [Token] ON [LiquidityPoolPart].[Token_Id] = [Token].[Id]
	--INNER JOIN [TokenPrice]
	--	ON
	--		[Token].[Id] = [TokenPrice].[Token_Id]

			--AND [TokenPrice].[ReferenceToken_Id] ='42ECF2C1-7BF6-4481-8EA2-F94F63F8FEAE'		-- USD


			--AND [TokenPrice].[PriceSource_Id] = 'D9A036D2-5554-40AD-B418-AD518E6C712B'			-- Multi-Source
			--AND [TokenPrice].[TokenPriceCalculationMethod_Id] = '5929ABE1-39FA-4557-B253-371AE7730FC5'	-- Indirect
			
			
			
			--AND [TokenPrice].[ReferenceToken_Id] ='322A6D21-80F6-42E4-ACBB-6D856AD18FB1'		-- Radix
			--AND
			--(
			--	[TokenPrice].[TokenPriceCalculationMethod_Id] = '07D91A2F-6A56-443B-951B-C10EB56282A2'	-- Prices Averaging
			--	OR
			--	[TokenPrice].[TokenPriceCalculationMethod_Id] = 'D7F72F64-16CC-40A5-BEAC-D754046B1352'	-- Remote Source Querying
			--)
WHERE
	 [LiquidityPoolPart].[LiquidityPoolPartType_Id] = '88ADDE73-2239-406A-9465-B2C6D59CD4F0'		-- Liquidity
	AND [LiquidityPoolPart].[Token_Id] = '98A6433C-1BF2-4FDF-97F2-AC4C643F3E8A'					-- Planet
	AND [LiquidityPosition].[AccountAddress] = 'account_rdx12yrq2xzyr6n0fjkddhpe802cccvtg6yns90rsgfwy5246yladtc39q'
	--[LiquidityPosition].[LPBadgeId] IN
	--(
	--	'{cfdda881ba0ba959-91381a7b0e624b51-debceb350ab87c2c-26a586efd17b215e}',
	--	'{736ca83540327622-aa890d58b08881ab-81561134a2915b22-e72ccc56e30676eb}',
	--	'{848da7adb1b7add4-2607bdf7b77c45ac-557a1b1b8b764a47-0660882d34ef6d78}',
	--	'{18de379a83c61050-d23e925d384d3d3d-4c76a791b6a754fa-347d8fb6e25e9123}',
	--	'{48fb12116ef87406-50c3b6cdbd524580-3429e270b4e2332d-b8139a25c8406de9}',
	--	'{e28835132eb57de9-4447d13f564bbe71-1d489545b5d6e08f-fc743f6e5ebdb509}',
	--	'{77100ffdfe2df80c-b08ed380724133fd-e624fd3b8a45aa1d-6a6ecbf1c3345f86}',
	--	'{79b193ee8c21a91c-54c1e76ab9921c0e-709546121feb72b9-d2593fd3ab69b01e}',
	--	'{240a3ef5d23b59fa-5205e34f82089cd2-971de6d222411e64-6ded1cf8f0c23653}',
	--	'{5f037b3bace80e81-6c650f55322e1fd0-6245cd5c02091149-4fce71d6eaa54f6c}',
	--	'{133e5a88c9c9deba-019eb1c0da2d7485-a08478fdabb42da5-78d77a3952c89439}',
	--	'{20230e628194ee21-d94b0594d865567d-003fba11d7a64e69-258e9df9180013f9}',
	--	'{c448fcf287e9ec84-23c2269f7a665466-4fdd77995b7b1386-48242af1fe5c0cc7}',
	--	'{847226818abbfa45-0d30cc3ad03ee2da-9e347b7b51e5ae54-e7924046523f64dc}',
	--	'{5c61e63ebe989d55-d4def95d611fa4b5-68e258480aca6bb4-7e4b67ac098b8cc8}',
	--	'{8bfd9d7c1217a3ee-b6cef3e2d3eef55f-852c10140f89d33b-052d8e1baaa63170}',
	--	'{79e34fdd6a3ca0f1-864ecaac6b8f2196-597a74d744f3316e-9304ee61012e2332}',
	--	'{6d37b663ec1c751f-f70663977e32a994-85a81030026aea96-c15a2d0f5aa306ca}',
	--	'{135bf25444be6128-e6567200e51d959b-262a837e6d519fd6-202af162ee003c39}',
	--	'{3eb03b6a41805c2a-7170333b25a784ad-f7fd21b0c106c2f3-d5c9cf22463d1b2d}',
	--	'{52ffb89d9c21d6d6-ab7d42d3930beac0-21d1ed378c2e0211-8fdd4812556bc895}',
	--	'{1efc2519d1444416-d5db44e557a1b825-c2dd3dc5ce50524a-f72f861e9c2a10e9}',
	--	'{4453e2a203bafa1e-482f5e0b4ce219a4-fcf2aef4d8024fa5-5858a5e75c94db6d}',
	--	'{0244b3dbd4f593c3-d8f63c2c47bbbaa5-a6099f76b3817b7d-dc3aafdbf35ab821}',
	--	'{3493b16be5c65dff-0056a80bbee0a40c-79f9b61e38cd63ca-380fb695002d8750}',
	--	'{a8f787f36db43c69-28301d4710230a4e-5bf9a95757800cd6-fe0bb9dccf72e361}',
	--	'{9276c3ceff218342-dfa2cc705cc9bca7-6b84939e04010f75-10481977953de5f0}',
	--	'{cdd0239230d9e699-67ba519729721da5-a295e9fb60ec9d9e-e5bf20cba97efe32}',
	--	'{f27f0ecffd3e545f-34ba5e320ea3d534-d868a5e2f2077239-cef8fb2dc8506019}',
	--	'{34728b59da4df997-820cc5adb2f21c2f-9631bdc44479efd9-84ea2fae8591a101}',
	--	'{d95870c653a40509-05a8795a0c50685b-5fb1b6caa985f7e0-50faaf4c233d37cf}',
	--	'{7ee943aa2aea3684-6023a90199fc34cf-008c032a51c87539-25c9fae5ac883513}',
	--	'{fd9dc19badd6b7e4-8ca7fcda4ab40e1a-b96f6fdb5cffb78a-0b05c337e4918b03}',
	--	'{bbb288828dc909fb-8684aea3965ea9a2-d5eabac8324790f5-b5bd50fc3f3f5840}',
	--	'{4a997052dcf145c1-f0318118b0bce462-328ffed99be2eb33-32af84250e41339f}',
	--	'{8700ee0199a092a3-a0cdb42a5609acfe-f6731282cf02bfdf-2cfda41c43c7113a}',
	--	'{9b68671bcae4de2a-1508777c550449ea-54ea1ef1b5e6639c-d41b7ce0ea22028d}',
	--	'{8932fe966c88fb7c-a91ec88265260847-1be0c57c703d8060-bc5507aa1894aa41}',
	--	'{ab9a955b7473e64f-16cacdbb47ffc29f-dcc055b5136a4ebf-96b45e3d70d5ff50}',
	--	'{3b58a1456edb2b65-96a964377e2ccf24-ddced92cd2ca8401-47722a4079b95e55}',
	--	'{033a983ec6f407ff-1f211edcd0b624e1-e828da5f4087c223-92845bd87109859a}',
	--	'{00bc35f3aeea6836-6f7d469297cf6214-a796a4eb8f44b694-4d0f19c85e53bddb}',
	--	'{4333a1c35a737ea8-0082a06950a525ee-226ef504dd7824b9-5f63cfcaaf7936c3}',
	--	'{2063f4b551ea02ac-284f988ce53308b3-269bdd0eabe9d358-a095777ec2eaba4d}',
	--	'{0a118a8804bc37c8-5b2891614a61152f-04b4047348f794ca-fe48632d086dcb38}',
	--	'{852be71397438d78-f3f698ca503e2d7f-6e9a392737c545fe-b4723b5e05e7f565}',
	--	'{ab540ce5aebc4c85-6ed5d7c7c658c235-d1ea19c6b8f2d55e-063c8b9794c70f58}',
	--	'{3e19307c3d67aadd-b434f48da7fcd59b-af454e3a6ec27e41-5629cd91bcc73c1f}',
	--	'{a5063d5410d18cc2-0e68e09c5fdad32f-c01567c68f4104ab-a70339494fecbe36}',
	--	'{e30337e3a9091216-6f693e0db951594b-cdd5428e9cc64bc8-86af5e27f1b50d03}',
	--	'{40614d4641104921-530c1fd9ab553f1b-c0f4752cf256e041-d219efd82cc93b8e}',
	--	'{4bfaea80d40147a2-3edda78b3e50c9c5-f1b7e518f9437e39-cd9c079ae9677132}',
	--	'{ca8cadea347d1a8e-0f0dccb15db3eb0e-17382d777d389db6-436eb604e2f02c90}',
	--	'{325403a667200d3a-2172b2a76ef02312-11593a5f9bb5f414-9ce04dabd171a7c6}',
	--	'{c5e91df32ef589cb-4aea65f1dd6e3518-b7de2e8b10fdc5ad-870ad5ba9ba2a956}',
	--	'{2d207cdae4dc625e-2c963d202f24d0cd-a36cc398beccc4fe-e5916a1148ae48ff}',
	--	'{7880029b1833e191-778519cf419847dc-00e05502ea95b4e8-01f2caf4ec383b84}',
	--	'{2b4b9d594ae15aca-3d662b6adadb328a-2da2505be8d5ecd5-765aa8a4a2b36010}',
	--	'{7f73265d15005217-641835a0e9672179-2749049e9200d100-88e6369c34ed6194}',
	--	'{07826e5095416bd0-16519f97306d7fb3-07f936b326ee6c44-8e61d17f47e429cf}',
	--	'{c3c3dc560d086c0b-2df9aeca460fab67-23d6ecfaa07387ac-5ec61f2097b287fa}',
	--	'{91577b1cf73d7c9f-31ea71ed27f46e71-d6b363a317afb315-dc204726fcdb8063}',
	--	'{bca0addd9ad52a1f-bdf6daa201d2c862-b38a731a0d2da153-1304c42d407ef546}',
	--	'{d0696e091a065f9b-d2c86287c7ce5555-b3c08254e52e235e-0e8359a3a747fbba}',
	--	'{061a15ebdc28df55-853f03b3e7a34ae6-f1681327f2579642-402afc0c80e7a77c}'
	--)
--GROUP BY
	--[LiquidityPool].[Name]
--	[Token].[Name]
ORDER BY
	SUM(
		CONVERT(DECIMAL(38, 18), [LiquidityPoolPart].[Amount])
		* CONVERT(DECIMAL(38, 18), [LiquidityPosition].[LPAmount]) / CONVERT(DECIMAL(38, 18), [LiquidityPool].[TotalLPAmount])
		--* CONVERT(DECIMAL(38, 18), [TokenPrice].[Price])
	) DESC
