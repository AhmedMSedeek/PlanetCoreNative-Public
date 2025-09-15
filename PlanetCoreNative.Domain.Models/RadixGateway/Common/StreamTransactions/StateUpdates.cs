using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common.StreamTransactions
{
    public class StateUpdates
    {
        public List<PartitionId> Deleted_Partitions { get; set; }
        public List<CreatedSubstate> Created_Substates { get; set; }
        //public List<UpdatedSubstate> Updated_Substates { get; set; }
        //public List<DeletedSubstate> Deleted_Substates { get; set; }
        //public List<EntityReference> New_Global_Entities { get; set; }
    }
}
