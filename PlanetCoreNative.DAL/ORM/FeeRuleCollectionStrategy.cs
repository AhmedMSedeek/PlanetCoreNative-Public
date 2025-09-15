using System;
using System.Collections.Generic;

namespace PlanetCoreNative.DAL.ORM;

public partial class FeeRuleCollectionStrategy
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public int Value { get; set; }

    public int Order { get; set; }

    public bool IsEnabled { get; set; }

    public bool IsDefaultSelection { get; set; }

    public virtual ICollection<FeeRule> FeeRules { get; set; } = new List<FeeRule>();
}
