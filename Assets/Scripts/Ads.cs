using System;
using UnityEngine;
#if ADMOB
using GoogleMobileAds.Api;
#endif

/// <summary>
/// Ads the player chooses to watch for a reward. Real ones need the Google Mobile Ads package and the scripting
/// define ADMOB. Without it there is a pretend ad in the editor, and no ad button at all in a finished game.
/// </summary>
public static class Ads
{
#if ADMOB
    // Google's own test ads. Put the real unit ids here only for a release: clicking your own real ads gets accounts closed.
#if UNITY_IOS
    private const string Unit = "ca-app-pub-3940256099942544/1712485313";
#else
    private const string Unit = "ca-app-pub-3940256099942544/5224354917";
#endif
    private static RewardedAd ad;

    public static bool Ready => ad != null && ad.CanShowAd();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Begin()
    {
        MobileAds.RaiseAdEventsOnUnityMainThread = true;
        MobileAds.Initialize(status => Load());
    }

    private static void Load() => RewardedAd.Load(Unit, new AdRequest(), (loaded, error) => ad = error == null ? loaded : null);

    public static void Show(Action<bool> done)
    {
        if (!Ready) { done(false); return; }
        bool earned = false;
        RewardedAd showing = ad;
        ad = null;
        showing.OnAdFullScreenContentClosed += () => { showing.Destroy(); Load(); done(earned); };
        showing.OnAdFullScreenContentFailed += error => { showing.Destroy(); Load(); done(false); };
        showing.Show(reward => earned = true);
    }
#else
    public static bool Ready => Application.isEditor && !SnackShack.Online.Server.On;

    public static void Show(Action<bool> done) => GameHUD.Instance.ShowPretendAd(done);
#endif
}
