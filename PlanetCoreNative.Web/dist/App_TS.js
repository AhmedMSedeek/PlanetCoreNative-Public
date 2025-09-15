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
import * as rdxToolkit from '@radixdlt/radix-dapp-toolkit';
import * as rdxWallet from '@radixdlt/wallet-sdk';
import * as rdxGateway from '@radixdlt/babylon-gateway-api-sdk';
import Swal from 'sweetalert2';
export var accountAddress;
export var rdt;
export var walletSdk;
export var gatewayApi;
export var PlanetDEXConfig = PlanetDEXConfig_JS;
$(document).ready(function () {
    return __awaiter(this, void 0, void 0, function () {
        return __generator(this, function (_a) {
            // Instantiate DappToolkit
            rdt = rdxToolkit.RadixDappToolkit({
                dAppDefinitionAddress: PlanetDEXConfig.DAppId,
                networkId: PlanetDEXConfig.NetworkId, // network ID 2 is for the stokenet test network 1 is for mainnet
                applicationName: PlanetDEXConfig.ApplicationName,
                applicationVersion: PlanetDEXConfig.ApplicationVersion,
            });
            //console.log("dApp Toolkit: ", rdt);
            walletSdk = rdxWallet.WalletSdk({
                networkId: PlanetDEXConfig.NetworkId,
                dAppDefinitionAddress: PlanetDEXConfig.DAppId,
            });
            //console.log("walletSdk: ", walletSdk);
            gatewayApi = rdxGateway.GatewayApiClient.initialize({
                basePath: PlanetDEXConfig.GatewayURL,
                applicationName: PlanetDEXConfig.ApplicationName,
            });
            // ************ Fetch the user's account address ************
            rdt.walletApi.setRequestData(rdxToolkit.DataRequestBuilder.accounts().exactly(1));
            // Subscribe to updates to the user's shared wallet data
            rdt.walletApi.walletData$.subscribe(function (walletData) {
                console.log("subscription wallet data: ", walletData);
                if (walletData.accounts.length > 0)
                    accountAddress = walletData.accounts[0].address;
                else
                    accountAddress = "";
            });
            return [2 /*return*/];
        });
    });
});
export function SendManifestToWalletAsync(manifest, redirectUrl) {
    return __awaiter(this, void 0, void 0, function () {
        var result;
        return __generator(this, function (_a) {
            switch (_a.label) {
                case 0:
                    console.log("manifest: ", manifest);
                    return [4 /*yield*/, rdt.walletApi
                            .sendTransaction({
                            transactionManifest: manifest,
                            version: 1,
                        })];
                case 1:
                    result = _a.sent();
                    if (result.isErr()) {
                        Swal.fire("Somthing Went Wrong!", result.error.message, "error");
                        throw result.error;
                    }
                    console.log("Intantiate WalletSDK Result: ", result.value);
                    Swal.fire("Done!", result.value.status, "success").then(function (result) {
                        if (redirectUrl != null) {
                            //var url = window.location.origin + "/Pools";
                            //var url = PlanetDEXConfig.ContextPath + "/Pools";
                            window.location.replace(PlanetDEXConfig.ContextPath + redirectUrl);
                        }
                    });
                    return [2 /*return*/];
            }
        });
    });
}
//# sourceMappingURL=App_TS.js.map