(function webpackUniversalModuleDefinition(root, factory) {
	if(typeof exports === 'object' && typeof module === 'object')
		module.exports = factory();
	else if(typeof define === 'function' && define.amd)
		define([], factory);
	else if(typeof exports === 'object')
		exports["Planet"] = factory();
	else
		root["Planet"] = factory();
})(self, () => {
return /******/ (() => { // webpackBootstrap
/******/ 	"use strict";
/******/ 	// The require scope
/******/ 	var __webpack_require__ = {};
/******/ 	
/************************************************************************/
/******/ 	/* webpack/runtime/define property getters */
/******/ 	(() => {
/******/ 		// define getter functions for harmony exports
/******/ 		__webpack_require__.d = (exports, definition) => {
/******/ 			for(var key in definition) {
/******/ 				if(__webpack_require__.o(definition, key) && !__webpack_require__.o(exports, key)) {
/******/ 					Object.defineProperty(exports, key, { enumerable: true, get: definition[key] });
/******/ 				}
/******/ 			}
/******/ 		};
/******/ 	})();
/******/ 	
/******/ 	/* webpack/runtime/hasOwnProperty shorthand */
/******/ 	(() => {
/******/ 		__webpack_require__.o = (obj, prop) => (Object.prototype.hasOwnProperty.call(obj, prop))
/******/ 	})();
/******/ 	
/******/ 	/* webpack/runtime/make namespace object */
/******/ 	(() => {
/******/ 		// define __esModule on exports
/******/ 		__webpack_require__.r = (exports) => {
/******/ 			if(typeof Symbol !== 'undefined' && Symbol.toStringTag) {
/******/ 				Object.defineProperty(exports, Symbol.toStringTag, { value: 'Module' });
/******/ 			}
/******/ 			Object.defineProperty(exports, '__esModule', { value: true });
/******/ 		};
/******/ 	})();
/******/ 	
/************************************************************************/
var __webpack_exports__ = {};
__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   CollectModel: () => (/* binding */ CollectModel),
/* harmony export */   CollectModelList: () => (/* binding */ CollectModelList),
/* harmony export */   ConvertFormEncodedToJson: () => (/* binding */ ConvertFormEncodedToJson)
/* harmony export */ });
function ConvertFormEncodedToJson(input) {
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
function CollectModel(div, itemPrefix) {
    var model = $('#' + div.id + ' :input').serialize();
    var detailIndex = $('#' + div.id).data("index");
    if (detailIndex != undefined)
        model = model.replaceAll(itemPrefix + "%5B" + detailIndex + "%5D.", "");
    var jsonModel = ConvertFormEncodedToJson(model);
    return jsonModel;
}
;
function CollectModelList(divsIdsPrefix, itemPrefix) {
    var itemsDivs = $('[id^="' + divsIdsPrefix + '_"]');
    var model = [];
    for (var i = 0; i < itemsDivs.length; i++) {
        var modelItem = CollectModel(itemsDivs[i], itemPrefix);
        model.push(modelItem);
    }
    return model;
}

/******/ 	return __webpack_exports__;
/******/ })()
;
});