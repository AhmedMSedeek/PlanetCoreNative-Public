using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common.StreamTransactions
{
    public class TransactionReceipt
    {
        public JObject Status { get; set; }
        public JObject Fee_Summary { get; set; }
        public JObject Costing_Parameters { get; set; }
        public JObject Fee_Destination { get; set; }
        public JObject Fee_Source { get; set; }
        public StateUpdates State_Updates { get; set; }
        public JObject Next_Epoch { get; set; }
        public JObject Output { get; set; }
        public List<EventsItem> Events { get; set; }
        public string? Error_Message { get; set; }
    }
}
