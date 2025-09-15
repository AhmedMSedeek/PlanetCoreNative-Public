using System;
using System.Collections.Generic;

namespace PlanetCoreNative.DAL.ORM;

public partial class TokenPrice
{
    public Guid Id { get; set; }

    public Guid TokenId { get; set; }

    public Guid ReferenceTokenId { get; set; }

    public Guid PriceSourceId { get; set; }

    public Guid? LiquidityPoolId { get; set; }

    public Guid TokenPriceCalculationMethodId { get; set; }

    public string Price { get; set; } = null!;

    public DateTime UpdateDate { get; set; }

    public virtual LiquidityPool? LiquidityPool { get; set; }

    public virtual PriceSource PriceSource { get; set; } = null!;

    public virtual Token ReferenceToken { get; set; } = null!;

    public virtual Token Token { get; set; } = null!;

    public virtual TokenPriceCalculationMethod TokenPriceCalculationMethod { get; set; } = null!;
}
