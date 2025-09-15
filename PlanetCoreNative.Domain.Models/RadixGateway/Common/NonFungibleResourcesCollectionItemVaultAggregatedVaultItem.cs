using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common
{
    public class NonFungibleResourcesCollectionItemVaultAggregatedVaultItem
    {
        public long? Total_Count { get; set; }
        public string? Next_Cursor { get; set; }
        public List<string> Items { get; set; }
        public string Vault_Address { get; set; }
        public long Last_Updated_At_State_Version { get; set; }
    }
}
