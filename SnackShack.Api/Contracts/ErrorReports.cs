using System.ComponentModel.DataAnnotations;

namespace SnackShack.Contracts;

/// <summary>An error from the game or from the web admin's pages, kept as an occurrence of a bug report (the web admin's Bugs).</summary>
public class ClientErrorReport
{
    [MaxLength(2048)]
    public string Type { get; set; } = "";
    [MaxLength(4096)]
    public string Message { get; set; } = "";
    /// <summary>The whole exception with its stack.</summary>
    [MaxLength(32000)]
    public string Detail { get; set; } = "";
    /// <summary>Where it was caught, if known.</summary>
    [MaxLength(256)]
    public string? Context { get; set; }
    /// <summary>"android", "ios", "windows", "macos", or "admin" (the web admin).</summary>
    [MaxLength(32)]
    public string Platform { get; set; } = "";
    [MaxLength(64)]
    public string AppVersion { get; set; } = "";
    [MaxLength(256)]
    public string Device { get; set; } = "";
    public DateTimeOffset At { get; set; }
    /// <summary>It closed the game.</summary>
    public bool Fatal { get; set; }
}

public class ClientErrorsRequest
{
    [MaxLength(20)]
    public List<ClientErrorReport> Errors { get; set; } = [];
}
