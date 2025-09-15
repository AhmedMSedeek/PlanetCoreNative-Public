$(document).ready(function () {
    AttachEvents();
});
function AttachEvents() {
    $("#inputTokensFilter").on("keyup", function () {
        var value = $(this).val().toLowerCase();
        $("#tblTokens tbody tr").filter(function () {
            $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)
        });
    });
}