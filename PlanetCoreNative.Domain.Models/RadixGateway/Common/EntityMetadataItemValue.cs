using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common
{
    public class EntityMetadataItemValue
    {
        public string Raw_Hex { get; set; }
        public object programmatic_json { get; set; }
        public MetadataTypedValue Typed { get; set; }
    }
}
