using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common.StateEntityDetails
{
    public class StateEntityDetailsResponsePackageDetailsBlueprintItem
    {
        public string Name { get; set; }
        public string Version { get; set; }
        public object definition { get; set; }
        public List<string> Dependant_Entities { get; set; }
        public object Auth_Template { get; set; }
        public bool? Auth_Template_Is_Locked { get; set; }
        public object Royalty_Config { get; set; }
        public bool? Royalty_Config_Is_Locked { get; set; }
    }
}
