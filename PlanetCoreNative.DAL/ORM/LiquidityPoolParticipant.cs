using System;
using System.Collections.Generic;

namespace PlanetCoreNative.DAL.ORM;

public partial class LiquidityPoolParticipant
{
    public Guid Id { get; set; }

    public Guid LiquidityPoolId { get; set; }

    public Guid LiquidityPoolParticipantRoleId { get; set; }

    public string BadgeId { get; set; } = null!;

    public string? AccountAddress { get; set; }

    public virtual LiquidityPool LiquidityPool { get; set; } = null!;

    public virtual LiquidityPoolParticipantRole LiquidityPoolParticipantRole { get; set; } = null!;
}
