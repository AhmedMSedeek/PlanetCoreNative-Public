using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Shared.Keys.Database
{
    public static class TokenPriceCalculationMethod
    {
        public static readonly Guid DirectCalculation = new Guid("B9518818-68F2-4619-B08D-313E2695A612");
        public static readonly Guid IndirectCalculation = new Guid("5929ABE1-39FA-4557-B253-371AE7730FC5");
        public static readonly Guid PricesAveraging = new Guid("07D91A2F-6A56-443B-951B-C10EB56282A2");
        public static readonly Guid RemoteSourceQuerying = new Guid("D7F72F64-16CC-40A5-BEAC-D754046B1352");
    }
}
