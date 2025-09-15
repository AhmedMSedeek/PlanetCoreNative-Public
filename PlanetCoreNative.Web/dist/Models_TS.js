export function ConvertFormEncodedToJson(input) {
    var keyValuePairs = input.split('&');
    var json = {};
    for (var i = 0, len = keyValuePairs.length, tmp, key, value; i < len; i++) {
        tmp = keyValuePairs[i].split('=');
        key = decodeURIComponent(tmp[0]);
        value = decodeURIComponent(tmp[1]);
        if (key.search(/\[\]$/) != -1) {
            tmp = key.replace(/\[\]$/, '');
            json[tmp] = json[tmp] || [];
            json[tmp].push(value);
        }
        else {
            json[key] = value;
        }
    }
    return json;
}
;
export function CollectModel(div, itemPrefix) {
    var model = $('#' + div.id + ' :input').serialize();
    var detailIndex = $('#' + div.id).data("index");
    if (detailIndex != undefined)
        model = model.replaceAll(itemPrefix + "%5B" + detailIndex + "%5D.", "");
    var jsonModel = ConvertFormEncodedToJson(model);
    return jsonModel;
}
;
export function CollectModelList(divsIdsPrefix, itemPrefix) {
    var itemsDivs = $('[id^="' + divsIdsPrefix + '_"]');
    var model = [];
    for (var i = 0; i < itemsDivs.length; i++) {
        var modelItem = CollectModel(itemsDivs[i], itemPrefix);
        model.push(modelItem);
    }
    return model;
}
//# sourceMappingURL=Models_TS.js.map