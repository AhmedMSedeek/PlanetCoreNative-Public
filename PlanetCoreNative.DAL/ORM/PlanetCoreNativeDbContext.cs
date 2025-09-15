using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace PlanetCoreNative.DAL.ORM;

public partial class PlanetCoreNativeDbContext : DbContext
{
    public PlanetCoreNativeDbContext()
    {
    }

    public PlanetCoreNativeDbContext(DbContextOptions<PlanetCoreNativeDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<FeeRule> FeeRules { get; set; }

    public virtual DbSet<FeeRuleCollectionStrategy> FeeRuleCollectionStrategies { get; set; }

    public virtual DbSet<FeeRuleType> FeeRuleTypes { get; set; }

    public virtual DbSet<LiquidityPool> LiquidityPools { get; set; }

    public virtual DbSet<LiquidityPoolPart> LiquidityPoolParts { get; set; }

    public virtual DbSet<LiquidityPoolPartType> LiquidityPoolPartTypes { get; set; }

    public virtual DbSet<LiquidityPoolParticipant> LiquidityPoolParticipants { get; set; }

    public virtual DbSet<LiquidityPoolParticipantRole> LiquidityPoolParticipantRoles { get; set; }

    public virtual DbSet<LiquidityPoolStatus> LiquidityPoolStatuses { get; set; }

    public virtual DbSet<LiquidityPoolType> LiquidityPoolTypes { get; set; }

    public virtual DbSet<LiquidityPosition> LiquidityPositions { get; set; }

    public virtual DbSet<Package> Packages { get; set; }

    public virtual DbSet<PackageType> PackageTypes { get; set; }

    public virtual DbSet<PoolLiquidityType> PoolLiquidityTypes { get; set; }

    public virtual DbSet<PoolRule> PoolRules { get; set; }

    public virtual DbSet<PoolRuleType> PoolRuleTypes { get; set; }

    public virtual DbSet<PriceSource> PriceSources { get; set; }

    public virtual DbSet<Setting> Settings { get; set; }

    public virtual DbSet<Token> Tokens { get; set; }

    public virtual DbSet<TokenPrice> TokenPrices { get; set; }

    public virtual DbSet<TokenPriceCalculationMethod> TokenPriceCalculationMethods { get; set; }

    public virtual DbSet<Trade> Trades { get; set; }

    public virtual DbSet<TradeValue> TradeValues { get; set; }

    public virtual DbSet<Treasury> Treasuries { get; set; }

    public virtual DbSet<TreasuryToken> TreasuryTokens { get; set; }

    public virtual DbSet<VModifiedTokenPrice> VModifiedTokenPrices { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FeeRule>(entity =>
        {
            entity
                .ToTable("FeeRule")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("FeeRuleHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.HasIndex(e => e.FeeRuleCollectionStrategyId, "IX_FeeRule_FeeRuleCollectionStrategyId").HasFillFactor(80);

            entity.HasIndex(e => e.FeeRuleTypeId, "IX_FeeRule_FeeRuleTypeId").HasFillFactor(80);

            entity.HasIndex(e => e.TokenId, "IX_FeeRule_TokenId").HasFillFactor(80);

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.FeeRuleCollectionStrategyId).HasColumnName("FeeRuleCollectionStrategy_Id");
            entity.Property(e => e.FeeRuleTypeId).HasColumnName("FeeRuleType_Id");
            entity.Property(e => e.TokenId).HasColumnName("Token_Id");
            entity.Property(e => e.Value)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.HasOne(d => d.FeeRuleCollectionStrategy).WithMany(p => p.FeeRules)
                .HasForeignKey(d => d.FeeRuleCollectionStrategyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FeeRule_FeeRuleCollectionStrategy");

            entity.HasOne(d => d.FeeRuleType).WithMany(p => p.FeeRules)
                .HasForeignKey(d => d.FeeRuleTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FeeRule_FeeRuleType");

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.FeeRule)
                .HasForeignKey<FeeRule>(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FeeRule_PoolRule");

            entity.HasOne(d => d.Token).WithMany(p => p.FeeRules)
                .HasForeignKey(d => d.TokenId)
                .HasConstraintName("FK_FeeRule_Token");
        });

        modelBuilder.Entity<FeeRuleCollectionStrategy>(entity =>
        {
            entity
                .ToTable("FeeRuleCollectionStrategy")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("FeeRuleCollectionStrategyHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.HasIndex(e => e.IsEnabled, "IX_FeeRuleCollectionStrategy_IsEnabled").HasFillFactor(80);

            entity.HasIndex(e => e.Order, "UC_FeeRuleCollectionStrategy_Order").IsUnique();

            entity.HasIndex(e => e.Value, "UC_FeeRuleCollectionStrategy_Value").IsUnique();

            entity.HasIndex(e => e.IsDefaultSelection, "UX_FeeRuleCollectionStrategy_IsDefaultSelection_True")
                .IsUnique()
                .HasFilter("([IsDefaultSelection]=(1))")
                .HasFillFactor(80);

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Name).HasMaxLength(250);
        });

        modelBuilder.Entity<FeeRuleType>(entity =>
        {
            entity
                .ToTable("FeeRuleType")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("FeeRuleTypeHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.HasIndex(e => e.Order, "UC_FeeRuleType_Order").IsUnique();

            entity.HasIndex(e => e.Value, "UC_FeeRuleType_Value").IsUnique();

            entity.HasIndex(e => e.IsDefaultSelection, "UX_FeeRuleType_IsDefaultSelection_True")
                .IsUnique()
                .HasFilter("([IsDefaultSelection]=(1))")
                .HasFillFactor(80);

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Name).HasMaxLength(250);
        });

        modelBuilder.Entity<LiquidityPool>(entity =>
        {
            entity
                .ToTable("LiquidityPool")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("LiquidityPoolHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.HasIndex(e => e.CreationDate, "IX_LiquidityPool_CreationDate").HasFillFactor(80);

            entity.HasIndex(e => e.LiquidityPoolStatusId, "IX_LiquidityPool_LiquidityPoolStatusId");

            entity.HasIndex(e => e.LiquidityPoolTypeId, "IX_LiquidityPool_LiquidityPoolTypeId");

            entity.HasIndex(e => e.PackageId, "IX_LiquidityPool_PackageId").HasFillFactor(80);

            entity.HasIndex(e => e.PoolLiquidityTypeId, "IX_LiquidityPool_PoolLiquidityTypeId").HasFillFactor(80);

            entity.HasIndex(e => e.ComponentAddress, "UC_LiquidityPool_ComponentAddress").IsUnique();

            entity.HasIndex(e => e.Order, "UC_LiquidityPool_Order").IsUnique();

            entity.HasIndex(e => e.LpbadgeAddress, "UX_LiquidityPool_LPBadgeAddress")
                .IsUnique()
                .HasFilter("([LPBadgeAddress] IS NOT NULL)")
                .HasFillFactor(80);

            entity.HasIndex(e => e.LiquidityMiningTokenAddress, "UX_LiquidityPool_LiquidityMiningTokenAddress")
                .IsUnique()
                .HasFilter("([LiquidityMiningTokenAddress] IS NOT NULL)")
                .HasFillFactor(80);

            entity.HasIndex(e => e.PoolManagerBadgeAddress, "UX_LiquidityPool_PoolManagerBadgeAddress")
                .IsUnique()
                .HasFilter("([PoolManagerBadgeAddress] IS NOT NULL)")
                .HasFillFactor(80);

            entity.HasIndex(e => e.PoolMemberBadgeAddress, "UX_LiquidityPool_PoolMemberBadgeAddress")
                .IsUnique()
                .HasFilter("([PoolMemberBadgeAddress] IS NOT NULL)")
                .HasFillFactor(80);

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.ComponentAddress)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.LiquidityMiningTokenAddress)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.LiquidityPoolStatusId).HasColumnName("LiquidityPoolStatus_Id");
            entity.Property(e => e.LiquidityPoolTypeId).HasColumnName("LiquidityPoolType_Id");
            entity.Property(e => e.LpbadgeAddress)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("LPBadgeAddress");
            entity.Property(e => e.Name).HasMaxLength(250);
            entity.Property(e => e.PackageId).HasColumnName("Package_Id");
            entity.Property(e => e.PoolLiquidityTypeId).HasColumnName("PoolLiquidityType_Id");
            entity.Property(e => e.PoolManagerBadgeAddress)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.PoolMemberBadgeAddress)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.TotalLpamount)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("TotalLPAmount");

            entity.HasOne(d => d.LiquidityPoolStatus).WithMany(p => p.LiquidityPools)
                .HasForeignKey(d => d.LiquidityPoolStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LiquidityPool_LiquidityPoolStatus");

            entity.HasOne(d => d.LiquidityPoolType).WithMany(p => p.LiquidityPools)
                .HasForeignKey(d => d.LiquidityPoolTypeId)
                .HasConstraintName("FK_LiquidityPool_LiquidityPoolType");

            entity.HasOne(d => d.Package).WithMany(p => p.LiquidityPools)
                .HasForeignKey(d => d.PackageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LiquidityPool_Package");

            entity.HasOne(d => d.PoolLiquidityType).WithMany(p => p.LiquidityPools)
                .HasForeignKey(d => d.PoolLiquidityTypeId)
                .HasConstraintName("FK_LiquidityPool_PoolLiquidityType");
        });

        modelBuilder.Entity<LiquidityPoolPart>(entity =>
        {
            entity
                .ToTable("LiquidityPoolPart")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("LiquidityPoolPartHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.HasIndex(e => e.LiquidityPoolPartTypeId, "IX_LiquidityPoolPart_LiquidityPoolPartTypeId").HasFillFactor(80);

            entity.HasIndex(e => e.TokenId, "IX_LiquidityPoolPart_TokenId").HasFillFactor(80);

            entity.HasIndex(e => new { e.LiquidityPoolId, e.LiquidityPoolPartTypeId, e.TokenId }, "UC_LiquidityPoolPart_LiquidityPoolId_LiquidityPoolPartTypeId_TokenId").IsUnique();

            entity.HasIndex(e => new { e.LiquidityPoolId, e.Order }, "UC_LiquidityPoolPart_LiquidityPoolId_Order").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Amount)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.LiquidityPoolId).HasColumnName("LiquidityPool_Id");
            entity.Property(e => e.LiquidityPoolPartTypeId).HasColumnName("LiquidityPoolPartType_Id");
            entity.Property(e => e.TokenId).HasColumnName("Token_Id");
            entity.Property(e => e.Vault).HasMaxLength(250);
            entity.Property(e => e.Weight)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.HasOne(d => d.LiquidityPool).WithMany(p => p.LiquidityPoolParts)
                .HasForeignKey(d => d.LiquidityPoolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LiquidityPoolPart_LiquidityPool");

            entity.HasOne(d => d.LiquidityPoolPartType).WithMany(p => p.LiquidityPoolParts)
                .HasForeignKey(d => d.LiquidityPoolPartTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LiquidityPoolPart_LiquidityPoolPartType");

            entity.HasOne(d => d.Token).WithMany(p => p.LiquidityPoolParts)
                .HasForeignKey(d => d.TokenId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LiquidityPoolPart_Token");
        });

        modelBuilder.Entity<LiquidityPoolPartType>(entity =>
        {
            entity
                .ToTable("LiquidityPoolPartType")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("LiquidityPoolPartTypeHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Name).HasMaxLength(250);
        });

        modelBuilder.Entity<LiquidityPoolParticipant>(entity =>
        {
            entity
                .ToTable("LiquidityPoolParticipant")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("LiquidityPoolParticipantHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.HasIndex(e => e.LiquidityPoolId, "IX_LiquidityPoolParticipant_LiquidityPoolId").HasFillFactor(80);

            entity.HasIndex(e => e.LiquidityPoolParticipantRoleId, "IX_LiquidityPoolParticipant_LiquidityPoolParticipantRoleId").HasFillFactor(80);

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.AccountAddress).HasMaxLength(250);
            entity.Property(e => e.BadgeId).HasMaxLength(250);
            entity.Property(e => e.LiquidityPoolId).HasColumnName("LiquidityPool_Id");
            entity.Property(e => e.LiquidityPoolParticipantRoleId).HasColumnName("LiquidityPoolParticipantRole_Id");

            entity.HasOne(d => d.LiquidityPool).WithMany(p => p.LiquidityPoolParticipants)
                .HasForeignKey(d => d.LiquidityPoolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LiquidityPoolPaticipant_LiquidityPool");

            entity.HasOne(d => d.LiquidityPoolParticipantRole).WithMany(p => p.LiquidityPoolParticipants)
                .HasForeignKey(d => d.LiquidityPoolParticipantRoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LiquidityPoolPaticipant_LiquidityPoolParticipantRole");
        });

        modelBuilder.Entity<LiquidityPoolParticipantRole>(entity =>
        {
            entity
                .ToTable("LiquidityPoolParticipantRole")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("LiquidityPoolParticipantRoleHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<LiquidityPoolStatus>(entity =>
        {
            entity
                .ToTable("LiquidityPoolStatus")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("LiquidityPoolStatusHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Name).HasMaxLength(250);
        });

        modelBuilder.Entity<LiquidityPoolType>(entity =>
        {
            entity
                .ToTable("LiquidityPoolType")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("LiquidityPoolTypeHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Name).HasMaxLength(250);
        });

        modelBuilder.Entity<LiquidityPosition>(entity =>
        {
            entity
                .ToTable("LiquidityPosition")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("LiquidityPositionHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.HasIndex(e => e.LpbadgeId, "UC_LiquidityPosition_LPBadgeId").IsUnique();

            entity.HasIndex(e => new { e.LiquidityPoolId, e.Order }, "UC_LiquidityPosition_LiquidityPoolId_Order").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.AccountAddress).HasMaxLength(250);
            entity.Property(e => e.LiquidityPoolId).HasColumnName("LiquidityPool_Id");
            entity.Property(e => e.Lpamount)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("LPAmount");
            entity.Property(e => e.LpbadgeId)
                .HasMaxLength(250)
                .HasColumnName("LPBadgeId");

            entity.HasOne(d => d.LiquidityPool).WithMany(p => p.LiquidityPositions)
                .HasForeignKey(d => d.LiquidityPoolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LiquidityPosition_LiquidityPool");
        });

        modelBuilder.Entity<Package>(entity =>
        {
            entity
                .ToTable("Package")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("PackageHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.HasIndex(e => e.CreationDate, "IX_Package_CreationDate").HasFillFactor(80);

            entity.HasIndex(e => e.PackageTypeId, "IX_Package_PackageTypeId").HasFillFactor(80);

            entity.HasIndex(e => e.Address, "UC_Package_Address").IsUnique();

            entity.HasIndex(e => e.Order, "UC_Package_Order").IsUnique();

            entity.HasIndex(e => new { e.PackageTypeId, e.Version }, "UC_Package_PackageTypeId_Version").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Address).HasMaxLength(250);
            entity.Property(e => e.LastSyncTxId)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Name).HasMaxLength(250);
            entity.Property(e => e.PackageTypeId).HasColumnName("PackageType_Id");
            entity.Property(e => e.TradeLastSyncTimestamp).HasColumnName("Trade_LastSyncTimestamp");
            entity.Property(e => e.TradeLastSyncTxId)
                .HasMaxLength(250)
                .HasColumnName("Trade_LastSyncTxId");
            entity.Property(e => e.Version).HasMaxLength(100);

            entity.HasOne(d => d.PackageType).WithMany(p => p.Packages)
                .HasForeignKey(d => d.PackageTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Package_PackageType");
        });

        modelBuilder.Entity<PackageType>(entity =>
        {
            entity
                .ToTable("PackageType")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("PackageTypeHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Name).HasMaxLength(250);
        });

        modelBuilder.Entity<PoolLiquidityType>(entity =>
        {
            entity
                .ToTable("PoolLiquidityType")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("PoolLiquidityTypeHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.HasIndex(e => e.Order, "UC_PoolLiquidityType_Order").IsUnique();

            entity.HasIndex(e => e.Value, "UC_PoolLiquidityType_Value").IsUnique();

            entity.HasIndex(e => e.IsDefaultSelection, "UX_PoolLiquidityType_IsDefaultSelection_True")
                .IsUnique()
                .HasFilter("([IsDefaultSelection]=(1))")
                .HasFillFactor(80);

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Name).HasMaxLength(250);
        });

        modelBuilder.Entity<PoolRule>(entity =>
        {
            entity
                .ToTable("PoolRule")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("PoolRuleHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.HasIndex(e => e.LiquidityPoolId, "IX_PoolRule_LiquidityPoolId").HasFillFactor(80);

            entity.HasIndex(e => e.PoolRuleTypeId, "IX_PoolRule_PoolRuleTypeId").HasFillFactor(80);

            entity.HasIndex(e => new { e.LiquidityPoolId, e.Order }, "UC_PoolRule_LiquidityPoolId_Order").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.LiquidityPoolId).HasColumnName("LiquidityPool_Id");
            entity.Property(e => e.PoolRuleTypeId).HasColumnName("PoolRuleType_Id");

            entity.HasOne(d => d.LiquidityPool).WithMany(p => p.PoolRules)
                .HasForeignKey(d => d.LiquidityPoolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PoolRule_LiquidityPool");

            entity.HasOne(d => d.PoolRuleType).WithMany(p => p.PoolRules)
                .HasForeignKey(d => d.PoolRuleTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PoolRule_PoolRuleType");
        });

        modelBuilder.Entity<PoolRuleType>(entity =>
        {
            entity
                .ToTable("PoolRuleType")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("PoolRuleTypeHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Name).HasMaxLength(250);
        });

        modelBuilder.Entity<PriceSource>(entity =>
        {
            entity
                .ToTable("PriceSource")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("PriceSourceHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Name).HasMaxLength(250);
        });

        modelBuilder.Entity<Setting>(entity =>
        {
            entity
                .ToTable("Setting")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("SettingHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.HasIndex(e => e.Name, "UC_Setting_Name").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Name).HasMaxLength(250);
        });

        modelBuilder.Entity<Token>(entity =>
        {
            entity
                .ToTable("Token")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("TokenHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.HasIndex(e => e.CreationDate, "IX_Token_CreationDate").HasFillFactor(80);

            entity.HasIndex(e => e.Order, "UC_Token_Order").IsUnique();

            entity.HasIndex(e => e.ResourceAddress, "UC_Token_ResourceAddress").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.IconUrl)
                .HasMaxLength(250)
                .HasColumnName("IconURL");
            entity.Property(e => e.Name).HasMaxLength(250);
            entity.Property(e => e.ResourceAddress).HasMaxLength(250);
            entity.Property(e => e.Symbol).HasMaxLength(250);
        });

        modelBuilder.Entity<TokenPrice>(entity =>
        {
            entity
                .ToTable("TokenPrice")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("TokenPriceHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.HasIndex(e => e.LiquidityPoolId, "IX_TokenPrice_LiquidityPoolId").HasFillFactor(80);

            entity.HasIndex(e => e.PriceSourceId, "IX_TokenPrice_PriceSourceId").HasFillFactor(80);

            entity.HasIndex(e => e.ReferenceTokenId, "IX_TokenPrice_ReferenceTokenId").HasFillFactor(80);

            entity.HasIndex(e => e.TokenPriceCalculationMethodId, "IX_TokenPrice_TokenPriceCalculationMethodId").HasFillFactor(80);

            entity.HasIndex(e => e.UpdateDate, "IX_TokenPrice_UpdateDate").HasFillFactor(80);

            entity.HasIndex(e => new { e.TokenId, e.ReferenceTokenId, e.PriceSourceId, e.LiquidityPoolId, e.TokenPriceCalculationMethodId }, "UC_TokenPrice_PriceAttributes").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.LiquidityPoolId).HasColumnName("LiquidityPool_Id");
            entity.Property(e => e.Price)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.PriceSourceId).HasColumnName("PriceSource_Id");
            entity.Property(e => e.ReferenceTokenId).HasColumnName("ReferenceToken_Id");
            entity.Property(e => e.TokenId).HasColumnName("Token_Id");
            entity.Property(e => e.TokenPriceCalculationMethodId).HasColumnName("TokenPriceCalculationMethod_Id");

            entity.HasOne(d => d.LiquidityPool).WithMany(p => p.TokenPrices)
                .HasForeignKey(d => d.LiquidityPoolId)
                .HasConstraintName("FK_TokenPrice_LiquidityPool");

            entity.HasOne(d => d.PriceSource).WithMany(p => p.TokenPrices)
                .HasForeignKey(d => d.PriceSourceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TokenPrice_PriceSource");

            entity.HasOne(d => d.ReferenceToken).WithMany(p => p.TokenPriceReferenceTokens)
                .HasForeignKey(d => d.ReferenceTokenId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TokenPrice_ReferenceToken");

            entity.HasOne(d => d.Token).WithMany(p => p.TokenPriceTokens)
                .HasForeignKey(d => d.TokenId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TokenPrice_Token");

            entity.HasOne(d => d.TokenPriceCalculationMethod).WithMany(p => p.TokenPrices)
                .HasForeignKey(d => d.TokenPriceCalculationMethodId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TokenPrice_TokenPriceCalculationMethod");
        });

        modelBuilder.Entity<TokenPriceCalculationMethod>(entity =>
        {
            entity
                .ToTable("TokenPriceCalculationMethod")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("TokenPriceCalculationMethodHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Name).HasMaxLength(250);
        });

        modelBuilder.Entity<Trade>(entity =>
        {
            entity
                .ToTable("Trade")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("TradeHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.HasIndex(e => e.Id, "ix_Trade_Id").HasFillFactor(80);

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.FromAmount).HasMaxLength(250);
            entity.Property(e => e.FromTokenId).HasColumnName("FromToken_Id");
            entity.Property(e => e.LiquidityPoolId).HasColumnName("LiquidityPool_Id");
            entity.Property(e => e.ToAmount).HasMaxLength(250);
            entity.Property(e => e.ToTokenId).HasColumnName("ToToken_Id");
            entity.Property(e => e.TransactionHash).HasMaxLength(250);

            entity.HasOne(d => d.FromToken).WithMany(p => p.TradeFromTokens)
                .HasForeignKey(d => d.FromTokenId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FROMTOKEN_Trade");

            entity.HasOne(d => d.LiquidityPool).WithMany(p => p.Trades)
                .HasForeignKey(d => d.LiquidityPoolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LiquidityPool_Trade");

            entity.HasOne(d => d.ToToken).WithMany(p => p.TradeToTokens)
                .HasForeignKey(d => d.ToTokenId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TOTOKEN_Trade");
        });

        modelBuilder.Entity<TradeValue>(entity =>
        {
            entity
                .ToTable("TradeValue")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("TradeValueHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.HasIndex(e => e.ReferenceTokenId, "IX_TradeValue_ReferenceTokenId");

            entity.HasIndex(e => e.TradeId, "IX_TradeValue_TradeId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.ReferenceTokenId).HasColumnName("ReferenceToken_Id");
            entity.Property(e => e.TradeId).HasColumnName("Trade_Id");
            entity.Property(e => e.Value)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.HasOne(d => d.ReferenceToken).WithMany(p => p.TradeValues)
                .HasForeignKey(d => d.ReferenceTokenId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TradeValue_ReferenceToken");

            entity.HasOne(d => d.Trade).WithMany(p => p.TradeValues)
                .HasForeignKey(d => d.TradeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TradeValue_Trade");
        });

        modelBuilder.Entity<Treasury>(entity =>
        {
            entity
                .ToTable("Treasury")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("TreasuryHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.HasIndex(e => e.CreationDate, "IX_Treasury_CreationDate").HasFillFactor(80);

            entity.HasIndex(e => e.PackageId, "IX_Treasury_PackageId").HasFillFactor(80);

            entity.HasIndex(e => e.ComponentAddress, "UC_Treasury_ComponentAddress").IsUnique();

            entity.HasIndex(e => e.Order, "UC_Treasury_Order").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.ComponentAddress)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.PackageId).HasColumnName("Package_Id");

            entity.HasOne(d => d.Package).WithMany(p => p.Treasuries)
                .HasForeignKey(d => d.PackageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Treasury_Package");
        });

        modelBuilder.Entity<TreasuryToken>(entity =>
        {
            entity
                .ToTable("TreasuryToken")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("TreasuryTokenHistory", "History");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.HasIndex(e => e.TokenId, "IX_TreasuryToken_TokenId").HasFillFactor(80);

            entity.HasIndex(e => e.Order, "UC_TreasuryToken_Order").IsUnique();

            entity.HasIndex(e => new { e.TreasuryId, e.TokenId }, "UC_TreasuryToken_TreasuryId_TokenId").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Amount)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.TokenId).HasColumnName("Token_Id");
            entity.Property(e => e.TreasuryId).HasColumnName("Treasury_Id");

            entity.HasOne(d => d.Token).WithMany(p => p.TreasuryTokens)
                .HasForeignKey(d => d.TokenId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TreasuryToken_Token");

            entity.HasOne(d => d.Treasury).WithMany(p => p.TreasuryTokens)
                .HasForeignKey(d => d.TreasuryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TreasuryToken_Treasury");
        });

        modelBuilder.Entity<VModifiedTokenPrice>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_ModifiedTokenPrice");

            entity.Property(e => e.LiquidityPoolId).HasColumnName("LiquidityPool_Id");
            entity.Property(e => e.Price).HasMaxLength(250);
            entity.Property(e => e.PriceSourceId).HasColumnName("PriceSource_Id");
            entity.Property(e => e.ReferenceTokenId).HasColumnName("ReferenceToken_Id");
            entity.Property(e => e.TokenId).HasColumnName("Token_Id");
            entity.Property(e => e.TokenPriceCalculationMethodId).HasColumnName("TokenPriceCalculationMethod_Id");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
