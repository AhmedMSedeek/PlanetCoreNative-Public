using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common
{
    public class VaultCollectionItem
    {
        public string Vault_Address { get; set; }
        public string Amount { get; set; }
        public long last_updated_at_state_version { get; set; }
    }
}
