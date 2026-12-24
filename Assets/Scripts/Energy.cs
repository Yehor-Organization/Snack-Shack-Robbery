using SnackShack.Online;
using SnackShack.Shared;

/// <summary>
/// Sugar: every job takes one lump. A clean getaway gives it back, and lost ones return with time or for watching an ad.
/// The rules are in GameRules, which the server uses too.
/// </summary>
public static class Energy
{
    public static int Max => Progress.Config.SugarMax;

    public static int Amount
    {
        get
        {
            Progress.Refill();
            return Progress.State.Sugar;
        }
    }

    /// <summary>Seconds until the next lump, 0 when full.</summary>
    public static int Wait => GameRules.Wait(Progress.State, Progress.Config, Progress.Now);
}
