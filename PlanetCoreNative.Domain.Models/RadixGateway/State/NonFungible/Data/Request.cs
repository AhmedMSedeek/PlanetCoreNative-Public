using PlanetCoreNative.Domain.Models.RadixGateway.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.State.NonFungible.Data
{
    public class Request
    {
        public Request()
        {
            Resource_Address = "";
            Non_Fungible_Ids = new List<string>();
        }
        public LedgerStateSelector? at_ledger_state { get; set; }
        public string Resource_Address { get; set; }
        public List<string> Non_Fungible_Ids { get; set; }
    }
}
