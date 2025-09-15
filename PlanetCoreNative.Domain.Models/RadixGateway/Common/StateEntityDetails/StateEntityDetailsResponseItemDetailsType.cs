using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common.StateEntityDetails
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum StateEntityDetailsResponseItemDetailsType
    {
        FungibleResource,
        NonFungibleResource,
        FungibleVault,
        NonFungibleVault,
        Package,
        Component
    }
}
