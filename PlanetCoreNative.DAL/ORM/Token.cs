using System;
using System.Collections.Generic;

namespace PlanetCoreNative.DAL.ORM;

public partial class Token
{
    public Guid Id { get; set; }

    public string? Name { get; set; }

    public string? Symbol { get; set; }

    public string? IconUrl { get; set; }

    public string? ResourceAddress { get; set; }

    public int Order { get; set; }

    public DateTime CreationDate { get; set; }

    public virtual ICollection<FeeRule> FeeRules { get; set; } = new List<FeeRule>();

    public virtual ICollection<LiquidityPoolPart> LiquidityPoolParts { get; set; } = new List<LiquidityPoolPart>();

    public virtual ICollection<TokenPrice> TokenPriceReferenceTokens { get; set; } = new List<TokenPrice>();

    public virtual ICollection<TokenPrice> TokenPriceTokens { get; set; } = new List<TokenPrice>();

    public virtual ICollection<Trade> TradeFromTokens { get; set; } = new List<Trade>();

    public virtual ICollection<Trade> TradeToTokens { get; set; } = new List<Trade>();

    public virtual ICollection<TradeValue> TradeValues { get; set; } = new List<TradeValue>();

    public virtual ICollection<TreasuryToken> TreasuryTokens { get; set; } = new List<TreasuryToken>();
}
