using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common.StreamTransactions
{
    public class PartitionId
    {
        public EntityType Entity_Type { get; set; }
        public string entity_address { get; set; }
        public EntityModule Entity_Module { get; set; }
        public PartitionKind Partition_Kind { get; set; }
        public int partition_number { get; set; }
    }
}
