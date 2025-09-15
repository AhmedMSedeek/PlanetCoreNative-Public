using System;
using System.Collections.Generic;

namespace PlanetCoreNative.DAL.ORM;

public partial class TradeValue
{
    public Guid Id { get; set; }

    public Guid TradeId { get; set; }

    public Guid ReferenceTokenId { get; set; }

    public string Value { get; set; } = null!;

    public virtual Token ReferenceToken { get; set; } = null!;

    public virtual Trade Trade { get; set; } = null!;
}
