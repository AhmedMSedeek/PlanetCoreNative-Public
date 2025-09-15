using PlanetCoreNative.Domain.Models.RadixGateway.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Transaction.Construction
{
    public class SuccessResponse : BaseResponse
    {
        public LedgerState Ledger_State { get; set; }
    }
}
