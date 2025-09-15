import * as app from '../App_TS'
$(document).ready(async function () {
    let walletData = app.rdt.walletApi.getWalletData();
    if (walletData.accounts.length > 0) {
        await LoadLiquidityPositionsAsync(walletData);
    }
});
async function LoadLiquidityPositionsAsync(walletData) {
    var url = app.PlanetDEXConfig.ContextPath + "/Liquidity/MyLiquidityPartial";
    var data = { UserAddresses: [walletData.accounts[0].address] };
    $.post(url, data)
        .done(async function (response) {
            $("#divContent").html(response);
            await AttachEventsAsync();
        });
};
async function AttachEventsAsync() {
    debugger;
    await AttachLMRewardsEventsAsync();
    await AttachWithdrawCollectedFeesEventsAsync();
};
async function AttachLMRewardsEventsAsync() {
    var items = $("[data-lmrewards]");
    $.each(items, function (index, item) {
        debugger;
        var itemObject = $("#" + item.id);
        itemObject.on("click", async function () {
            debugger;
            var componentAddress = itemObject.data("componentaddress");
            var lpBadgeId = itemObject.data("lpbadgeid");
            var lpBadgeAddress = itemObject.data("lpbadgeaddress");
            var liquidityTypeId = itemObject.data("liquiditytypeid");
            var memberProof = ``;
            if (liquidityTypeId == app.PlanetDEXConfig.Keys.PoolLiquidityType.Private.Id) {
                var memberBadgeAddress = itemObject.data("memberbadgeaddress");
                var memberBadgeId = itemObject.data("memberbadgeid");

                memberProof = `CALL_METHOD Address("${app.accountAddress}") "create_proof_of_non_fungibles" Address("${memberBadgeAddress}") Array<NonFungibleLocalId>(NonFungibleLocalId("${memberBadgeId}"));`;
            }
            var manifest = `
            ${memberProof}

            CALL_METHOD Address("${app.accountAddress}") "create_proof_of_non_fungibles" Address("${lpBadgeAddress}") Array<NonFungibleLocalId>(NonFungibleLocalId("${lpBadgeId}"));
            POP_FROM_AUTH_ZONE Proof("lp_badge_proof");

            CALL_METHOD
                Address("${componentAddress}")
                "withdraw_liquidity_mining_rewards"
                    Tuple
                    (
                        Proof("lp_badge_proof")
                    );
        
            CALL_METHOD
                Address("${app.accountAddress}")
                "deposit_batch"
                Expression("ENTIRE_WORKTOP");
            `;

            await app.SendManifestToWalletAsync(manifest, null);
        });

    });
};
async function AttachWithdrawCollectedFeesEventsAsync() {
    var items = $("[data-withdrawcollectedfees]");
    $.each(items, function (index, item) {
        debugger;
        var itemObject = $("#" + item.id);
        itemObject.on("click", async function () {
            debugger;
            var componentAddress = itemObject.data("componentaddress");
            var lpBadgeId = itemObject.data("lpbadgeid");
            var lpBadgeAddress = itemObject.data("lpbadgeaddress");
            var liquidityTypeId = itemObject.data("liquiditytypeid");
            var memberProof = ``;
            debugger;
            if (liquidityTypeId == app.PlanetDEXConfig.Keys.PoolLiquidityType.Private.Id) {
                var memberBadgeAddress = itemObject.data("memberbadgeaddress");
                var memberBadgeId = itemObject.data("memberbadgeid");

                memberProof = `CALL_METHOD Address("${app.accountAddress}") "create_proof_of_non_fungibles" Address("${memberBadgeAddress}") Array<NonFungibleLocalId>(NonFungibleLocalId("${memberBadgeId}"));`;
            }
            var manifest = `
            ${memberProof}

            CALL_METHOD Address("${app.accountAddress}") "create_proof_of_non_fungibles" Address("${lpBadgeAddress}") Array<NonFungibleLocalId>(NonFungibleLocalId("${lpBadgeId}"));
            POP_FROM_AUTH_ZONE Proof("lp_badge_proof");

            CALL_METHOD
                Address("${componentAddress}")
                "withdraw_collected_fees"
                    Tuple
                    (
                        Proof("lp_badge_proof")
                    );
        
            CALL_METHOD
                Address("${app.accountAddress}")
                "deposit_batch"
                Expression("ENTIRE_WORKTOP");
            `;

            await app.SendManifestToWalletAsync(manifest, null);
        });

    });
};
