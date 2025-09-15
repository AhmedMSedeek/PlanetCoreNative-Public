using System;
using System.Collections.Generic;

namespace PlanetCoreNative.DAL.ORM;

public partial class FeeRule
{
    public Guid Id { get; set; }

    public Guid FeeRuleTypeId { get; set; }

    public string? Value { get; set; }

    public Guid? TokenId { get; set; }

    public Guid FeeRuleCollectionStrategyId { get; set; }

    public virtual FeeRuleCollectionStrategy FeeRuleCollectionStrategy { get; set; } = null!;

    public virtual FeeRuleType FeeRuleType { get; set; } = null!;

    public virtual PoolRule IdNavigation { get; set; } = null!;

    public virtual Token? Token { get; set; }
}
