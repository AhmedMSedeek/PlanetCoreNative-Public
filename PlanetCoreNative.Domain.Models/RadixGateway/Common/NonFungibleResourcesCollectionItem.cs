using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common
{
    public class NonFungibleResourcesCollectionItem
    {
        public ResourceAggregationLevel Aggregation_Level { get; set; }
        public string Resource_Address { get; set; }
        public EntityMetadataCollection Explicit_Metadata { get; set; }
        public long Amount { get; set; }
        public long Last_Updated_At_State_Version { get; set; }
        public NonFungibleResourcesCollectionItemVaultAggregatedVault Vaults { get; set; }
    }
}
