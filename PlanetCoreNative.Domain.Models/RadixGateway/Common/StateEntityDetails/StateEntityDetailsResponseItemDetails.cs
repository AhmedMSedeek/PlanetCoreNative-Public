using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common.StateEntityDetails
{
    public class StateEntityDetailsResponseItemDetails
    {
        public StateEntityDetailsResponseItemDetailsType Type { get; set; }

        // FungibleResource, NonFungibleResource
        public virtual string Total_Supply { get; set; }
        public virtual string Total_Minted { get; set; }
        public virtual string Total_Burned { get; set; }

        // FungibleResource, NonFungibleResource, Component
        public virtual ComponentEntityRoleAssignments Role_Assignments { get; set; }

        // Package, Component
        public virtual string Royalty_Vault_Balance { get; set; }

        // FungibleResource
        public virtual int Divisibility { get; set; }

        // NonFungibleResource
        public virtual NonFungibleIdType Non_Fungible_Id_Type { get; set; }

        // FungibleVault


        // NonFungibleVault


        // Package
        public virtual PackageVmType Vm_Type { get; set; }
        public virtual string Code_Hash_Hex { get; set; }
        public virtual string Code_Hex { get; set; }
        public virtual StateEntityDetailsResponsePackageDetailsBlueprintCollection Blueprints { get; set; }
        public virtual StateEntityDetailsResponsePackageDetailsSchemaCollection Schemas { get; set; }

        // Component
        public virtual string Package_Address { get; set; }
        public virtual string Blueprint_Name { get; set; }
        public virtual string Blueprint_Version { get; set; }
        public virtual JObject State { get; set; }
    }
}
