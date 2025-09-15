using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common
{
    public class StateNonFungibleDetailsResponseItem
    {
        public bool Is_Burned { get; set; }
        public string Non_Fungible_Id { get; set; }
        public ScryptoSborValue Data { get; set; }
        public long Last_Updated_At_State_Version { get; set; }
    }
}
