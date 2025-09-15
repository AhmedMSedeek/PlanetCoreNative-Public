using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common.StateEntityDetails
{
    public class Component : StateEntityDetailsResponseItemDetails
    {
        public override string Package_Address { get; set; }
        public override string Blueprint_Name { get; set; }
        public override string Blueprint_Version { get; set; }
        public override JObject State { get; set; }
        public override ComponentEntityRoleAssignments Role_Assignments { get; set; }
        public override string Royalty_Vault_Balance { get; set; }
    }
}
