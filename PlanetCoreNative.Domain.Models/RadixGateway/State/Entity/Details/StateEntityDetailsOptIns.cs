using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.State.Entity.Details
{
    public class StateEntityDetailsOptIns
    {
        public StateEntityDetailsOptIns()
        {
            Ancestor_Identities = true;
            Component_Royalty_Vault_Balance = true;
            Package_Royalty_Vault_Balance = true;
            Non_Fungible_Include_NFIds = true;
            Explicit_Metadata = new List<string>() { "name", "description" };
        }
        public bool Ancestor_Identities { get; set; }
        public bool Component_Royalty_Vault_Balance { get; set; }
        public bool Package_Royalty_Vault_Balance { get; set; }
        public bool Non_Fungible_Include_NFIds { get; set; }
        public List<string> Explicit_Metadata { get; set; }
    }
}
