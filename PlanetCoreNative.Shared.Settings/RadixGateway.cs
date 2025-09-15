using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Shared.Settings
{
    public static class RadixGateway
    {
        //public static async Task ConfigureAsync(string networkEnvironment)
        //{
        //    NetworkEnvironment = networkEnvironment;
        //}
        public static async Task ConfigureAsync(string networkEnvironment, string applicationName, int networkId, string gatewayURL, string dAppId)
        {
            NetworkEnvironment = networkEnvironment;
            ApplicationName = applicationName;
            NetworkId = networkId;
            GatewayURL = gatewayURL;
            DAppId = dAppId;
        }
        public static string ApplicationVersion = "2.0.0";

        //// Mainnet
        private static string _Mainnet_ApplicationName = "RadixPlanet DEX";
        private static int _Mainnet_NetworkId = 1;
        private static string _Mainnet_GatewayURL = "https://mainnet.radixdlt.com/";
        private static string _Mainnet_DAppId = "account_rdx12xjdx9ntkjl60r7fuv9az8uzmad0d05mqmjstrpkpvtcew87crahw6";
        private static string _Mainnet_PackageId_v1_0_0 = "package_rdx1p5cslsn0vvz7zkfkknq4297a3hudg9v9ey9e5nf6vle6c23wdfgk74";
        private static string _Mainnet_PackageId_v1_1_0 = "package_rdx1ph225nrudrq0a0w90y9jqu5ns6dwg305ac4t9ya3rkxza79xsp7thp";
        private static string _Mainnet_PackageId_v1_1_1 = "package_rdx1p4ven4ewcsptxug0jd5gmsnzkdyevfm43gjwwx02asjschq6ajmfm7";
        private static string _Mainnet_PackageId_v2_1_0 = "package_rdx1p499hn7svmsq4z6zzkfe76lxng2tstvc4u63xmrp2tjzmychr0u5f9";
        private static string _Mainnet_PackageId_v2_1_1 = "package_rdx1phdw0xl30ltzsa80ayf8rc93ukcahh3udezuk5pj0jj0j74fzru2sp";

        // Stokenet
        private static string _Stokenet_ApplicationName = "RadixPlanet DEX (Stokenet)";
        private static int _Stokenet_NetworkId = 2;
        private static string _Stokenet_GatewayURL = "https://babylon-stokenet-gateway.radixdlt.com/";
        private static string _Stokenet_DAppId = "account_tdx_2_128ly7s6494uasmggf9rxy6th2e6zu53hj7p0uxgq2ucdmzf43gqkus";
        private static string _Stokenet_PackageId_v1_0_0 = "package_tdx_2_1ph2ppqxz5mxex0fcee0lmgmjdzc350e6csccwl7m3ec4tth7r88hkk";
        private static string _Stokenet_PackageId_v2_0_0 = "package_tdx_2_1pke3f2t4jt2cuwteglva4geq74pfshjemxrrlzvc5lc3m8arkvywdh";


        public static string NetworkEnvironment { get; set; }
        //public static string NetworkEnvironment
        //{
        //    get
        //    {
        //        if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
        //            return "Stokenet";
        //        else
        //            return "Mainnet";
        //    }
        //}

        // New dynamic
        public static string ApplicationName { get; set; }
        //{
        //    get
        //    {
        //        if (NetworkEnvironment == "Stokenet")
        //            return _Stokenet_ApplicationName;
        //        else
        //            return _Mainnet_ApplicationName;
        //    }
        //}
        public static int NetworkId { get; set; }
        //{
        //    get
        //    {
        //        if (NetworkEnvironment == "Stokenet")
        //            return _Stokenet_NetworkId;
        //        else
        //            return _Mainnet_NetworkId;
        //    }
        //}
        public static string GatewayURL { get; set; }
        //{
        //    get
        //    {
        //        if (NetworkEnvironment == "Stokenet")
        //            return _Stokenet_GatewayURL;
        //        else
        //            return _Mainnet_GatewayURL;
        //    }
        //}
        public static string DAppId { get; set; }
        //{
        //    get
        //    {
        //        if (NetworkEnvironment == "Stokenet")
        //            return _Stokenet_DAppId;
        //        else
        //            return _Mainnet_DAppId;
        //    }
        //}
        public static string PackageId
        {
            get
            {
                if (NetworkEnvironment == "Stokenet")
                    return _Stokenet_PackageId_v2_0_0;
                else
                    return _Mainnet_PackageId_v2_1_1;
            }
        }
    }
}
