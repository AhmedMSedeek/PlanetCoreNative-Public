using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common.StreamTransactions
{
    public class TransactionDetailsOptIns
    {
        public bool Raw_Hex { get; set; }
        public bool Receipt_State_Changes { get; set; }
        public bool Receipt_Fee_Summary { get; set; }
        public bool Receipt_Fee_Source { get; set; }
        public bool Receipt_Fee_Destination { get; set; }
        public bool Receipt_Costing_Parameters { get; set; }
        public bool Receipt_Events { get; set; }
        public bool Affected_Global_Entities { get; set; }
    }
}
