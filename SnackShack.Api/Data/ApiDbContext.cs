using System.Text.Json;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using SnackShack.Api.Admin;
using SnackShack.Api.Ads;
using SnackShack.Api.Auth;
using SnackShack.Api.Bugs;
using SnackShack.Api.Game;
using SnackShack.Api.Purchases;
using SnackShack.Shared;

namespace SnackShack.Api.Data;

/// <summary>
/// An account, made in the game or the web admin. Its game is a <see cref="Player"/>; the web admin lets it in once it has a
/// role (<see cref="AdminUserRole"/>), which the first SuperAdmins get from Admin__BootstrapEmails.
/// </summary>
public class AppUser : IdentityUser
{
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public class RefreshToken
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string UserId { get; set; } = "";

    /// <summary>SHA-256 of the token. The token itself is never stored, so a database leak doesn't hand out sessions.</summary>
    public string TokenHash { get; set; } = "";

    /// <summary>All tokens descended from one sign-in. Reusing a rotated token revokes the whole family.</summary>
    public Guid FamilyId { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
}

/// <summary>Accounts and their games, purchases and ads, and what the web admin keeps.</summary>
public class ApiDbContext(DbContextOptions<ApiDbContext> options) : IdentityUserContext<AppUser>(options)
{
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<AdminRoleDefinition> AdminRoles => Set<AdminRoleDefinition>();
    public DbSet<AdminUserRole> AdminUserRoles => Set<AdminUserRole>();
    /// <summary>The web admin's Bugs: one report per distinct error, and each time one happened (Bugs/ErrorReports.cs).</summary>
    public DbSet<ErrorReport> ErrorReports => Set<ErrorReport>();
    public DbSet<ServerError> ServerErrors => Set<ServerError>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<PlayerOp> PlayerOps => Set<PlayerOp>();
    public DbSet<PlayerGrant> PlayerGrants => Set<PlayerGrant>();
    public DbSet<StorePurchase> StorePurchases => Set<StorePurchase>();
    /// <summary>What admins change on the web admin's Settings (ServerSettings.cs).</summary>
    public DbSet<ServerSetting> Settings => Set<ServerSetting>();
    /// <summary>Settings kept for an email whatever account has it (web admin › Email rules, Auth/EmailRules.cs).</summary>
    public DbSet<EmailRule> EmailRules => Set<EmailRule>();
    /// <summary>Costs and earnings entered on the web admin's Finances.</summary>
    public DbSet<FinanceEntry> FinanceEntries => Set<FinanceEntry>();
    /// <summary>The company's shared mailboxes on the web admin's Mail (Mail/MailboxService.cs).</summary>
    public DbSet<MailAccount> MailAccounts => Set<MailAccount>();
    /// <summary>Rewarded ads watched for sugar or cash (Ads/AdRewards.cs).</summary>
    public DbSet<AdReward> AdRewards => Set<AdReward>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);

