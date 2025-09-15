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
    public enum EntityType
    {
        GlobalPackage,
        GlobalConsensusManager,
        GlobalValidator,
        GlobalGenericComponent,
        GlobalAccount,
        GlobalIdentity,
        GlobalAccessController,
        GlobalVirtualSecp256k1Account,
        GlobalVirtualSecp256k1Identity,
        GlobalVirtualEd25519Account,
        GlobalVirtualEd25519Identity,
        GlobalFungibleResource,
        InternalFungibleVault,
        GlobalNonFungibleResource,
        InternalNonFungibleVault,
        InternalGenericComponent,
        InternalKeyValueStore,
        GlobalOneResourcePool,
        GlobalTwoResourcePool,
        GlobalMultiResourcePool,
        GlobalTransactionTracker
    }
}
