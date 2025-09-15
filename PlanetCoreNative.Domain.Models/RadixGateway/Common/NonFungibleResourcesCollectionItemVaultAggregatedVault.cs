using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common
{
    public class NonFungibleResourcesCollectionItemVaultAggregatedVault
    {
        public long? Total_Count { get; set; }
        public string? Next_Cursor { get; set; }
        public List<NonFungibleResourcesCollectionItemVaultAggregatedVaultItem> Items { get; set; }
    }
}
