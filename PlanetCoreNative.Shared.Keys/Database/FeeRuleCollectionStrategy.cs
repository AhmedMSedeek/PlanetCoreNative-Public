using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Shared.Keys.Database
{
    public static class FeeRuleCollectionStrategy
    {
        public static readonly Guid AddToLiquidity = new Guid("BD3EA224-A77B-455D-8C09-65A4695A2C73");
        public static readonly Guid AddToWithdrawableProfits = new Guid("FE858F69-AA56-4FF2-BCB5-C95FC8872843");
        public static readonly Guid AddToPoolManagerFees = new Guid("7A61962D-52BC-4DD5-81C1-8D28AF733044");
        public static readonly Guid AddToPackageOwnerFees = new Guid("39ED1900-D3E3-4C3D-BD0D-4912BEF8F777");
        public static readonly Guid AddToTreasury = new Guid("E34BE622-3B6C-492E-A0A8-78C687504316");
        public static readonly Guid AddToRemoveTokensLiquidity = new Guid("F8F2E72C-DCC7-4AE8-8550-2C1E24E2DBB2");
        public static readonly Guid AddToLiquidityMiningRewards = new Guid("44BCFED9-79F8-497C-9A09-475A0454B834");
        public static readonly Dictionary<int, Guid> ScryptoMapping = new Dictionary<int, Guid>();
        public static readonly Dictionary<Guid, int> InvertedScryptoMapping = new Dictionary<Guid, int>();
        static FeeRuleCollectionStrategy()
        {
            ScryptoMapping.Add(0, AddToLiquidity);
            ScryptoMapping.Add(1, AddToWithdrawableProfits);
            ScryptoMapping.Add(2, AddToPoolManagerFees);
            ScryptoMapping.Add(3, AddToPackageOwnerFees);
            ScryptoMapping.Add(4, AddToTreasury);
            ScryptoMapping.Add(5, AddToRemoveTokensLiquidity);
            ScryptoMapping.Add(6, AddToLiquidityMiningRewards);

            foreach (var item in ScryptoMapping)
            {
                InvertedScryptoMapping.Add(item.Value, item.Key);
            }
        }
    }
}
