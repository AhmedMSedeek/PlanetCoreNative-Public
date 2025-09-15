using System;
using System.Collections.Generic;

namespace PlanetCoreNative.DAL.ORM;

public partial class VModifiedTokenPrice
{
    public Guid? Id { get; set; }

    public Guid TokenId { get; set; }

    public Guid ReferenceTokenId { get; set; }

    public Guid? PriceSourceId { get; set; }

    public Guid? LiquidityPoolId { get; set; }

    public Guid TokenPriceCalculationMethodId { get; set; }

    public string Price { get; set; } = null!;

    public DateTime UpdateDate { get; set; }

    public DateTime ValidFrom { get; set; }

    public DateTime ValidTo { get; set; }
}
