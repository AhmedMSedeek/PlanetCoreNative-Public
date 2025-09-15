using PlanetCoreNative.Domain.Models.RadixGateway.Common.StreamTransactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common
{
    public class StreamTransactionsRequestEventFilterItem
    {
        public EventsFilterEvent Event { get; set; }
        public string Emitter_Address { get; set; }
        public string Resource_Address { get; set; }
        public string Quantity { get; set; }
    }
}
