import * as app from '../App_TS'
$(document).ready(async function () {
    let walletData = app.rdt.walletApi.getWalletData();
    if (walletData.accounts.length > 0) {
        await HandleUserRolesAsync(walletData);
    }
});
async function HandleUserRolesAsync(walletData) {
    var liquidityPoolId = $("#hdnLiquidityPoolId").val();
    var liquidityTypeId = $("#hdnLiquidityTypeId").val();
    var poolComponentAddress = $("#hdnLiquidityPoolComponentAddress").val();
    var url = app.PlanetDEXConfig.ContextPath + "/Pools/GetUserPoolRoles";
    var data = {
        UserAddresses: [walletData.accounts[0].address],
        liquidityPoolId: liquidityPoolId
    };
    $.post(url, data)
        .done(async function (response) {
            if (response.isPrivatePoolManager) {
                var divCreateMemberBadge = $("#div_CreateMemberBadge");
                divCreateMemberBadge.css("display", '');
                await AttachCreateMemberBadgeEventAsync(poolComponentAddress, response.managerResourceAddress, response.managerBadgeId);

                var divWithdrawManagerFees = $("#div_WithdrawManagerFees");
                divWithdrawManagerFees.css("display", '');
                await AttachWithdrawManagerFeesEventAsync(poolComponentAddress, response.managerResourceAddress, response.managerBadgeId);
            }
            if (liquidityTypeId == app.PlanetDEXConfig.Keys.PoolLiquidityType.Public.Id || response.isPrivatePoolMember) {
                var divAddLiquidity = $("#div_AddLiquidity");
                divAddLiquidity.css("display", '');
            }
        });
};
async function AttachCreateMemberBadgeEventAsync(poolComponentAddress, managerResourceAddress, managerBadgeId) {
    var btnObject = $("#btn_CreateMemberBadge");
    btnObject.on("click", async function () {
        var manifest = `
            CALL_METHOD Address("${app.accountAddress}") "create_proof_of_non_fungibles" Address("${managerResourceAddress}") Array<NonFungibleLocalId>(NonFungibleLocalId("${managerBadgeId}"));

            CALL_METHOD
                Address("${poolComponentAddress}")
                "create_member_badge"
                    Tuple
                    (
            
                    );
        
            CALL_METHOD
                Address("${app.accountAddress}")
                "deposit_batch"
                Expression("ENTIRE_WORKTOP");
            `;

        await app.SendManifestToWalletAsync(manifest, null);
    });
};
async function AttachWithdrawManagerFeesEventAsync(poolComponentAddress, managerResourceAddress, managerBadgeId) {
    var btnObject = $("#btn_WithdrawManagerFees");
    btnObject.on("click", async function () {
        var manifest = `
            CALL_METHOD Address("${app.accountAddress}") "create_proof_of_non_fungibles" Address("${managerResourceAddress}") Array<NonFungibleLocalId>(NonFungibleLocalId("${managerBadgeId}"));

            CALL_METHOD
                Address("${poolComponentAddress}")
                "withdraw_manager_collected_fees"
                    Tuple
                    (
            
                    );
        
            CALL_METHOD
                Address("${app.accountAddress}")
                "deposit_batch"
                Expression("ENTIRE_WORKTOP");
            `;

        await app.SendManifestToWalletAsync(manifest, null);
    });
};