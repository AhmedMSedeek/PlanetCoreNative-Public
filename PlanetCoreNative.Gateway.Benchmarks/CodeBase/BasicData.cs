using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Gateway.Benchmarks.CodeBase
{
    internal class BasicData
    {
        internal static string ApiURL = "http://localhost:5177/";
        internal static Task InitializationTask;
        static BasicData()
        {
            RESTAPIClient.Configure(ApiURL);
            InitializationTask = Task.CompletedTask;
        }
    }
}
