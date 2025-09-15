using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common.StateEntityDetails
{
    public class Package : StateEntityDetailsResponseItemDetails
    {
        public override PackageVmType Vm_Type { get; set; }
        public override string Code_Hash_Hex { get; set; }
        public override string Code_Hex { get; set; }
        public override string Royalty_Vault_Balance { get; set; }
        public override StateEntityDetailsResponsePackageDetailsBlueprintCollection Blueprints { get; set; }
        public override StateEntityDetailsResponsePackageDetailsSchemaCollection Schemas { get; set; }
    }
}
