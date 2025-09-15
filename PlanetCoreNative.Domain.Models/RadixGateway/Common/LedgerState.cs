using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common
{
    public class LedgerState
    {
        public string Network { get; set; }
        public long State_Version { get; set; }
        public string Proposer_Round_Timestamp { get; set; }
        public long Epoch { get; set; }
        public long Round { get; set; }
    }
}
