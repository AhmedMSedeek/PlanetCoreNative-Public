using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common
{
    public class FungibleResourcesCollectionItem
    {
        public ResourceAggregationLevel Aggregation_Level { get; set; }
        public string Resource_Address { get; set; }
        public EntityMetadataCollection Explicit_Metadata { get; set; }
        public string Amount { get; set; }
        public long last_updated_at_state_version { get; set; }


        public VaultCollection Vaults { get; set; }
    }
}
