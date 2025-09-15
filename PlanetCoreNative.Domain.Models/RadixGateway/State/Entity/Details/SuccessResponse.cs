using PlanetCoreNative.Domain.Models.RadixGateway.Common;
using PlanetCoreNative.Domain.Models.RadixGateway.Common.StateEntityDetails;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.State.Entity.Details
{
    public class SuccessResponse : BaseResponse
    {
        public LedgerState Ledger_State { get; set; }
        public List<StateEntityDetailsResponseItem> Items { get; set; }
    }
}
