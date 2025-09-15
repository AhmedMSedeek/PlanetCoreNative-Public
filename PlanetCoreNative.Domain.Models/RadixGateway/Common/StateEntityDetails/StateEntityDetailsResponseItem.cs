using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common.StateEntityDetails
{
    public class StateEntityDetailsResponseItem
    {
        public string Address { get; set; }
        public FungibleResourcesCollection Fungible_Resources { get; set; }
        public NonFungibleResourcesCollection Non_Fungible_Resources { get; set; }
        public StateEntityDetailsResponseItemAncestorIdentities Ancestor_Identities { get; set; }
        public EntityMetadataCollection Metadata { get; set; }
        public EntityMetadataCollection Explicit_Metadata { get; set; }
        public StateEntityDetailsResponseItemDetails Details { get; set; }
    }
}
