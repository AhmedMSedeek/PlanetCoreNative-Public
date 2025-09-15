$(document).ready(async function () {
    // debugger;
    AttachEvents();
});
function AttachEvents() {
    $("#inp_RemovePercentage").keyup(function (sender, event) {
        debugger;
        var percentageObject = $("#inp_RemovePercentage");
        var remove_percentage = percentageObject.val();
        if (remove_percentage == "")
            remove_percentage = "0";
        var items = $("[data-tokenid]");
        $.each(items, function (index, item) {
            var itemObject = $("#" + item.id);
            var tokenLiquidityAmount = itemObject.data("liquidityamount");
            itemObject[0].value = remove_percentage * tokenLiquidityAmount / 100;
        });
    });
};