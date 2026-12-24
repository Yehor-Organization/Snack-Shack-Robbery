using System;
using System.Threading.Tasks;
using SnackShack.Online;
using UnityEngine;
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
#endif

/// <summary>
/// Ads the player chooses to watch for sugar or cash. The server says which ad to show and how many are left today, and
/// pays once AdMob has told it the ad was watched: the game itself never does. In the editor without a server there is a
/// pretend ad, and without a server no finished game has any.
/// </summary>
public static class Ads
{
    public const string Sugar = "sugar", Cash = "cash";

    private sealed class Offer { public string Unit = ""; public int Sugar = 0, Cash = 0, LeftToday = 0; }
    private sealed class Ticket { public string Token = ""; }

    private static Offer offer;
    private static float asked = float.NegativeInfinity;

    /// <summary>What one ad gives.</summary>
    public static int Gives(string kind) => kind == Cash ? offer?.Cash ?? Progress.Config.AdCash : offer?.Sugar ?? Progress.Config.AdSugar;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset()
    {
        offer = null;
        asked = float.NegativeInfinity;
    }

#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
#if UNITY_IOS
    private const string Platform = "ios";
#else
    private const string Platform = "android";
#endif
    private static RewardedAd ad;
    private static bool started, starting, loading;

    public static bool Ready
    {
        get
        {
            Prepare();
            return offer != null && offer.LeftToday > 0 && ad != null && ad.CanShowAd();
        }
    }

    /// <summary>Whether the law here wants a way back to the consent form.</summary>
    public static bool HasPrivacyOptions => started && ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;
    public static void ShowPrivacyOptions() => ConsentForm.ShowPrivacyOptionsForm(error => { if (error != null) Debug.LogWarning("Privacy options: " + error.Message); });

    /// <summary>Asks the server what's on offer, now and then, and gets an ad ready.</summary>
    public static async void Prepare()
    {
        if (!Server.On || !Account.SignedIn || Time.realtimeSinceStartup < asked + 60f) return;
        asked = Time.realtimeSinceStartup;
        Reply<Offer> reply = await Account.Send<Offer>("GET", "ads?platform=" + Platform);
        if (!reply.Ok || reply.Value == null) return;
        offer = reply.Value;
        if (string.IsNullOrEmpty(offer.Unit) || offer.LeftToday <= 0) return;
        if (started) Load();
        else if (!starting) AskConsent();
    }

    private static void AskConsent()
    {
        starting = true;
        MobileAds.RaiseAdEventsOnUnityMainThread = true;
        ConsentInformation.Update(new ConsentRequestParameters(), problem =>
        {
            if (problem != null) Debug.LogWarning("Consent: " + problem.Message);
            ConsentForm.LoadAndShowConsentFormIfRequired(error =>
            {
                if (error != null) Debug.LogWarning("Consent form: " + error.Message);
                starting = false;
                if (!ConsentInformation.CanRequestAds()) return;
                // It's a cartoon: nothing in the ads that wouldn't fit one.
                MobileAds.SetRequestConfiguration(new RequestConfiguration { MaxAdContentRating = MaxAdContentRating.G });
                MobileAds.Initialize(status =>
                {
                    started = true;
                    Load();
                });
            });
        });
    }

    private static void Load()
    {
        if (loading || ad != null && ad.CanShowAd()) return;
        loading = true;
        RewardedAd.Load(offer.Unit, new AdRequest(), (loaded, error) =>
        {
            loading = false;
            if (error != null) Debug.Log("No ad: " + error.GetMessage());
            ad = error == null ? loaded : null;
        });
    }

    /// <summary>Shows one. done says whether it was watched to the end and paid.</summary>
    public static async void Show(string kind, Action<bool> done)
    {
        if (!Ready) { done(false); return; }
        RewardedAd showing = ad;
        ad = null;
        // The ticket tells the server who the reward is for.
        Reply<Ticket> ticket = await Account.Send<Ticket>("POST", "ads/token", new { Kind = kind });
        if (!ticket.Ok || string.IsNullOrEmpty(ticket.Value?.Token))
        {
            ad = showing;
            GameHUD.Instance.Toast(ticket.Error ?? "There's no ad to watch right now.");
            done(false);
            return;
        }
        bool earned = false;
        showing.SetServerSideVerificationOptions(new ServerSideVerificationOptions { CustomData = ticket.Value.Token });
        showing.OnAdFullScreenContentClosed += () => Closed(showing, earned, kind, done);
        showing.OnAdFullScreenContentFailed += error => Closed(showing, false, kind, done);
        AudioListener.pause = true;
        showing.Show(reward => earned = true);
    }

    private static async void Closed(RewardedAd shown, bool earned, string kind, Action<bool> done)
    {
        AudioListener.pause = false;
        shown.Destroy();
        asked = float.NegativeInfinity;
        Prepare();
        done(earned && await Paid(kind));
    }
#else
    public static bool Ready => Application.isEditor && !Server.On;
    public static bool HasPrivacyOptions => false;
    public static void ShowPrivacyOptions() { }
    public static void Prepare() { }

    public static void Show(string kind, Action<bool> done) => GameHUD.Instance.ShowPretendAd(earned =>
    {
        if (earned) Progress.GiveHere(kind == Cash ? Progress.Config.AdCash : 0, kind == Sugar ? Progress.Config.AdSugar : 0);
        done(earned);
    });
#endif

    /// <summary>AdMob tells the server a moment after the ad. Asks until the reward is there.</summary>
    public static async Task<bool> Paid(string kind)
    {
        int Now() => kind == Cash ? Progress.State.Cash : Energy.Amount;
        int before = Now();
        foreach (int wait in new[] { 1, 2, 3, 5, 8 })
        {
            await Task.Delay(wait * 1000);
            await Progress.Sync();
            if (Now() > before) return true;
        }
        GameHUD.Instance?.Toast("Thanks for watching! Your reward is on its way.");
        return false;
    }
}
