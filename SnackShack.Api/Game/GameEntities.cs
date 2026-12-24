using SnackShack.Shared;

namespace SnackShack.Api.Game;

/// <summary>An account's game (players): its state, which only <see cref="Players"/> changes. Gone with the account.</summary>
public class Player
{
    public string UserId { get; set; } = "";
    public PlayerState State { get; set; } = new();
    /// <summary>Copied from the state, for the web admin's lists.</summary>
    public int Cash { get; set; }
    public int Unlocked { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    /// <summary>The time the last thing done counts as happening, in unix seconds: nothing later counts as earlier.</summary>
    public long LastOpAt { get; set; }
    public string Platform { get; set; } = "";
    public string AppVersion { get; set; } = "";
}

/// <summary>One thing a player did, as the server took it (player_ops). Its id keeps it from counting twice.</summary>
public class PlayerOp
{
    public string UserId { get; set; } = "";
    public string OpId { get; set; } = "";
    public string Kind { get; set; } = "";
    public string Target { get; set; } = "";
    public int Amount { get; set; }
    public DateTimeOffset At { get; set; }
    public DateTimeOffset ReceivedAt { get; set; }
    /// <summary>Why it was refused; null when it counted.</summary>
    public string? Error { get; set; }
}

/// <summary>Cash and sugar that didn't come from playing (player_grants): ads, cash packs, refunds, admins.</summary>
public class PlayerGrant
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string UserId { get; set; } = "";
    /// <summary>"ad", "purchase", "refund" or "admin".</summary>
    public string Source { get; set; } = "";
    public int Cash { get; set; }
    public int Sugar { get; set; }
    public string Note { get; set; } = "";
    public DateTimeOffset At { get; set; }
}
