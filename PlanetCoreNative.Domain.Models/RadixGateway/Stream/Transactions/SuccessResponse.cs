using PlanetCoreNative.Domain.Models.RadixGateway.Common;
using PlanetCoreNative.Domain.Models.RadixGateway.Common.StreamTransactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Stream.Transactions
{
    public class SuccessResponse : BaseResponse
    {
        public LedgerState Ledger_State { get; set; }
        public long? Total_Count { get; set; }
        public string? Next_Cursor { get; set; }
        public List<CommittedTransactionInfo> Items { get; set; }
    }
}
