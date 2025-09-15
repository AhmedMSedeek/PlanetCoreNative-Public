using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common
{
    public class EntityMetadataItem
    {
        public string key { get; set; }
        public EntityMetadataItemValue Value { get; set; }
        public bool Is_Locked { get; set; }
        public long Last_Updated_At_State_Version { get; set; }
    }
}
