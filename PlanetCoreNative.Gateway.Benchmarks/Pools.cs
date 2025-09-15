using BenchmarkDotNet.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Benchmarks
{
    public class Pools
    {
        public Pools()
        {
            CodeBase.BasicData.InitializationTask.Wait();
        }
        [Benchmark]
        public async Task GetListAsync()
        {
            var request = new Models.LiquidityPools.Get.GetList.Request()
            {
                Skip = 0,
                Take = int.MaxValue,
                Timestamp = DateTime.Now
            };
            var response = await CodeBase.RESTAPIClient.SendAPIRequestAsync<Models.LiquidityPools.Get.GetList.Response>("Pools", "GetList", request);
            if (response == null || (!response.Success) || !response.LiquidityPools.Any())
                throw new Exception("Failed!");
        }
    }
}
