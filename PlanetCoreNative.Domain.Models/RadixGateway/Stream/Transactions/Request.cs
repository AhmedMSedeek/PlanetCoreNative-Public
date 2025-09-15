using PlanetCoreNative.Domain.Models.RadixGateway.Common;
using PlanetCoreNative.Domain.Models.RadixGateway.Common.StreamTransactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Stream.Transactions
{
    public class Request
    {
        public Request()
        {
            Kind_Filter = TransactionStreamKind.User;
            Order = TransactionStreamOrder.Asc;
        }
        public LedgerStateSelector? At_Ledger_State { get; set; }
        public string? Cursor { get; set; }
        public int? Limit_Per_Page { get; set; }
        public LedgerStateSelector? From_Ledger_State { get; set; }
        public TransactionStreamKind Kind_Filter { get; set; }
        public List<string> Manifest_Accounts_Withdrawn_From_Filter { get; set; }
        public List<string> Manifest_Accounts_Deposited_Into_Filter { get; set; }
        public List<string> Manifest_Resources_Filter { get; set; }
        public List<string> Affected_Global_Entities_Filter { get; set; }
        public List<StreamTransactionsRequestEventFilterItem> Events_Filter { get; set; }
        public TransactionStreamOrder Order { get; set; }
        public TransactionDetailsOptIns Opt_Ins { get; set; }

    }
}
