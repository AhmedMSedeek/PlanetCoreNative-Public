$(document).ready(function () {
    AttachEvents();
});
function AttachEvents() {
    $("#inputPoolsFilter").on("keyup", function () {
        var value = $(this).val().toLowerCase();
        $("#tblPools tbody tr").filter(function () {
            $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)
        });
    });
}