using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common.StreamTransactions
{
    public class SubstateId
    {
        public EntityType Entity_Type { get; set; }
        public string Entity_Address { get; set; }
        public EntityModule Entity_Module { get; set; }
        public PartitionKind Partition_Kind { get; set; }
        public int Partition_Number { get; set; }
        //public SubstateType Substate_Type { get; set; }
        //public SubstateKey Substate_Key { get; set; }
    }
}
