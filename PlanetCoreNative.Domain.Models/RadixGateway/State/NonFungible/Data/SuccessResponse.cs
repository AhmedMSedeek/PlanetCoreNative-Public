using PlanetCoreNative.Domain.Models.RadixGateway.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.State.NonFungible.Data
{
    public class SuccessResponse : BaseResponse
    {
        public LedgerState Ledger_State { get; set; }
        public string Resource_Address { get; set; }
        public NonFungibleIdType Non_Fungible_Id_Type { get; set; }
        public List<StateNonFungibleDetailsResponseItem> Non_Fungible_Ids { get; set; }
    }
}
