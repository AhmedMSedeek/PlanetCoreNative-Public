using Newtonsoft.Json.Linq;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common.StreamTransactions
{
    public class EventsItem
    {
        public string Name { get; set; }
        public EventEmitterIdentifier emitter { get; set; }
        public JObject Data { get; set; }
    }
}
