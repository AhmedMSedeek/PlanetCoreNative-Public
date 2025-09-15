namespace PlanetCoreNative.Shared.Keys.Database
{
    public static class PoolLiquidityType
    {
        public static readonly Guid Private = new Guid("2F2836EB-16AB-4889-BF7F-9843ACD07D30");
        public static readonly int Private_Value = 0;
        public static readonly Guid Public = new Guid("0CB99589-BFBD-4295-AEE0-129FB109727E");
        public static readonly int Public_Value = 1;
        public static readonly Dictionary<int, Guid> ScryptoMapping = new Dictionary<int, Guid>();
        public static readonly Dictionary<Guid, int> InvertedScryptoMapping = new Dictionary<Guid, int>();
        static PoolLiquidityType()
        {
            ScryptoMapping.Add(Private_Value, Private);
            ScryptoMapping.Add(Public_Value, Public);

            foreach (var item in ScryptoMapping)
            {
                InvertedScryptoMapping.Add(item.Value, item.Key);
            }
        }
    }
}