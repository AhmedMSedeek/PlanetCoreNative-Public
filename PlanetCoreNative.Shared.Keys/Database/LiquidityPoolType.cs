using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Shared.Keys.Database
{
    public static class LiquidityPoolType
    {
        public static readonly Guid StandardPool = new Guid("340F05AE-C7A1-47FA-BE6E-9188CA2C93C0");
        public static readonly int StandardPool_Value = 0;
        public static readonly Guid IndexPool = new Guid("DD1A4758-74D5-459A-A0B3-0E0A49F2CE0A");
        public static readonly int IndexPool_Value = 1;
        public static readonly Dictionary<int, Guid> ScryptoMapping = new Dictionary<int, Guid>();
        public static readonly Dictionary<Guid, int> InvertedScryptoMapping = new Dictionary<Guid, int>();
        static LiquidityPoolType()
        {
            ScryptoMapping.Add(StandardPool_Value, StandardPool);
            ScryptoMapping.Add(IndexPool_Value, IndexPool);

            foreach (var item in ScryptoMapping)
            {
                InvertedScryptoMapping.Add(item.Value, item.Key);
            }
        }
    }
}
