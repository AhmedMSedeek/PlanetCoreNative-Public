using System;
using System.Collections.Generic;

namespace PlanetCoreNative.DAL.ORM;

public partial class TokenPriceCalculationMethod
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<TokenPrice> TokenPrices { get; set; } = new List<TokenPrice>();
}
