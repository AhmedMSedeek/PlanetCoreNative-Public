using BenchmarkDotNet.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Benchmarks
{
    public class Swap
    {
        public Swap()
        {
            CodeBase.BasicData.InitializationTask.Wait();
        }
        [Benchmark]
        public async Task ConstructSwapManifestAsync()
        {
            var request = new Models.Swap.ConstructSwapManifest.Request()
            {
                FromTokenId = new Guid("322A6D21-80F6-42E4-ACBB-6D856AD18FB1"),      // XRD
                FromAmount = "1000",
                ToTokenId = new Guid("BA05460A-9B79-48AD-B217-FFD52E3FC1A4"),        // Planet
                AccountAddress = "account_tdx_2_12x94k4s4ddgkh08hk2c38fe4sz3ezat9v8wr4sm2mz66rtuxq80ual",
                Timestamp = DateTime.Now
            };
            var response = await CodeBase.RESTAPIClient.SendAPIRequestAsync<Models.Swap.ConstructSwapManifest.Response>("Swap", "ConstructSwapManifest", request);
            if (response == null || (!response.Success))
                throw new Exception("Failed!");
        }
    }
}
