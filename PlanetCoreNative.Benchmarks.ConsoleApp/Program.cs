using BenchmarkDotNet.Running;
using Singulink.Numerics;

Console.WriteLine("Waiting for the API to completely load...");
await Task.Delay(10000);        // this is necessary to wait until the API is fully loaded

//BenchmarkRunner.Run<PlanetCoreNative.Gateway.Benchmarks.Pools>();
//BenchmarkRunner.Run<PlanetCoreNative.Gateway.Benchmarks.Swap>();

//var pools = new PlanetCoreNative.Gateway.Benchmarks.Pools();
//await pools.GetListAsync();

var swap = new PlanetCoreNative.Gateway.Benchmarks.Swap();
await swap.ConstructSwapManifestAsync();

