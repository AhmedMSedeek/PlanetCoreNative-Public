using System;
using System.Collections.Generic;

namespace PlanetCoreNative.DAL.ORM;

public partial class PoolRuleType
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<PoolRule> PoolRules { get; set; } = new List<PoolRule>();
}
