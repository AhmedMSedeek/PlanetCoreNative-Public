using System;
using System.Collections.Generic;

namespace PlanetCoreNative.DAL.ORM;

public partial class TreasuryToken
{
    public Guid Id { get; set; }

    public Guid TreasuryId { get; set; }

    public Guid TokenId { get; set; }

    public string Amount { get; set; } = null!;

    public int Order { get; set; }

    public virtual Token Token { get; set; } = null!;

    public virtual Treasury Treasury { get; set; } = null!;
}
