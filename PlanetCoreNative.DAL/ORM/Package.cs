using System;
using System.Collections.Generic;

namespace PlanetCoreNative.DAL.ORM;

public partial class Package
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Address { get; set; } = null!;

    public int Order { get; set; }

    public Guid PackageTypeId { get; set; }

    public DateTime? LastSyncTimestamp { get; set; }

    public string? LastSyncTxId { get; set; }

    public DateTime CreationDate { get; set; }

    public string? Version { get; set; }

    public string? TradeLastSyncTxId { get; set; }

    public DateTime? TradeLastSyncTimestamp { get; set; }

    public virtual ICollection<LiquidityPool> LiquidityPools { get; set; } = new List<LiquidityPool>();

    public virtual PackageType PackageType { get; set; } = null!;

    public virtual ICollection<Treasury> Treasuries { get; set; } = new List<Treasury>();
}
