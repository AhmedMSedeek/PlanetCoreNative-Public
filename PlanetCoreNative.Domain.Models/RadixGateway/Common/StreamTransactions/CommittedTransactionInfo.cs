using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common.StreamTransactions
{
    public class CommittedTransactionInfo
    {
        public long State_Version { get; set; }
        public long Epoch { get; set; }
        public long Round { get; set; }
        public string Round_Timestamp { get; set; }
        public TransactionStatus Transaction_Status { get; set; }
        public string Payload_Hash { get; set; }
        public string Intent_Hash { get; set; }
        public string Fee_Paid { get; set; }
        public List<string> Affected_Global_Entities { get; set; }
        public string? Confirmed_At { get; set; }
        public string? Error_Message { get; set; }
        public string raw_hex { get; set; }
        public TransactionReceipt Receipt { get; set; }
        public TransactionMessage Message { get; set; }
    }
}
