using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common.StreamTransactions
{
    public class PlaintextMessageContent
    {
        public PlaintextMessageContentType Type { get; set; }

        // string
        public string Value { get; set; }

        // Binary
        public string value_hex { get; set; }
    }
}
