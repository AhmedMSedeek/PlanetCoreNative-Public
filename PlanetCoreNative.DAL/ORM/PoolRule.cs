using System;
using System.Collections.Generic;

namespace PlanetCoreNative.DAL.ORM;

public partial class PoolRule
{
    public Guid Id { get; set; }

    public Guid LiquidityPoolId { get; set; }

    public Guid PoolRuleTypeId { get; set; }

    public int Order { get; set; }

    public virtual FeeRule? FeeRule { get; set; }

    public virtual LiquidityPool LiquidityPool { get; set; } = null!;

    public virtual PoolRuleType PoolRuleType { get; set; } = null!;
}
