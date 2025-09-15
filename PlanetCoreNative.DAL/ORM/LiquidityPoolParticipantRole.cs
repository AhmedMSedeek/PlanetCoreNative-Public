using System;
using System.Collections.Generic;

namespace PlanetCoreNative.DAL.ORM;

public partial class LiquidityPoolParticipantRole
{
    public Guid Id { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<LiquidityPoolParticipant> LiquidityPoolParticipants { get; set; } = new List<LiquidityPoolParticipant>();
}
