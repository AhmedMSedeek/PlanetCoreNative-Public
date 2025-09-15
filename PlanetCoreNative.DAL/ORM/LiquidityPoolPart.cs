using System;
using System.Collections.Generic;

namespace PlanetCoreNative.DAL.ORM;

public partial class LiquidityPoolPart
{
    public Guid Id { get; set; }

    public Guid LiquidityPoolId { get; set; }

    public Guid LiquidityPoolPartTypeId { get; set; }

    public Guid TokenId { get; set; }

    public string Amount { get; set; } = null!;

    public int Order { get; set; }

    public string? Vault { get; set; }

    public string? Weight { get; set; }

    public virtual LiquidityPool LiquidityPool { get; set; } = null!;

    public virtual LiquidityPoolPartType LiquidityPoolPartType { get; set; } = null!;

    public virtual Token Token { get; set; } = null!;
}
