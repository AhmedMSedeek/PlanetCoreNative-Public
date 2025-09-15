using System;
using System.Collections.Generic;

namespace PlanetCoreNative.DAL.ORM;

public partial class Trade
{
    public Guid Id { get; set; }

    public Guid LiquidityPoolId { get; set; }

    public Guid FromTokenId { get; set; }

    public Guid ToTokenId { get; set; }

    public string FromAmount { get; set; } = null!;

    public string ToAmount { get; set; } = null!;

    public string TransactionHash { get; set; } = null!;

    public DateTime TimeStamp { get; set; }

    public int TransactionTradeNumber { get; set; }

    public virtual Token FromToken { get; set; } = null!;

    public virtual LiquidityPool LiquidityPool { get; set; } = null!;

    public virtual Token ToToken { get; set; } = null!;

    public virtual ICollection<TradeValue> TradeValues { get; set; } = new List<TradeValue>();
}
