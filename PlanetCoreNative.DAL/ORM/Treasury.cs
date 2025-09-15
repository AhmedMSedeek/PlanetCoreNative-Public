using System;
using System.Collections.Generic;

namespace PlanetCoreNative.DAL.ORM;

public partial class Treasury
{
    public Guid Id { get; set; }

    public Guid PackageId { get; set; }

    public string ComponentAddress { get; set; } = null!;

    public int Order { get; set; }

    public DateTime CreationDate { get; set; }

    public virtual Package Package { get; set; } = null!;

    public virtual ICollection<TreasuryToken> TreasuryTokens { get; set; } = new List<TreasuryToken>();
}
