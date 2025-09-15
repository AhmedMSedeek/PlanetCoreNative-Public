using System;
using System.Collections.Generic;

namespace PlanetCoreNative.DAL.ORM;

public partial class LiquidityPoolType
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<LiquidityPool> LiquidityPools { get; set; } = new List<LiquidityPool>();
}
