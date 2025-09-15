using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Shared.Keys.Database
{
    public static class LiquidityPoolPartType
    {
        public static readonly Guid Liquidity = new Guid("88ADDE73-2239-406A-9465-B2C6D59CD4F0");
        public static readonly Guid LiquidityProvidersFee = new Guid("7E4CC731-C11F-4E56-B350-C8911847B89B");
        public static readonly Guid PoolManagerFee = new Guid("EF16AFE7-02C4-4CE8-9B31-9F05A5E6BA32");
        public static readonly Guid PackageOwnerFee = new Guid("3AAAA9AF-52F7-4D13-81B4-75094878C66E");
        public static readonly Guid Treasury = new Guid("50B45864-01E0-4AB3-ABB0-DE22B283FAD7");
        public static readonly Guid LiquidityProvidersDueLiquidity = new Guid("CB518DEF-EA5E-4CF1-A518-9060DA915091");
        public static readonly Guid LiquidityMiningRewards = new Guid("451C47B5-EA19-49A6-A8A6-9F7B7D1D57A0");
        public static readonly Dictionary<int, Guid> ScryptoMapping = new Dictionary<int, Guid>();
        static LiquidityPoolPartType()
        {
            ScryptoMapping.Add(0, Liquidity);
            ScryptoMapping.Add(1, LiquidityProvidersFee);
            ScryptoMapping.Add(2, PoolManagerFee);
            ScryptoMapping.Add(3, PackageOwnerFee);
            ScryptoMapping.Add(4, Treasury);
            ScryptoMapping.Add(5, LiquidityProvidersDueLiquidity);
            ScryptoMapping.Add(6, LiquidityMiningRewards);
        }
    }
}
