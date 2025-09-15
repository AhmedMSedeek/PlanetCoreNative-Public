import * as app from '../App_TS'
import * as models from '../Models_TS'
import Swal from 'sweetalert2'
$(document).ready(async function () {
    // debugger;
    await AttachEvents();
    app.rdt.walletApi.walletData$.subscribe(async (walletData) => {
        await FillTokensSelects(true, true, null);
    });
});
async function AttachEvents() {
    await AttachInitialLiquidityEvents();
    await AttachFeeRulesEvents();
    //$('#btnCreate').click(Submit_Click);
    document.getElementById('btnCreate').onclick = async function (this, ev) { await Submit_Click(this, ev); }
    //$("#CreateForm").validate({
    //        // debugger;
    //    //submitHandler: function (form) {
    //    //    // do other things for a valid form
    //    //    form.submit();
    //    //}
    //});
}
async function AttachInitialLiquidityEvents() {
    $('#btnAddInitialLiquidityItem').click(async function (sender, event) {
        await RefreshInitialLiquidityBulk(true, null);
    });
    $('[data-action="RemoveInitialLiquidityItem"]').each(function () {
        var $this = $(this);
        var removeIndex = $this.val();
        $this.click(async function (sender, event) {
            await RefreshInitialLiquidityBulk(null, removeIndex);
        });
    });
};
async function RefreshInitialLiquidityBulk(addItem, removeItemIndex) {
    var model = models.CollectModelList("divInitialLiquidity", "Input.InitialLiquidity");
    var url = app.PlanetDEXConfig.ContextPath + "/Pools/Create_InitialLiquidityRefresh";
    var data = { model: model, addItem: addItem, removeItem: removeItemIndex };
    $.post(url, data)
        .done(async function (response) {
            $("#divInitialLiquidity").html(response);
            await AttachInitialLiquidityEvents();
            await FillTokensSelects(true, false, null);
            if (removeItemIndex != null)
                model.splice(removeItemIndex, 1);
            var selects = $("select.tokens-select-liquidity");
            $.each(model, function (index, item) {
                if (item.ResourceAddress != "") {
                    $(selects[index]).val(item.ResourceAddress).change();
                }
            });
        });
};
async function AttachFeeRulesEvents() {
    // debugger;
    $('#btnAddFeeRule').click(async function (sender, event) {
        await RefreshFeeRulesBulk(true, null);
    });
    // debugger;
    $('.ruletype-select').each(function (index, item) {
        // debugger;
        $(item).change(async function (sender, event) {
            // debugger;
            var div = $(this).parents('[id^="divFeeRules_"]')[0];
            await RefreshFeeRule(div);
        });
    });
    $('[data-action="RemoveFeeRule"]').each(function (index, item) {
        var $this = $(this);
        var removeIndex = $this.val();
        $this.click(async function (sender, event) {
            await RefreshFeeRulesBulk(null, removeIndex);
        });
    });
};
async function RefreshFeeRulesBulk(addItem, removeItemIndex) {
    var model = models.CollectModelList("divFeeRules", "Input.FeeRules");
    var url = app.PlanetDEXConfig.ContextPath + "/Pools/Create_FeeRulesRefresh";
    var data = { model: model, addItem: addItem, removeItem: removeItemIndex };
    $.post(url, data)
        .done(async function (response) {
            $("#divFeeRules").html(response);
            await AttachFeeRulesEvents();
            await FillTokensSelects(false, true, null); if (removeItemIndex != null)
                model.splice(removeItemIndex, 1);
            var selects = $("select.tokens-select-feerule");
            $.each(model, function (index, item) {
                if (item.ResourceAddress != "") {
                    $(selects[index]).val(item.ResourceAddress).change();
                }
            });
        });
};
async function RefreshFeeRule(div) {
    var model = models.CollectModel(div, "Input.FeeRules");
    var itemIndex = $('#' + div.id).data("index");
    var url = app.PlanetDEXConfig.ContextPath + "/Pools/Create_FeeRuleRefresh";
    var data = { model: model, itemIndex: itemIndex };
    $.post(url, data)
        .done(async function (response) {
            $("#" + div.id).html(response);
            await AttachFeeRulesEvents();
            await FillTokensSelects(false, true, itemIndex);
        });
};
async function FillTokensSelects(fillLiquidityTokens, fillFeeRulesTokens, itemIndex) {
    // debugger;
    let walletData = app.rdt.walletApi.getWalletData();
    if (walletData.accounts.length > 0) {
        let accountDetails = await app.gatewayApi.state.getEntityDetailsVaultAggregated(walletData.accounts[0].address);
        let resourcesAddresses = [];
        let resourcesBalances = [];
        for (var i = 0; i < accountDetails.fungible_resources.items.length; i++) {
            var resourceAddress = accountDetails.fungible_resources.items[i].resource_address;
            var resourceBalance = accountDetails.fungible_resources.items[i].vaults.items[0].amount;
            resourcesAddresses.push(resourceAddress);
            resourcesBalances.push({ resourceAddress: resourceAddress, resourceBalance: resourceBalance });
        }
        let resourcesDetails = await app.gatewayApi.state.getEntityDetailsVaultAggregated(resourcesAddresses);
        if (fillLiquidityTokens) {
            $("select.tokens-select-liquidity").each(function (index, item) {
                if (itemIndex == null || itemIndex == index)
                    FillTokensDropdownAsync(item, accountDetails, resourcesDetails, resourcesBalances);
            });
        }
        if (fillFeeRulesTokens) {
            $("select.tokens-select-feerule").each(function (index, item) {
                if (itemIndex == null || itemIndex == index)
                    FillTokensDropdownAsync(item, accountDetails, resourcesDetails, resourcesBalances);
            });
        }
    }
}
function FillTokensDropdownAsync(item, accountDetails, resourcesDetails, resourcesBalances) {
    $(item).empty();
    $(item).append($('<option>',
        {
            value: "",
            text: "Select From List"
        }));

    for (var i = 0; i < accountDetails.fungible_resources.items.length; i++) {
        let resourceAddress = accountDetails.fungible_resources.items[i].resource_address;
        let resource = resourcesDetails.find((element) => element.address == resourceAddress);
        let resourceBalance = resourcesBalances.find((element) => element.resourceAddress == resourceAddress);

        let resourceName = resource
            .metadata
            .items
            .find((element) => element.key.toLowerCase() == 'name')?.value
            .typed
            .value;
        let resourceIcon = resource
            .metadata
            .items
            .find((element) => element.key.toLowerCase() == 'icon_url')?.value
            .typed
            .value;

        var modifiedResourceIcon = "";
        if (resourceIcon != undefined && (resourceIcon.toLowerCase().endsWith("jpg") || resourceIcon.toLowerCase().endsWith("png") || resourceIcon.toLowerCase().endsWith("gif")))
            modifiedResourceIcon = resourceIcon;
        else
            modifiedResourceIcon = app.PlanetDEXConfig.ContextPath + "/images/FungibleResource.svg";

        if (resourceName == undefined)
            resourceName = "";

        $(item).append($('<option>',
            {
                value: resourceAddress,
                "data-content": "<img src='" + modifiedResourceIcon + "' style='width: 24px;height: 24px;border-radius: 50%;' />&nbsp;" + resourceName + "&nbsp;-&nbsp;" + resourceBalance.resourceBalance
            }));
    }
    $("select").selectpicker('refresh');
}
async function Submit_Click(sender, event) {
    event.preventDefault();
    if ($("#CreateForm").valid()) {
        var div = $('#divInput')[0];
        var model = models.CollectModel(div, "Input");

        var manifest = '';

        var liquidityIndex = 0;
        while (true) {
            var liquidityAddress = model[`Input.InitialLiquidity[${liquidityIndex}].ResourceAddress`];
            var liquidityAmount = model[`Input.InitialLiquidity[${liquidityIndex}].Amount`];
            if (liquidityAddress == undefined)
                break;
            manifest = manifest + `CALL_METHOD Address("${app.accountAddress}") "withdraw" Address("${liquidityAddress}") Decimal("${liquidityAmount}");`;
            manifest = manifest + `TAKE_FROM_WORKTOP Address("${liquidityAddress}") Decimal("${liquidityAmount}") Bucket("bucket${liquidityIndex}");`;

            liquidityIndex += 1;
        }

        var feeRulesIndex = 0;
        var feeRules = '';
        while (true) {
            var feeRuleType = model[`Input.FeeRules[${feeRulesIndex}].RuleType`];
            var ruleAddress = model[`Input.FeeRules[${feeRulesIndex}].ResourceAddress`];
            var ruleValue = model[`Input.FeeRules[${feeRulesIndex}].Value`];
            var collectionStrategy = model[`Input.FeeRules[${feeRulesIndex}].CollectionStrategy`];

            var ruleAddressResolved = ''
            if (ruleAddress == undefined)
                ruleAddressResolved = 'None';
            else
                ruleAddressResolved = `Some(Address("${ruleAddress}"))`

            if (feeRuleType == undefined)
                break;

            if (feeRuleType == app.PlanetDEXConfig.Keys.FeeRuleType.Percentage.Value) {
                ruleValue = ruleValue / 100;
            }

            feeRules += `, Enum<0u8>(Tuple(Enum<${feeRuleType}u8>(), Decimal("${ruleValue}"), ${ruleAddressResolved}, Enum<${collectionStrategy}u8>()))`;

            feeRulesIndex += 1;
        }
        feeRules = feeRules.replace(", ", "");

        var bucketsTuples = '';
        for (var i = 0; i < liquidityIndex; i++) {
            bucketsTuples = bucketsTuples + `, Tuple(Bucket("bucket${i}"), None)`
        }
        bucketsTuples = bucketsTuples.replace(", ", "");

        //for (var liquidityItem in model.InitialLiquidity) {

        //}
        manifest = manifest + `

            CALL_FUNCTION
                Address("${app.PlanetDEXConfig.PackageId}")
                "FullRangePool"
                "new"
                    Tuple
                    (
                        "${model["Input.PoolName"]}",          # pool_name
                        Array<Tuple>(${bucketsTuples}),      # initial_liquidity
                        Enum<0u8>(),             # PoolType, FullRange
                        Enum<${model["Input.LiquidityType"]}u8>(),             # PoolLiquidityType, Public
                        Array<Enum>                 # rules
                        (
                            ${feeRules}
                        ),
                        None        # IndexPoolOptions, for Normal FullRange pool
                    );

            CALL_METHOD
                Address("${app.accountAddress}")
                "deposit_batch"
                Expression("ENTIRE_WORKTOP");
            `
        console.log("Instantiate Manifest: ", manifest)

        await app.SendManifestToWalletAsync(manifest, "/Pools");
    }
}
