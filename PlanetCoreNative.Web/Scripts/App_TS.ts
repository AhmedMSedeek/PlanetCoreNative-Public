import * as rdxToolkit from '@radixdlt/radix-dapp-toolkit'
import * as rdxWallet from '@radixdlt/wallet-sdk'
import * as rdxGateway from '@radixdlt/babylon-gateway-api-sdk'
import Swal from 'sweetalert2'
export var accountAddress;
export var rdt;
export var walletSdk;
export var gatewayApi;
declare var PlanetDEXConfig_JS: any;
export var PlanetDEXConfig = PlanetDEXConfig_JS;

$(document).ready(async function () {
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
    rdt.walletApi.setRequestData(rdxToolkit.DataRequestBuilder.accounts().exactly(1))
    // Subscribe to updates to the user's shared wallet data
    rdt.walletApi.walletData$.subscribe((walletData) => {
        console.log("subscription wallet data: ", walletData)
        if (walletData.accounts.length > 0)
            accountAddress = walletData.accounts[0].address;
        else
            accountAddress = "";
    });
});

export async function SendManifestToWalletAsync(manifest, redirectUrl) {
    console.log("manifest: ", manifest)
    // Send manifest to extension for signing
    const result = await rdt.walletApi
        .sendTransaction({
            transactionManifest: manifest,
            version: 1,
        })
    if (result.isErr()) {
        Swal.fire("Somthing Went Wrong!", result.error.message, "error");
        throw result.error
    }

    console.log("Intantiate WalletSDK Result: ", result.value)
    Swal.fire("Done!", result.value.status, "success").then((result) => {
        if (redirectUrl != null) {
            //var url = window.location.origin + "/Pools";
            //var url = PlanetDEXConfig.ContextPath + "/Pools";
            window.location.replace(PlanetDEXConfig.ContextPath + redirectUrl);
        }
    });
}