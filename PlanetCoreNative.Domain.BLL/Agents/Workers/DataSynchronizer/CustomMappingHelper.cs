using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PlanetCoreNative.Domain.BLL.RadixGateway;

namespace PlanetCoreNative.Domain.BLL.Agents.Workers.DataSynchronizer
{
    internal static class CustomMappingHelper
    {
        public static string EventGetFromAmount(this JToken jsonData)
        {
            var obj = jsonData!.FirstOrDefault(d => d["field_name"]!.ToString() == "from_amount")!.ToString();
            var mapped = JsonConvert.DeserializeObject<ProgrammaticScryptoSborValueDecimal>(obj);
            return mapped?.Value ?? "0";
        }
        public static string EventGetToAmount(this JToken jsonData)
        {
            var obj = jsonData!.FirstOrDefault(d => d["field_name"]!.ToString() == "to_amount")!.ToString();
            var mapped = JsonConvert.DeserializeObject<ProgrammaticScryptoSborValueDecimal>(obj);
            return mapped?.Value ?? "0";
        }
        public static string EventGetFromToken(this JToken jsonData)
        {
            var obj = jsonData!.FirstOrDefault(d => d["field_name"]!.ToString() == "from_token")!.ToString();
            var mapped = JsonConvert.DeserializeObject<ProgrammaticScryptoSborValueReference>(obj);
            return mapped?.Value ?? "";
        }
        public static string EventGetToToken(this JToken jsonData)
        {
            var obj = jsonData!.FirstOrDefault(d => d["field_name"]!.ToString() == "to_token")!.ToString();
            var mapped = JsonConvert.DeserializeObject<ProgrammaticScryptoSborValueReference>(obj);
            return mapped?.Value ?? "";
        }
    }
}
