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
/******/ 	var __webpack_modules__ = ({

/***/ 72:
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony import */ var _App_TS__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(203);
var __awaiter = (undefined && undefined.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
var __generator = (undefined && undefined.__generator) || function (thisArg, body) {
    var _ = { label: 0, sent: function() { if (t[0] & 1) throw t[1]; return t[1]; }, trys: [], ops: [] }, f, y, t, g;
    return g = { next: verb(0), "throw": verb(1), "return": verb(2) }, typeof Symbol === "function" && (g[Symbol.iterator] = function() { return this; }), g;
    function verb(n) { return function (v) { return step([n, v]); }; }
    function step(op) {
        if (f) throw new TypeError("Generator is already executing.");
        while (g && (g = 0, op[0] && (_ = 0)), _) try {
            if (f = 1, y && (t = op[0] & 2 ? y["return"] : op[0] ? y["throw"] || ((t = y["return"]) && t.call(y), 0) : y.next) && !(t = t.call(y, op[1])).done) return t;
            if (y = 0, t) op = [op[0] & 2, t.value];
            switch (op[0]) {
                case 0: case 1: t = op; break;
                case 4: _.label++; return { value: op[1], done: false };
                case 5: _.label++; y = op[1]; op = [0]; continue;
                case 7: op = _.ops.pop(); _.trys.pop(); continue;
                default:
                    if (!(t = _.trys, t = t.length > 0 && t[t.length - 1]) && (op[0] === 6 || op[0] === 2)) { _ = 0; continue; }
                    if (op[0] === 3 && (!t || (op[1] > t[0] && op[1] < t[3]))) { _.label = op[1]; break; }
                    if (op[0] === 6 && _.label < t[1]) { _.label = t[1]; t = op; break; }
                    if (t && _.label < t[2]) { _.label = t[2]; _.ops.push(op); break; }
                    if (t[2]) _.ops.pop();
                    _.trys.pop(); continue;
            }
            op = body.call(thisArg, _);
        } catch (e) { op = [6, e]; y = 0; } finally { f = t = 0; }
        if (op[0] & 5) throw op[1]; return { value: op[0] ? op[1] : void 0, done: true };
    }
};

$(document).ready(function () {
    return __awaiter(this, void 0, void 0, function () {
        var walletData;
        return __generator(this, function (_a) {
            switch (_a.label) {
                case 0:
                    walletData = _App_TS__WEBPACK_IMPORTED_MODULE_0__.rdt.walletApi.getWalletData();
                    if (!(walletData.accounts.length > 0)) return [3 /*break*/, 2];
                    return [4 /*yield*/, AttachEventsAsync(walletData)];
                case 1:
                    _a.sent();
                    _a.label = 2;
                case 2: return [2 /*return*/];
            }
        });
    });
});
function AttachEventsAsync(walletData) {
    return __awaiter(this, void 0, void 0, function () {
        var liquidityPoolId, liquidityTypeId, url, data;
        return __generator(this, function (_a) {
            liquidityPoolId = $("#hdnLiquidityPoolId").val();
            liquidityTypeId = $("#hdnLiquidityTypeId").val();
            url = _App_TS__WEBPACK_IMPORTED_MODULE_0__.PlanetDEXConfig.ContextPath + "/Pools/GetUserPoolRoles";
            data = {
                UserAddresses: [walletData.accounts[0].address],
                liquidityPoolId: liquidityPoolId
            };
            $.post(url, data)
                .done(function (userPoolRolesResponse) {
                return __awaiter(this, void 0, void 0, function () {
                    var divAddLiquidity, url, data;
                    return __generator(this, function (_a) {
                        debugger;
                        divAddLiquidity = $("#divAddLiquidity");
                        if (liquidityTypeId == _App_TS__WEBPACK_IMPORTED_MODULE_0__.PlanetDEXConfig.Keys.PoolLiquidityType.Private.Id) {
                            if (userPoolRolesResponse.isPrivatePoolMember) {
                                divAddLiquidity.css("display", '');
                            }
                        }
                        else {
                            divAddLiquidity.css("display", '');
                        }
                        url = _App_TS__WEBPACK_IMPORTED_MODULE_0__.PlanetDEXConfig.ContextPath + "/Pools/GetPoolMajorVersion";
                        data = { liquidityPoolId: liquidityPoolId };
                        $.post(url, data)
                            .done(function (majorVersionResponse) {
                            return __awaiter(this, void 0, void 0, function () {
                                return __generator(this, function (_a) {
                                    document.getElementById('btnAddLiquidity').onclick = function (event) {
                                        return __awaiter(this, void 0, void 0, function () {
                                            return __generator(this, function (_a) {
                                                switch (_a.label) {
                                                    case 0:
                                                        event.preventDefault();
                                                        return [4 /*yield*/, SubmitTransactionAsync(walletData, userPoolRolesResponse, majorVersionResponse)];
                                                    case 1:
                                                        _a.sent();
                                                        return [2 /*return*/];
                                                }
                                            });
                                        });
                                    };
                                    return [2 /*return*/];
                                });
                            });
                        });
                        return [2 /*return*/];
                    });
                });
            });
            return [2 /*return*/];
        });
    });
}
function SubmitTransactionAsync(walletData, userPoolRolesResponse, majorVersionResponse) {
    return __awaiter(this, void 0, void 0, function () {
        var componentAddress, lpBadgeAddress, lpBadgeId, manifest, items, liquidityIndex, lpBadgeProofCreation, lpBadgeProof, memberBadgeProofCreation, buckets, bucketsArray, i, i;
        return __generator(this, function (_a) {
            switch (_a.label) {
                case 0:
                    debugger;
                    componentAddress = $("#hdnLiquidityPoolComponentAddress").val();
                    lpBadgeAddress = $("#hdnLPBadgeAddress").val();
                    lpBadgeId = $("#hdnLPPadgeId").val();
                    manifest = '';
                    items = $("[data-tokenid]");
                    liquidityIndex = 0;
                    $.each(items, function (index, item) {
                        var itemObject = $("#" + item.id);
                        var tokenResourceAddress = itemObject.data("tokenid");
                        var tokenLiquidityAmount = itemObject.val();
                        manifest = manifest + "\n            CALL_METHOD Address(\"".concat(walletData.accounts[0].address, "\") \"withdraw\" Address(\"").concat(tokenResourceAddress, "\") Decimal(\"").concat(tokenLiquidityAmount, "\");\n            TAKE_FROM_WORKTOP Address(\"").concat(tokenResourceAddress, "\") Decimal(\"").concat(tokenLiquidityAmount, "\") Bucket(\"bucket").concat(liquidityIndex, "\");\n        ");
                        liquidityIndex += 1;
                    });
                    if (lpBadgeId == "") {
                        lpBadgeProofCreation = "";
                        lpBadgeProof = "None";
                    }
                    else {
                        lpBadgeProofCreation = "\n            CALL_METHOD Address(\"".concat(walletData.accounts[0].address, "\") \"create_proof_of_non_fungibles\" Address(\"").concat(lpBadgeAddress, "\") Array<NonFungibleLocalId>(NonFungibleLocalId(\"").concat(lpBadgeId, "\"));\n            POP_FROM_AUTH_ZONE Proof(\"lp_badge_proof\");\n        ");
                        lpBadgeProof = "Some(Proof(\"lp_badge_proof\"))";
                    }
                    memberBadgeProofCreation = "";
                    if (userPoolRolesResponse.isPrivatePoolMember) {
                        memberBadgeProofCreation = "CALL_METHOD Address(\"".concat(_App_TS__WEBPACK_IMPORTED_MODULE_0__.accountAddress, "\") \"create_proof_of_non_fungibles\" Address(\"").concat(userPoolRolesResponse.memberResourceAddress, "\") Array<NonFungibleLocalId>(NonFungibleLocalId(\"").concat(userPoolRolesResponse.memberBadgeId, "\"));");
                    }
                    buckets = '';
                    bucketsArray = '';
                    if (majorVersionResponse == 1) {
                        for (i = 0; i < liquidityIndex; i++) {
                            buckets = buckets + ", Bucket(\"bucket".concat(i, "\")");
                        }
                        buckets = buckets.replace(", ", "");
                        bucketsArray = "Array<Bucket>(".concat(buckets, ")");
                    }
                    else {
                        for (i = 0; i < liquidityIndex; i++) {
                            buckets = buckets + ", Tuple(Bucket(\"bucket".concat(i, "\"), None)");
                        }
                        buckets = buckets.replace(", ", "");
                        bucketsArray = "Array<Tuple>(".concat(buckets, ")");
                    }
                    manifest = manifest + "\n        ".concat(memberBadgeProofCreation, "\n\n        ").concat(lpBadgeProofCreation, "\n\n        CALL_METHOD\n            Address(\"").concat(componentAddress, "\")\n            \"add_liquidity\"\n                Tuple\n                (\n                    ").concat(bucketsArray, ",\n                    ").concat(lpBadgeProof, "\n                );\n\n        CALL_METHOD\n            Address(\"").concat(_App_TS__WEBPACK_IMPORTED_MODULE_0__.accountAddress, "\")\n            \"deposit_batch\"\n            Expression(\"ENTIRE_WORKTOP\");\n    ");
                    return [4 /*yield*/, _App_TS__WEBPACK_IMPORTED_MODULE_0__.SendManifestToWalletAsync(manifest, "/Pools")];
                case 1:
                    _a.sent();
                    return [2 /*return*/];
            }
        });
    });
}


/***/ })

/******/ 	});
/************************************************************************/
/******/ 	// The module cache
/******/ 	var __webpack_module_cache__ = {};
/******/ 	
/******/ 	// The require function
/******/ 	function __webpack_require__(moduleId) {
/******/ 		// Check if module is in cache
/******/ 		var cachedModule = __webpack_module_cache__[moduleId];
/******/ 		if (cachedModule !== undefined) {
/******/ 			return cachedModule.exports;
/******/ 		}
/******/ 		// Create a new module (and put it into the cache)
/******/ 		var module = __webpack_module_cache__[moduleId] = {
/******/ 			// no module.id needed
/******/ 			// no module.loaded needed
/******/ 			exports: {}
/******/ 		};
/******/ 	
/******/ 		// Execute the module function
/******/ 		__webpack_modules__[moduleId].call(module.exports, module, module.exports, __webpack_require__);
/******/ 	
/******/ 		// Return the exports of the module
/******/ 		return module.exports;
/******/ 	}
/******/ 	
/******/ 	// expose the modules object (__webpack_modules__)
/******/ 	__webpack_require__.m = __webpack_modules__;
/******/ 	
/************************************************************************/
/******/ 	/* webpack/runtime/chunk loaded */
/******/ 	(() => {
/******/ 		var deferred = [];
/******/ 		__webpack_require__.O = (result, chunkIds, fn, priority) => {
/******/ 			if(chunkIds) {
/******/ 				priority = priority || 0;
/******/ 				for(var i = deferred.length; i > 0 && deferred[i - 1][2] > priority; i--) deferred[i] = deferred[i - 1];
/******/ 				deferred[i] = [chunkIds, fn, priority];
/******/ 				return;
/******/ 			}
/******/ 			var notFulfilled = Infinity;
/******/ 			for (var i = 0; i < deferred.length; i++) {
/******/ 				var [chunkIds, fn, priority] = deferred[i];
/******/ 				var fulfilled = true;
/******/ 				for (var j = 0; j < chunkIds.length; j++) {
/******/ 					if ((priority & 1 === 0 || notFulfilled >= priority) && Object.keys(__webpack_require__.O).every((key) => (__webpack_require__.O[key](chunkIds[j])))) {
/******/ 						chunkIds.splice(j--, 1);
/******/ 					} else {
/******/ 						fulfilled = false;
/******/ 						if(priority < notFulfilled) notFulfilled = priority;
/******/ 					}
/******/ 				}
/******/ 				if(fulfilled) {
/******/ 					deferred.splice(i--, 1)
/******/ 					var r = fn();
/******/ 					if (r !== undefined) result = r;
/******/ 				}
/******/ 			}
/******/ 			return result;
/******/ 		};
/******/ 	})();
/******/ 	
/******/ 	/* webpack/runtime/compat get default export */
/******/ 	(() => {
/******/ 		// getDefaultExport function for compatibility with non-harmony modules
/******/ 		__webpack_require__.n = (module) => {
/******/ 			var getter = module && module.__esModule ?
/******/ 				() => (module['default']) :
/******/ 				() => (module);
/******/ 			__webpack_require__.d(getter, { a: getter });
/******/ 			return getter;
/******/ 		};
/******/ 	})();
/******/ 	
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
/******/ 	/* webpack/runtime/ensure chunk */
/******/ 	(() => {
/******/ 		// The chunk loading function for additional chunks
/******/ 		// Since all referenced chunks are already included
/******/ 		// in this file, this function is empty here.
/******/ 		__webpack_require__.e = () => (Promise.resolve());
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
/******/ 	/* webpack/runtime/jsonp chunk loading */
/******/ 	(() => {
/******/ 		// no baseURI
/******/ 		
/******/ 		// object to store loaded and loading chunks
/******/ 		// undefined = chunk not loaded, null = chunk preloaded/prefetched
/******/ 		// [resolve, reject, Promise] = chunk loading, 0 = chunk loaded
/******/ 		var installedChunks = {
/******/ 			581: 0
/******/ 		};
/******/ 		
/******/ 		// no chunk on demand loading
/******/ 		
/******/ 		// no prefetching
/******/ 		
/******/ 		// no preloaded
/******/ 		
/******/ 		// no HMR
/******/ 		
/******/ 		// no HMR manifest
/******/ 		
/******/ 		__webpack_require__.O.j = (chunkId) => (installedChunks[chunkId] === 0);
/******/ 		
/******/ 		// install a JSONP callback for chunk loading
/******/ 		var webpackJsonpCallback = (parentChunkLoadingFunction, data) => {
/******/ 			var [chunkIds, moreModules, runtime] = data;
/******/ 			// add "moreModules" to the modules object,
/******/ 			// then flag all "chunkIds" as loaded and fire callback
/******/ 			var moduleId, chunkId, i = 0;
/******/ 			if(chunkIds.some((id) => (installedChunks[id] !== 0))) {
/******/ 				for(moduleId in moreModules) {
/******/ 					if(__webpack_require__.o(moreModules, moduleId)) {
/******/ 						__webpack_require__.m[moduleId] = moreModules[moduleId];
/******/ 					}
/******/ 				}
/******/ 				if(runtime) var result = runtime(__webpack_require__);
/******/ 			}
/******/ 			if(parentChunkLoadingFunction) parentChunkLoadingFunction(data);
/******/ 			for(;i < chunkIds.length; i++) {
/******/ 				chunkId = chunkIds[i];
/******/ 				if(__webpack_require__.o(installedChunks, chunkId) && installedChunks[chunkId]) {
/******/ 					installedChunks[chunkId][0]();
/******/ 				}
/******/ 				installedChunks[chunkId] = 0;
/******/ 			}
/******/ 			return __webpack_require__.O(result);
/******/ 		}
/******/ 		
/******/ 		var chunkLoadingGlobal = self["webpackChunkPlanet"] = self["webpackChunkPlanet"] || [];
/******/ 		chunkLoadingGlobal.forEach(webpackJsonpCallback.bind(null, 0));
/******/ 		chunkLoadingGlobal.push = webpackJsonpCallback.bind(null, chunkLoadingGlobal.push.bind(chunkLoadingGlobal));
/******/ 	})();
/******/ 	
/************************************************************************/
/******/ 	
/******/ 	// startup
/******/ 	// Load entry module and return exports
/******/ 	// This entry module depends on other loaded chunks and execution need to be delayed
/******/ 	var __webpack_exports__ = __webpack_require__.O(undefined, [52], () => (__webpack_require__(72)))
/******/ 	__webpack_exports__ = __webpack_require__.O(__webpack_exports__);
/******/ 	
/******/ 	return __webpack_exports__;
/******/ })()
;
});