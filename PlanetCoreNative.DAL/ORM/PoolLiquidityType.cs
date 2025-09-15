using System;
using System.Collections.Generic;

namespace PlanetCoreNative.DAL.ORM;

public partial class PoolLiquidityType
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public int Value { get; set; }

    public int Order { get; set; }

    public bool IsDefaultSelection { get; set; }

    public virtual ICollection<LiquidityPool> LiquidityPools { get; set; } = new List<LiquidityPool>();
}
