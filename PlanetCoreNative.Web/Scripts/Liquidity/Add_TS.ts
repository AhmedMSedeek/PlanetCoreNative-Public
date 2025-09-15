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
            var divAddLiquidity = $("#divAddLiquidity");
            if (liquidityTypeId == app.PlanetDEXConfig.Keys.PoolLiquidityType.Private.Id) {
                if (userPoolRolesResponse.isPrivatePoolMember) {
                    divAddLiquidity.css("display", '');
                }
            }
            else {
                divAddLiquidity.css("display", '');
            }
            var url = app.PlanetDEXConfig.ContextPath + "/Pools/GetPoolMajorVersion";
            var data = { liquidityPoolId: liquidityPoolId };
            $.post(url, data)
                .done(async function (majorVersionResponse) {
                    document.getElementById('btnAddLiquidity').onclick = async function (this, event) {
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
    var manifest = '';
    var items = $("[data-tokenid]");
    var liquidityIndex = 0;
    $.each(items, function (index, item) {
        var itemObject = $("#" + item.id);
        var tokenResourceAddress = itemObject.data("tokenid");
        var tokenLiquidityAmount = itemObject.val();
        manifest = manifest + `
            CALL_METHOD Address("${walletData.accounts[0].address}") "withdraw" Address("${tokenResourceAddress}") Decimal("${tokenLiquidityAmount}");
            TAKE_FROM_WORKTOP Address("${tokenResourceAddress}") Decimal("${tokenLiquidityAmount}") Bucket("bucket${liquidityIndex}");
        `;
        liquidityIndex += 1;
    });
    var lpBadgeProofCreation;
    var lpBadgeProof;
    if (lpBadgeId == "") {
        lpBadgeProofCreation = "";
        lpBadgeProof = "None";
    }
    else {
        lpBadgeProofCreation = `
            CALL_METHOD Address("${walletData.accounts[0].address}") "create_proof_of_non_fungibles" Address("${lpBadgeAddress}") Array<NonFungibleLocalId>(NonFungibleLocalId("${lpBadgeId}"));
            POP_FROM_AUTH_ZONE Proof("lp_badge_proof");
        `;
        lpBadgeProof = "Some(Proof(\"lp_badge_proof\"))";
    }

    var memberBadgeProofCreation = ``;
    if (userPoolRolesResponse.isPrivatePoolMember) {
        memberBadgeProofCreation = `CALL_METHOD Address("${app.accountAddress}") "create_proof_of_non_fungibles" Address("${userPoolRolesResponse.memberResourceAddress}") Array<NonFungibleLocalId>(NonFungibleLocalId("${userPoolRolesResponse.memberBadgeId}"));`;
    }

    var buckets = '';
    var bucketsArray = '';
    if (majorVersionResponse == 1) {
        for (var i = 0; i < liquidityIndex; i++) {
            buckets = buckets + `, Bucket("bucket${i}")`
        }
        buckets = buckets.replace(", ", "");
        bucketsArray = `Array<Bucket>(${buckets})`;
    }
    else {
        for (var i = 0; i < liquidityIndex; i++) {
            buckets = buckets + `, Tuple(Bucket("bucket${i}"), None)`
        }
        buckets = buckets.replace(", ", "");
        bucketsArray = `Array<Tuple>(${buckets})`;
    }
    manifest = manifest + `
        ${memberBadgeProofCreation}

        ${lpBadgeProofCreation}

        CALL_METHOD
            Address("${componentAddress}")
            "add_liquidity"
                Tuple
                (
                    ${bucketsArray},
                    ${lpBadgeProof}
                );

        CALL_METHOD
            Address("${app.accountAddress}")
            "deposit_batch"
            Expression("ENTIRE_WORKTOP");
    `;

    await app.SendManifestToWalletAsync(manifest, "/Pools");
}