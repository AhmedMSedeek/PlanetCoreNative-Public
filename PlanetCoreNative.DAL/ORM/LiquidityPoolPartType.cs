using System;
using System.Collections.Generic;

namespace PlanetCoreNative.DAL.ORM;

public partial class LiquidityPoolPartType
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<LiquidityPoolPart> LiquidityPoolParts { get; set; } = new List<LiquidityPoolPart>();
}
