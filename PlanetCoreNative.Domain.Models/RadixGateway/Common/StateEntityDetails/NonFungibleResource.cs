using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common.StateEntityDetails
{
    public class NonFungibleResource : StateEntityDetailsResponseItemDetails
    {
        public override ComponentEntityRoleAssignments Role_Assignments { get; set; }
        public override NonFungibleIdType Non_Fungible_Id_Type { get; set; }
        public override string Total_Supply { get; set; }
        public override string Total_Minted { get; set; }
        public override string Total_Burned { get; set; }
    }
}
