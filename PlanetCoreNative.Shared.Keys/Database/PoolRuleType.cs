using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Shared.Keys.Database
{
    public static class PoolRuleType
    {
        public static readonly Guid FeeRule = new Guid("BF5A9904-5E46-4BBD-B285-98E67D203E04");
        public static readonly int FeeRule_Value = 0;
        public static readonly Guid Custom = new Guid("6B1B078D-F310-4BDE-ABC1-6803D4DA0F5E");
        public static readonly int Custom_Value = 1;
        public static readonly Dictionary<int, Guid> ScryptoMapping = new Dictionary<int, Guid>();
        public static readonly Dictionary<Guid, int> InvertedScryptoMapping = new Dictionary<Guid, int>();
        static PoolRuleType()
        {
            ScryptoMapping.Add(FeeRule_Value, FeeRule);
            ScryptoMapping.Add(Custom_Value, Custom);
            foreach (var item in ScryptoMapping)
            {
                InvertedScryptoMapping.Add(item.Value, item.Key);
            }
        }
    }
}
