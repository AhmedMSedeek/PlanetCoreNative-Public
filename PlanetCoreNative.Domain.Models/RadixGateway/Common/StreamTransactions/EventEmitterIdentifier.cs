using Newtonsoft.Json;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common.StreamTransactions
{
    public class EventEmitterIdentifier
    {
        [JsonProperty("type")]
        public string Type { get; set; }
        [JsonProperty("entity")]
        public Entity Entity { get; set; }
        [JsonProperty("object_module_id")]
        public string ObjectModuleId { get; set; }
    }
}
