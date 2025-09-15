var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
var __generator = (this && this.__generator) || function (thisArg, body) {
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
import * as app from '../app';
import * as models from '../models';
$(document).ready(function () {
    return __awaiter(this, void 0, void 0, function () {
        var _this = this;
        return __generator(this, function (_a) {
            switch (_a.label) {
                case 0: 
                // debugger;
                return [4 /*yield*/, AttachEvents()];
                case 1:
                    // debugger;
                    _a.sent();
                    app.rdt.walletApi.walletData$.subscribe(function (walletData) { return __awaiter(_this, void 0, void 0, function () {
                        return __generator(this, function (_a) {
                            switch (_a.label) {
                                case 0: return [4 /*yield*/, FillTokensSelects(true, true)];
                                case 1:
                                    _a.sent();
                                    return [2 /*return*/];
                            }
                        });
                    }); });
                    return [2 /*return*/];
            }
        });
    });
});
function AttachEvents() {
    return __awaiter(this, void 0, void 0, function () {
        return __generator(this, function (_a) {
            switch (_a.label) {
                case 0: return [4 /*yield*/, AttachInitialLiquidityEvents()];
                case 1:
                    _a.sent();
                    return [4 /*yield*/, AttachFeeRulesEvents()];
                case 2:
                    _a.sent();
                    //$('#btnCreate').click(Submit_Click);
                    document.getElementById('btnCreate').onclick = function (ev) {
                        return __awaiter(this, void 0, void 0, function () { return __generator(this, function (_a) {
                            switch (_a.label) {
                                case 0: return [4 /*yield*/, Submit_Click(this, ev)];
                                case 1:
                                    _a.sent();
                                    return [2 /*return*/];
                            }
                        }); });
                    };
                    return [2 /*return*/];
            }
        });
    });
}
function AttachInitialLiquidityEvents() {
    return __awaiter(this, void 0, void 0, function () {
        return __generator(this, function (_a) {
            $('#btnAddInitialLiquidityItem').click(function (sender, event) {
                return __awaiter(this, void 0, void 0, function () {
                    return __generator(this, function (_a) {
                        switch (_a.label) {
                            case 0: return [4 /*yield*/, RefreshInitialLiquidityBulk(true, null)];
                            case 1:
                                _a.sent();
                                return [2 /*return*/];
                        }
                    });
                });
            });
            $('[data-action="RemoveInitialLiquidityItem"]').each(function () {
                var $this = $(this);
                var removeIndex = $this.val();
                $this.click(function (sender, event) {
                    return __awaiter(this, void 0, void 0, function () {
                        return __generator(this, function (_a) {
                            switch (_a.label) {
                                case 0: return [4 /*yield*/, RefreshInitialLiquidityBulk(null, removeIndex)];
                                case 1:
                                    _a.sent();
                                    return [2 /*return*/];
                            }
                        });
                    });
                });
            });
            return [2 /*return*/];
        });
    });
}
;
function RefreshInitialLiquidityBulk(addItem, removeItemIndex) {
    return __awaiter(this, void 0, void 0, function () {
        var model, url, data;
        return __generator(this, function (_a) {
            model = models.CollectModelList("divInitialLiquidity", "Input.InitialLiquidity");
            url = hostingConfig.contextPath + "/Pools/Create_InitialLiquidityRefresh";
            data = { model: model, addItem: addItem, removeItem: removeItemIndex };
            $.post(url, data)
                .done(function (response) {
                return __awaiter(this, void 0, void 0, function () {
                    return __generator(this, function (_a) {
                        switch (_a.label) {
                            case 0:
                                $("#divInitialLiquidity").html(response);
                                return [4 /*yield*/, AttachInitialLiquidityEvents()];
                            case 1:
                                _a.sent();
                                return [4 /*yield*/, FillTokensSelects(true, false)];
                            case 2:
                                _a.sent();
                                return [2 /*return*/];
                        }
                    });
                });
            });
            return [2 /*return*/];
        });
    });
}
;
function AttachFeeRulesEvents() {
    return __awaiter(this, void 0, void 0, function () {
        return __generator(this, function (_a) {
            // debugger;
            $('#btnAddFeeRule').click(function (sender, event) {
                return __awaiter(this, void 0, void 0, function () {
                    return __generator(this, function (_a) {
                        switch (_a.label) {
                            case 0: return [4 /*yield*/, RefreshFeeRulesBulk(true, null)];
                            case 1:
                                _a.sent();
                                return [2 /*return*/];
                        }
                    });
                });
            });
            // debugger;
            $('.ruletype-select').each(function (index, item) {
                // debugger;
                $(item).change(function (sender, event) {
                    return __awaiter(this, void 0, void 0, function () {
                        var div;
                        return __generator(this, function (_a) {
                            switch (_a.label) {
                                case 0:
                                    div = $(this).parents('[id^="divFeeRules_"]')[0];
                                    return [4 /*yield*/, RefreshFeeRule(div)];
                                case 1:
                                    _a.sent();
                                    return [2 /*return*/];
                            }
                        });
                    });
                });
            });
            $('[data-action="RemoveFeeRule"]').each(function (index, item) {
                var $this = $(this);
                var removeIndex = $this.val();
                $this.click(function (sender, event) {
                    return __awaiter(this, void 0, void 0, function () {
                        return __generator(this, function (_a) {
                            switch (_a.label) {
                                case 0: return [4 /*yield*/, RefreshFeeRulesBulk(null, removeIndex)];
                                case 1:
                                    _a.sent();
                                    return [2 /*return*/];
                            }
                        });
                    });
                });
            });
            return [2 /*return*/];
        });
    });
}
;
function RefreshFeeRulesBulk(addItem, removeItemIndex) {
    return __awaiter(this, void 0, void 0, function () {
        var model, url, data;
        return __generator(this, function (_a) {
            model = models.CollectModelList("divFeeRules", "Input.FeeRules");
            url = hostingConfig.contextPath + "/Pools/Create_FeeRulesRefresh";
            data = { model: model, addItem: addItem, removeItem: removeItemIndex };
            $.post(url, data)
                .done(function (response) {
                return __awaiter(this, void 0, void 0, function () {
                    return __generator(this, function (_a) {
                        switch (_a.label) {
                            case 0:
                                $("#divFeeRules").html(response);
                                return [4 /*yield*/, AttachFeeRulesEvents()];
                            case 1:
                                _a.sent();
                                return [4 /*yield*/, FillTokensSelects(false, true)];
                            case 2:
                                _a.sent();
                                return [2 /*return*/];
                        }
                    });
                });
            });
            return [2 /*return*/];
        });
    });
}
;
function RefreshFeeRule(div) {
    return __awaiter(this, void 0, void 0, function () {
        var model, itemIndex, url, data;
        return __generator(this, function (_a) {
            model = models.CollectModel(div, "Input.FeeRules");
            itemIndex = $('#' + div.id).data("index");
            url = hostingConfig.contextPath + "/Pools/Create_FeeRuleRefresh";
            data = { model: model, itemIndex: itemIndex };
            $.post(url, data)
                .done(function (response) {
                return __awaiter(this, void 0, void 0, function () {
                    return __generator(this, function (_a) {
                        switch (_a.label) {
                            case 0:
                                $("#" + div.id).html(response);
                                return [4 /*yield*/, AttachFeeRulesEvents()];
                            case 1:
                                _a.sent();
                                return [4 /*yield*/, FillTokensSelects(false, true)];
                            case 2:
                                _a.sent();
                                return [2 /*return*/];
                        }
                    });
                });
            });
            return [2 /*return*/];
        });
    });
}
;
function FillTokensSelects(fillLiquidityTokens, fillFeeRulesTokens) {
    return __awaiter(this, void 0, void 0, function () {
        var walletData, accountDetails_1, resourcesAddresses, i, resourcesDetails_1;
        return __generator(this, function (_a) {
            switch (_a.label) {
                case 0:
                    walletData = app.rdt.walletApi.getWalletData();
                    if (!(walletData.accounts.length > 0)) return [3 /*break*/, 3];
                    return [4 /*yield*/, app.gatewayApi.state.getEntityDetailsVaultAggregated(walletData.accounts[0].address)];
                case 1:
                    accountDetails_1 = _a.sent();
                    resourcesAddresses = [];
                    for (i = 0; i < accountDetails_1.fungible_resources.items.length; i++) {
                        //resourcesDetails.push(resourceDetails);
                        resourcesAddresses.push(accountDetails_1.fungible_resources.items[i].resource_address);
                    }
                    return [4 /*yield*/, app.gatewayApi.state.getEntityDetailsVaultAggregated(resourcesAddresses)];
                case 2:
                    resourcesDetails_1 = _a.sent();
                    if (fillLiquidityTokens) {
                        $(".tokens-select-liquidity").each(function (index, item) {
                            FillTokensDropdownAsync(item, accountDetails_1, resourcesDetails_1);
                        });
                    }
                    if (fillFeeRulesTokens) {
                        $(".tokens-select-feerule").each(function (index, item) {
                            FillTokensDropdownAsync(item, accountDetails_1, resourcesDetails_1);
                        });
                    }
                    _a.label = 3;
                case 3: return [2 /*return*/];
            }
        });
    });
}
function FillTokensDropdownAsync(item, accountDetails, resourcesDetails) {
    var _a, _b;
    $(item).empty();
    $(item).append($('<option>', {
        value: "",
        text: "Select From List"
    }));
    var _loop_1 = function () {
        var resourceAddress = accountDetails.fungible_resources.items[i].resource_address;
        debugger;
        var resource = resourcesDetails.find(function (element) { return element.address == resourceAddress; });
        var resourceName = (_a = resource
            .metadata
            .items
            .find(function (element) { return element.key.toLowerCase() == 'name'; })) === null || _a === void 0 ? void 0 : _a.value.typed.value;
        var resourceIcon = (_b = resource
            .metadata
            .items
            .find(function (element) { return element.key.toLowerCase() == 'icon_url'; })) === null || _b === void 0 ? void 0 : _b.value.typed.value;
        if (resourceName == undefined)
            resourceName = resourceAddress;
        $(item).append($('<option>', {
            value: resourceAddress,
            "data-content": "<img src='" + resourceIcon + "' width='25' />&nbsp;" + resourceName
        }));
    };
    for (var i = 0; i < accountDetails.fungible_resources.items.length; i++) {
        _loop_1();
    }
    $("select").selectpicker('refresh');
}
function Submit_Click(sender, event) {
    return __awaiter(this, void 0, void 0, function () {
        var div, model, manifest, liquidityIndex, liquidityAddress, liquidityAmount, feeRulesIndex, feeRules, ruleType, ruleAddress, ruleValue, collectionStrategy, ruleAddressResolved, buckets, i;
        return __generator(this, function (_a) {
            switch (_a.label) {
                case 0:
                    event.preventDefault();
                    if (!$("#CreateForm").valid()) return [3 /*break*/, 2];
                    div = $('#divInput')[0];
                    model = models.CollectModel(div, "Input");
                    manifest = '';
                    liquidityIndex = 0;
                    while (true) {
                        liquidityAddress = model["Input.InitialLiquidity[".concat(liquidityIndex, "].ResourceAddress")];
                        liquidityAmount = model["Input.InitialLiquidity[".concat(liquidityIndex, "].Amount")];
                        if (liquidityAddress == undefined)
                            break;
                        manifest = manifest + "CALL_METHOD Address(\"".concat(app.accountAddress, "\") \"withdraw\" Address(\"").concat(liquidityAddress, "\") Decimal(\"").concat(liquidityAmount, "\");");
                        manifest = manifest + "TAKE_FROM_WORKTOP Address(\"".concat(liquidityAddress, "\") Decimal(\"").concat(liquidityAmount, "\") Bucket(\"bucket").concat(liquidityIndex, "\");");
                        liquidityIndex += 1;
                    }
                    feeRulesIndex = 0;
                    feeRules = '';
                    while (true) {
                        ruleType = model["Input.FeeRules[".concat(feeRulesIndex, "].RuleType")];
                        ruleAddress = model["Input.FeeRules[".concat(feeRulesIndex, "].ResourceAddress")];
                        ruleValue = model["Input.FeeRules[".concat(feeRulesIndex, "].Value")];
                        collectionStrategy = model["Input.FeeRules[".concat(feeRulesIndex, "].CollectionStrategy")];
                        ruleAddressResolved = '';
                        if (ruleAddress == undefined)
                            ruleAddressResolved = 'None';
                        else
                            ruleAddressResolved = "Some(Address(\"".concat(ruleAddress, "\"))");
                        if (ruleType == undefined)
                            break;
                        feeRules += ", Enum<0u8>(Tuple(Enum<".concat(ruleType, "u8>(), Decimal(\"").concat(ruleValue, "\"), ").concat(ruleAddressResolved, ", Enum<").concat(collectionStrategy, "u8>()))");
                        feeRulesIndex += 1;
                    }
                    feeRules = feeRules.replace(", ", "");
                    buckets = '';
                    for (i = 0; i < liquidityIndex; i++) {
                        buckets = buckets + ", Bucket(\"bucket".concat(i, "\")");
                    }
                    buckets = buckets.replace(", ", "");
                    //for (var liquidityItem in model.InitialLiquidity) {
                    //}
                    manifest = manifest + "\n\n            CALL_FUNCTION\n                Address(\"".concat(app.packageId, "\")\n                \"FullRangePool\"\n                \"new\"\n                    Tuple\n                    (\n                        \"").concat(model["Input.PoolName"], "\",          # pool_name\n                        Array<Bucket>(").concat(buckets, "),      # initial_liquidity\n                        Enum<0u8>(),             # PoolType, FullRange\n                        Enum<").concat(model["Input.LiquidityType"], "u8>(),             # PoolLiquidityType, Public\n                        Array<Enum>                 # rules\n                        (\n                            ").concat(feeRules, "\n                        )\n                    );\n\n            CALL_METHOD\n                Address(\"").concat(app.accountAddress, "\")\n                \"try_deposit_batch_or_refund\"\n                Expression(\"ENTIRE_WORKTOP\")\n                Enum<0u8>();\n            ");
                    console.log("Instantiate Manifest: ", manifest);
                    return [4 /*yield*/, app.SendManifestToWalletAsync(manifest)];
                case 1:
                    _a.sent();
                    _a.label = 2;
                case 2: return [2 /*return*/];
            }
        });
    });
}
//# sourceMappingURL=create.js.map