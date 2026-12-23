using System;
using UnityEngine;

/// <summary>
/// Sugar: every job takes one lump. A clean getaway gives it back, and lost ones return with time or for watching an ad.
/// </summary>
public static class Energy
{
    public const int Max = 5, RefillMinutes = 8;
    private const string AmountKey = "Sugar", TimeKey = "SugarTime";

    /// <summary>Tests play for nothing.</summary>
    public static bool Free;

    private static long Now => DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset() => Free = false;

    public static int Amount
    {
        get
        {
            int amount = PlayerPrefs.GetInt(AmountKey, Max);
            if (amount >= Max) return amount;
            long since = Since, lump = RefillMinutes * 60;
            int more = (int)Math.Min(Max, (Now - since) / lump);
            if (more <= 0) return amount;
            amount = Mathf.Min(Max, amount + more);
            Save(amount, since + more * lump);
            return amount;
        }
    }

    /// <summary>Seconds until the next lump, 0 when full.</summary>
    public static int Wait => Amount >= Max ? 0 : (int)Math.Max(0, RefillMinutes * 60 - (Now - Since));

    private static long Since
    {
        get
        {
            long since = long.TryParse(PlayerPrefs.GetString(TimeKey, ""), out long saved) ? saved : Now;
            // A clock that was set back must not lock anyone out.
            return since > Now ? Now : since;
        }
    }

    public static bool Take()
    {
        if (Free) return true;
        int amount = Amount;
        if (amount <= 0) return false;
        Save(amount - 1, amount >= Max ? Now : Since);
        return true;
    }

    public static void Give(int lumps)
    {
        if (!Free) Save(Mathf.Min(Max, Amount + lumps), Since);
    }

    private static void Save(int amount, long since)
    {
        PlayerPrefs.SetInt(AmountKey, amount);
        PlayerPrefs.SetString(TimeKey, since.ToString());
        PlayerPrefs.Save();
    }
}
