using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common
{
    public class EntityMetadataCollection
    {
        public long? Total_Count { get; set; }
        public string? Next_Cursor { get; set; }
        public List<EntityMetadataItem> Items { get; set; }
    }
}
