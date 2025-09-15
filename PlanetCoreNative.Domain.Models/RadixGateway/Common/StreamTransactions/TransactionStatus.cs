using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common.StreamTransactions
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum TransactionStatus
    {
        Unknown,
        CommittedSuccess,
        CommittedFailure,
        Pending,
        Rejected
    }
}
