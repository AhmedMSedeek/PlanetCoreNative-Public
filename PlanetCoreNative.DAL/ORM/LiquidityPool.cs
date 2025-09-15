using System;
using System.Collections.Generic;

namespace PlanetCoreNative.DAL.ORM;

public partial class LiquidityPool
{
    public Guid Id { get; set; }

    public string? Name { get; set; }

    public Guid? PoolLiquidityTypeId { get; set; }

    public string ComponentAddress { get; set; } = null!;

    public int Order { get; set; }

    public string? PoolManagerBadgeAddress { get; set; }

    public string? PoolMemberBadgeAddress { get; set; }

    public string? LpbadgeAddress { get; set; }

    public string? LiquidityMiningTokenAddress { get; set; }

    public Guid PackageId { get; set; }

    public string? TotalLpamount { get; set; }

    public DateTime CreationDate { get; set; }

    public Guid? LiquidityPoolTypeId { get; set; }

    public Guid LiquidityPoolStatusId { get; set; }

    public bool? EnableWeightsChanging { get; set; }

    public virtual ICollection<LiquidityPoolParticipant> LiquidityPoolParticipants { get; set; } = new List<LiquidityPoolParticipant>();

    public virtual ICollection<LiquidityPoolPart> LiquidityPoolParts { get; set; } = new List<LiquidityPoolPart>();

    public virtual LiquidityPoolStatus LiquidityPoolStatus { get; set; } = null!;

    public virtual LiquidityPoolType? LiquidityPoolType { get; set; }

    public virtual ICollection<LiquidityPosition> LiquidityPositions { get; set; } = new List<LiquidityPosition>();

    public virtual Package Package { get; set; } = null!;

    public virtual PoolLiquidityType? PoolLiquidityType { get; set; }

    public virtual ICollection<PoolRule> PoolRules { get; set; } = new List<PoolRule>();

    public virtual ICollection<TokenPrice> TokenPrices { get; set; } = new List<TokenPrice>();

    public virtual ICollection<Trade> Trades { get; set; } = new List<Trade>();
}
