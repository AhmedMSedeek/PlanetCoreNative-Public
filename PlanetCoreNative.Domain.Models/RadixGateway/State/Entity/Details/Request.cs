using Newtonsoft.Json;
using PlanetCoreNative.Domain.Models.RadixGateway.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.State.Entity.Details
{
    public class Request
    {
        public Request()
        {
            Opt_Ins = new StateEntityDetailsOptIns();
            Addresses = new List<string>();
            Aggregation_Level = ResourceAggregationLevel.Vault;
        }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public LedgerStateSelector? at_ledger_state { get; set; }
        public StateEntityDetailsOptIns Opt_Ins { get; set; }
        public List<string> Addresses { get; set; }
        public ResourceAggregationLevel Aggregation_Level { get; set; }
    }
}
