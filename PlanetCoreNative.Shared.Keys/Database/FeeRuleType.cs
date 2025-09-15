using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Shared.Keys.Database
{
    public static class FeeRuleType
    {
        public static readonly Guid Percentage = new Guid("7F2CB506-3C32-49B0-ADE4-7A585324DBAD");
        public static readonly int Percentage_Value = 0;
        public static readonly Guid Fixed = new Guid("BA7B745D-86E1-45BE-99C6-E24F3CE54FC0");
        public static readonly int Fixed_Value = 1;
        public static readonly Dictionary<int, Guid> ScryptoMapping = new Dictionary<int, Guid>();
        public static readonly Dictionary<Guid, int> InvertedScryptoMapping = new Dictionary<Guid, int>();
        static FeeRuleType()
        {
            ScryptoMapping.Add(Percentage_Value, Percentage);
            ScryptoMapping.Add(Fixed_Value, Fixed);

            foreach (var item in ScryptoMapping)
            {
                InvertedScryptoMapping.Add(item.Value, item.Key);
            }
        }
    }
}
