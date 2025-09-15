using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetCoreNative.Domain.Models.RadixGateway.Common
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum MetadataValueType
    {
        String,
        Bool,
        U8,
        U32,
        U64,
        I32,
        I64,
        Decimal,
        GlobalAddress,
        PublicKey,
        NonFungibleGlobalId,
        NonFungibleLocalId,
        Instant,
        Url,
        Origin,
        PublicKeyHash,
        StringArray,
        BoolArray,
        U8Array,
        U32Array,
        U64Array,
        I32Array,
        I64Array,
        DecimalArray,
        GlobalAddressArray,
        PublicKeyArray,
        NonFungibleGlobalIdArray,
        NonFungibleLocalIdArray,
        InstantArray,
        UrlArray,
        OriginArray,
        PublicKeyHashArray
    }
}
