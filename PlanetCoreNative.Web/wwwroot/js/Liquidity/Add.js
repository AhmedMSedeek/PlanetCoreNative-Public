function Initialize(liquidityPoolId, tokenResourceAddress, amount) {
    debugger;
    GetLiquidityAmounts(liquidityPoolId, tokenResourceAddress, amount);
    AttachEvents(liquidityPoolId);
};
function AttachEvents(liquidityPoolId) {
    var items = $("[data-tokenid]");
    $.each(items, function (index, item) {
        var itemObject = $("#" + item.id);
        var tokenResourceAddress = itemObject.data("tokenid");
        itemObject.keyup(function (sender, event) {
            var enteredValue = itemObject.val();
            if (enteredValue == "")
                enteredValue = "0";
            GetLiquidityAmounts(liquidityPoolId, tokenResourceAddress, enteredValue);
        });

        // Comment the previous and re-enable this if you want the calculation to be done client-side 
        //itemObject.keyup(function (event) {
        //    RecalculateLiquidityAmounts(event)
        //});
    });
};
function RecalculateLiquidityAmounts(event){
    debugger;
    var itemObject = $("#" + event.target.id);
    var providedTokenResourceAddress = itemObject.data("tokenid");
    var enteredValue = itemObject.val();
    var hdnItemObject = $("#hdn_" + providedTokenResourceAddress);
    var providedTokenOriginalValue = hdnItemObject.val();
    var items = $("[data-tokenid]");
        $.each(items, function (index, item) {
            var otherItemObject = $("#" + item.id);
            var otherTokenResourceAddress = otherItemObject.data("tokenid");
            if (otherTokenResourceAddress != providedTokenResourceAddress) {
                var otherHdnItemObject = $("#hdn_" + otherTokenResourceAddress);
                var otherTokenOriginalValue = otherHdnItemObject.val();
                otherItemObject[0].value = otherTokenOriginalValue * enteredValue / providedTokenOriginalValue;
            }
        });
};
function GetLiquidityAmounts(liquidityPoolId, tokenResourceAddress, amount) {
    $.ajax({
        url: PlanetDEXConfig_JS.ContextPath + '/Liquidity/GetLiquidityAmounts',
        type: "POST",
        async: false,
        data: {
            liquidityPoolId: liquidityPoolId,
            tokenResourceAddress: tokenResourceAddress,
            amount: amount
        },
        success: function (result) {
            ShowAmounts(tokenResourceAddress, result);
        }
    });
};
function ShowAmounts(providedTokenResourceAddress, resultItems) {
    debugger;
    if (resultItems == undefined) {
        var items = $("[data-tokenid]");
        $.each(items, function (index, item) {
            var itemObject = $("#" + item.id);
            var tokenResourceAddress = itemObject.data("tokenid");
            if (tokenResourceAddress != providedTokenResourceAddress)
                itemObject[0].value = '';
        });
    }
    else {
        for (let i = 0; i < resultItems.tokensAmounts.length; i++) {
            if (providedTokenResourceAddress != resultItems.tokensAmounts[i].tokenResourceAddress) {
                var input = $("#" + "inp_" + resultItems.tokensAmounts[i].tokenResourceAddress)
                input[0].value = resultItems.tokensAmounts[i].amount;
                var hidden = $("#" + "hdn_" + resultItems.tokensAmounts[i].tokenResourceAddress)
                hidden[0].value = resultItems.tokensAmounts[i].amount;
            }
        }
    }
};