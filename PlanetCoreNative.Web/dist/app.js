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
// Stokenet
//export const dAppId = 'account_tdx_2_128ly7s6494uasmggf9rxy6th2e6zu53hj7p0uxgq2ucdmzf43gqkus'
//export const packageId = 'package_tdx_2_1ph2ppqxz5mxex0fcee0lmgmjdzc350e6csccwl7m3ec4tth7r88hkk'
//let networkId = rdxToolkit.RadixNetwork.Stokenet;
//let gatewayURL = "https://babylon-stokenet-gateway.radixdlt.com";
// Mainnet
export var dAppId = 'account_rdx12xjdx9ntkjl60r7fuv9az8uzmad0d05mqmjstrpkpvtcew87crahw6';
// export const packageId = 'package_rdx1p5cslsn0vvz7zkfkknq4297a3hudg9v9ey9e5nf6vle6c23wdfgk74'   // v1.0.0
export var packageId = 'package_rdx1ph225nrudrq0a0w90y9jqu5ns6dwg305ac4t9ya3rkxza79xsp7thp'; // v1.1.0
var networkId = rdxToolkit.RadixNetwork.Mainnet;
var gatewayURL = "https://mainnet.radixdlt.com";
var applicationName = "RadixPlanet DEX";
var applicationVersion = "0.9.0";
export var accountAddress = '';
// Instantiate DappToolkit
export var rdt = rdxToolkit.RadixDappToolkit({
    dAppDefinitionAddress: dAppId,
    networkId: networkId,
    applicationName: applicationName,
    applicationVersion: applicationVersion,
});
console.log("dApp Toolkit: ", rdt);
export var walletSdk = rdxWallet.WalletSdk({
    networkId: networkId,
    dAppDefinitionAddress: dAppId,
});
console.log("walletSdk: ", walletSdk);
export var gatewayApi = rdxGateway.GatewayApiClient.initialize({
    basePath: gatewayURL,
    applicationName: applicationName,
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
export function SendManifestToWalletAsync(manifest) {
    return __awaiter(this, void 0, void 0, function () {
        var result;
        return __generator(this, function (_a) {
            switch (_a.label) {
                case 0: return [4 /*yield*/, rdt.walletApi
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
                        //var url = window.location.origin + "/Pools";
                        var url = planetDEXConfig.contextPath + "/Pools";
                        window.location.replace(url);
                    });
                    return [2 /*return*/];
            }
        });
    });
}
//# sourceMappingURL=app.js.map