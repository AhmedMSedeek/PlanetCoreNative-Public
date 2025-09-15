import * as app from '../App_TS'
import Swal from 'sweetalert2'

$(document).ready(async function () {
    // debugger;
    let walletData = app.rdt.walletApi.getWalletData();
    if (walletData.accounts.length > 0) {
        await AttachEventsAsync(walletData);
    }
});
async function AttachEventsAsync(walletData) {
    var liquidityPoolId = $("#hdnLiquidityPoolId").val();
    var liquidityTypeId = $("#hdnLiquidityTypeId").val();
    var url = app.PlanetDEXConfig.ContextPath + "/Pools/GetUserPoolRoles";
    var data = {
        UserAddresses: [walletData.accounts[0].address],
        liquidityPoolId: liquidityPoolId
    };
    $.post(url, data)
        .done(async function (userPoolRolesResponse) {
            debugger;
            var divRemoveLiquidity = $("#divRemoveLiquidity");
            if (liquidityTypeId == app.PlanetDEXConfig.Keys.PoolLiquidityType.Private.Id) {
                if (userPoolRolesResponse.isPrivatePoolMember) {
                    divRemoveLiquidity.css("display", '');
                }
            }
            else {
                divRemoveLiquidity.css("display", '');
            }
            var url = app.PlanetDEXConfig.ContextPath + "/Pools/GetPoolMajorVersion";
            var data = { liquidityPoolId: liquidityPoolId };
            $.post(url, data)
                .done(async function (majorVersionResponse) {
                    document.getElementById('btnRemoveLiquidity').onclick = async function (this, event) {
                        event.preventDefault();
                        await SubmitTransactionAsync(walletData, userPoolRolesResponse, majorVersionResponse);
                    };
                });
            
        });
}
async function SubmitTransactionAsync(walletData, userPoolRolesResponse, majorVersionResponse) {
    debugger;
    var componentAddress = $("#hdnLiquidityPoolComponentAddress").val();
    var lpBadgeAddress = $("#hdnLPBadgeAddress").val();
    var lpBadgeId = $("#hdnLPPadgeId").val();
    var withdrawPercentage: number = +$("#inp_RemovePercentage").val();
    withdrawPercentage = withdrawPercentage / 100;

    var memberBadgeProofCreation = ``;
    if (userPoolRolesResponse.isPrivatePoolMember) {
        memberBadgeProofCreation = `CALL_METHOD Address("${app.accountAddress}") "create_proof_of_non_fungibles" Address("${userPoolRolesResponse.memberResourceAddress}") Array<NonFungibleLocalId>(NonFungibleLocalId("${userPoolRolesResponse.memberBadgeId}"));`;
    }

    var removePercentageInput;
    if (majorVersionResponse == 1) {
        removePercentageInput = `Decimal("${withdrawPercentage}")`
    }
    else {
        removePercentageInput = `Array<Tuple>(
                                Tuple(None, Decimal("${withdrawPercentage}"))
                            )`
    }

    var manifest = `
        ${memberBadgeProofCreation}

        CALL_METHOD Address("${walletData.accounts[0].address}") "withdraw_non_fungibles" Address("${lpBadgeAddress}") Array<NonFungibleLocalId>(NonFungibleLocalId("${lpBadgeId}"));
        TAKE_FROM_WORKTOP Address("${lpBadgeAddress}") Decimal("1") Bucket("lp_badge_bucket");

        CALL_METHOD
        Address("${componentAddress}")
        "remove_liquidity"
            Tuple
            (
                Bucket("lp_badge_bucket"),
                ${removePercentageInput}
            );

        CALL_METHOD
            Address("${walletData.accounts[0].address}")
            "deposit_batch"
            Expression("ENTIRE_WORKTOP");
    `;

    await app.SendManifestToWalletAsync(manifest, "/Liquidity/MyLiquidity");
}