        model.Entity<RefreshToken>(b =>
        {
            b.ToTable("refresh_tokens");
            b.Property(t => t.TokenHash).HasMaxLength(64);
            b.HasIndex(t => t.TokenHash).IsUnique();
            b.HasIndex(t => t.FamilyId);
            b.HasOne<AppUser>().WithMany().HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        model.Entity<AdminRoleDefinition>(b =>
        {
            b.ToTable("admin_roles");
            b.HasKey(r => r.Name);
            b.Property(r => r.Name).HasMaxLength(AdminRoleDefinition.NameLength);
            b.Property(r => r.Description).HasMaxLength(300);
        });

        // Who has which web admin roles (any number each). Gone with the account; a role with people can't be deleted.
        model.Entity<AdminUserRole>(b =>
        {
            b.ToTable("admin_user_roles");
            b.HasKey(r => new { r.UserId, r.RoleName });
            b.Property(r => r.RoleName).HasMaxLength(AdminRoleDefinition.NameLength);
            b.HasIndex(r => r.RoleName);
            b.HasOne<AppUser>().WithMany().HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne<AdminRoleDefinition>().WithMany().HasForeignKey(r => r.RoleName).OnDelete(DeleteBehavior.Restrict);
        });

        model.Entity<ErrorReport>(b =>
        {
            b.ToTable("error_reports");
            b.Property(e => e.Fingerprint).HasMaxLength(64);
            b.HasIndex(e => e.Fingerprint).IsUnique();
            b.Property(e => e.Source).HasMaxLength(32);
            b.Property(e => e.Type).HasMaxLength(256);
            b.Property(e => e.Message).HasMaxLength(2048);
            b.Property(e => e.Where).HasMaxLength(512);
            b.Property(e => e.LatestVersion).HasMaxLength(64);
            b.Property(e => e.Note).HasMaxLength(2000);
            b.Property(e => e.UserIds).HasColumnType("jsonb");
            b.HasIndex(e => new { e.Status, e.LastSeen });
        });

        // Each time an error happened, under its report. Not tied to an account: it stays after the account goes.
        model.Entity<ServerError>(b =>
        {
            b.ToTable("server_errors");
            b.Property(e => e.Method).HasMaxLength(16);
            b.Property(e => e.Path).HasMaxLength(512);
            b.Property(e => e.UserId).HasMaxLength(450);
            b.Property(e => e.Type).HasMaxLength(256);
            b.Property(e => e.Message).HasMaxLength(2048);
            b.Property(e => e.TraceId).HasMaxLength(128);
            b.Property(e => e.Source).HasMaxLength(32);
            b.Property(e => e.AppVersion).HasMaxLength(64);
            b.Property(e => e.Device).HasMaxLength(256);
            b.HasIndex(e => e.At);
            b.HasIndex(e => e.ReportId);
        });

        model.Entity<Player>(b =>
        {
            b.ToTable("players");
            b.HasKey(p => p.UserId);
            b.Property(p => p.State).HasColumnType("jsonb").HasConversion(
                v => JsonSerializer.Serialize(v, JsonSerializerOptions.Default),
                v => JsonSerializer.Deserialize<PlayerState>(v, JsonSerializerOptions.Default)!,
                new ValueComparer<PlayerState>(
                    (a, c) => JsonSerializer.Serialize(a, JsonSerializerOptions.Default) == JsonSerializer.Serialize(c, JsonSerializerOptions.Default),
                    v => v.Cash, v => v.Clone()));
            b.Property(p => p.Platform).HasMaxLength(32);
            b.Property(p => p.AppVersion).HasMaxLength(64);
            b.HasIndex(p => p.UpdatedAt);
            b.HasOne<AppUser>().WithOne().HasForeignKey<Player>(p => p.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        model.Entity<PlayerOp>(b =>
        {
            b.ToTable("player_ops");
            b.HasKey(o => new { o.UserId, o.OpId });
            b.Property(o => o.OpId).HasMaxLength(64);
            b.Property(o => o.Kind).HasMaxLength(16);
            b.Property(o => o.Target).HasMaxLength(64);
            b.Property(o => o.Error).HasMaxLength(200);
            b.HasIndex(o => new { o.UserId, o.ReceivedAt });
            b.HasIndex(o => new { o.Kind, o.ReceivedAt });
            b.HasOne<AppUser>().WithMany().HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        model.Entity<PlayerGrant>(b =>
        {
            b.ToTable("player_grants");
            b.Property(g => g.Source).HasMaxLength(16);
            b.Property(g => g.Note).HasMaxLength(300);
            b.HasIndex(g => new { g.UserId, g.At });
            b.HasOne<AppUser>().WithMany().HasForeignKey(g => g.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // Kept when the account goes, without saying whose it was, so it can't be used again and the sums stay right.
        model.Entity<StorePurchase>(b =>
        {
            b.ToTable("store_purchases");
            b.Property(p => p.Store).HasMaxLength(16);
            b.Property(p => p.TransactionId).HasMaxLength(1024);
            b.Property(p => p.OrderId).HasMaxLength(128);
            b.Property(p => p.ProductId).HasMaxLength(64);
            b.HasIndex(p => new { p.Store, p.TransactionId }).IsUnique();
            b.HasIndex(p => p.At);
            b.HasOne<AppUser>().WithMany().HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.SetNull);
        });

        model.Entity<ServerSetting>(b =>
        {
            b.ToTable("server_settings");
            b.HasKey(s => s.Key);
            b.Property(s => s.Key).HasMaxLength(64);
            b.Property(s => s.Value).HasMaxLength(2000);
        });

        model.Entity<EmailRule>(b =>
        {
            b.ToTable("email_rules");
            b.HasKey(r => r.NormalizedEmail);
            b.Property(r => r.NormalizedEmail).HasMaxLength(256);
            b.Property(r => r.Email).HasMaxLength(256);
            b.Property(r => r.Note).HasMaxLength(200);
            b.Property(r => r.AdminRoles).HasMaxLength(500);
            b.Property(r => r.AddedBy).HasMaxLength(450);
        });

        model.Entity<FinanceEntry>(b =>
        {
            b.ToTable("finance_entries");
            b.Property(e => e.Kind).HasConversion<string>().HasMaxLength(16);
            b.Property(e => e.Repeat).HasConversion<string>().HasMaxLength(16);
            b.Property(e => e.Name).HasMaxLength(120);
            b.Property(e => e.Category).HasMaxLength(60);
            b.Property(e => e.Note).HasMaxLength(1000);
            b.Property(e => e.CreatedBy).HasMaxLength(256);
            b.Property(e => e.Amount).HasPrecision(14, 2);
            b.HasIndex(e => e.StartDate);
        });

        model.Entity<MailAccount>(b =>
        {
            b.ToTable("mail_accounts");
            b.Property(a => a.Address).HasMaxLength(256);
            b.HasIndex(a => a.Address).IsUnique();
            b.Property(a => a.DisplayName).HasMaxLength(120);
            b.Property(a => a.Username).HasMaxLength(256);
            b.Property(a => a.ImapHost).HasMaxLength(253);
            b.Property(a => a.SmtpHost).HasMaxLength(253);
            b.Property(a => a.Signature).HasMaxLength(2000);
            b.Property(a => a.CreatedBy).HasMaxLength(256);
        });

        // Gone with the account.
        model.Entity<AdReward>(b =>
        {
            b.ToTable("ad_rewards");
            b.Property(r => r.Kind).HasMaxLength(32);
            b.Property(r => r.TransactionId).HasMaxLength(128);
            b.HasIndex(r => r.TransactionId).IsUnique();
            b.HasIndex(r => new { r.UserId, r.GrantedAt });
            b.HasOne<AppUser>().WithMany().HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}

/// <summary>For dotnet ef (migrations): the model only, no real database.</summary>
public class ApiDbContextFactory : IDesignTimeDbContextFactory<ApiDbContext>
{
    public ApiDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<ApiDbContext>().UseNpgsql("Host=localhost;Database=design_time").Options);
}
