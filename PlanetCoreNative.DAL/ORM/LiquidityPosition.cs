using System;
using System.Collections.Generic;

namespace PlanetCoreNative.DAL.ORM;

public partial class LiquidityPosition
{
    public Guid Id { get; set; }

    public Guid LiquidityPoolId { get; set; }

    public string LpbadgeId { get; set; } = null!;

    public string Lpamount { get; set; } = null!;

    public int Order { get; set; }

    public string? AccountAddress { get; set; }

    public virtual LiquidityPool LiquidityPool { get; set; } = null!;
}
