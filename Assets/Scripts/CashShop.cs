using System;
using System.Collections.Generic;
using System.Linq;
using SnackShack.Online;
using SnackShack.Shared;
using UnityEngine;
#if UNITY_EDITOR || UNITY_ANDROID || UNITY_IOS || UNITY_STANDALONE_OSX
using UnityEngine.Purchasing;
#endif

/// <summary>
/// Cash packs for real money. The server says what's for sale, the phone's store takes the money, and the server asks that
/// store before it gives the cash. Only then is the purchase marked as done, so one that gets interrupted comes back the
/// next time the game starts. In the editor without a server the shop is a pretend one.
/// Windows sells nothing: there Unity only has its pretend store, which must never end up in a finished game.
/// </summary>
public static class CashShop
{
    public sealed class Offer { public CashPack Pack; public string Price; }

    private static readonly List<Offer> offers = new List<Offer>();

    /// <summary>What can be bought right now, with the store's own prices.</summary>
    public static IReadOnlyList<Offer> Offers => offers;
    public static bool Ready => offers.Count > 0;

    /// <summary>Waiting for the store or the server.</summary>
    public static bool Busy { get; private set; }

#if UNITY_EDITOR || UNITY_ANDROID || UNITY_IOS || UNITY_STANDALONE_OSX
#if UNITY_EDITOR
    private const string Store = "fake", ServerStore = "";
#elif UNITY_ANDROID
    private const string Store = GooglePlay.Name, ServerStore = "GooglePlay";
#elif UNITY_IOS
    private const string Store = AppleAppStore.Name, ServerStore = "AppStore";
#else
    private const string Store = MacAppStore.Name, ServerStore = "AppStore";
#endif

    private static PurchasingController shop;
    private static bool connected;
    private static float asked;
    private static CashPack[] packs;
    private static string buyer;
    private static Action<string, bool> done;
    private static readonly HashSet<string> redeeming = new HashSet<string>();

    private static bool Pretend => Application.isEditor && !Server.On;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset()
    {
        shop = null;
        connected = Busy = false;
        asked = float.NegativeInfinity;
        packs = null;
        buyer = null;
        done = null;
        offers.Clear();
        redeeming.Clear();
    }

    /// <summary>Asks the server what's for sale and the store what it costs, now and then.</summary>
    public static async void Prepare()
    {
        if (Busy || Time.realtimeSinceStartup < asked + 60f) return;
        if (!Pretend && (ServerStore == "" || !Server.On || !Account.SignedIn)) return;
        asked = Time.realtimeSinceStartup;
        try
        {
            if (Pretend) packs = Catalog.Packs;
            else
            {
                Reply<CashPack[]> reply = await Account.Send<CashPack[]>("GET", "purchases/packs");
                if (!reply.Ok || reply.Value == null) return;
                packs = reply.Value;
                if (packs.Length == 0) offers.Clear();
            }
            if (shop == null) Open();
            SayWho();
            // Also with nothing for sale: something paid for earlier may still be waiting.
            if (connected) Look();
            else await shop.Connect();
        }
        catch (Exception e) { Debug.LogWarning("The store can't be opened: " + e.Message); }
    }

    private static void Open()
    {
        shop = new PurchasingController(Store);
        shop.OnStoreConnected += store => { connected = true; Look(); };
        shop.OnStoreDisconnected += (store, why) => { connected = false; Debug.Log("No store: " + why.message); };
        shop.OnProductsFetched += (store, products) =>
        {
            offers.Clear();
            foreach (CashPack pack in packs)
            {
                Product product = products.Find(p => p.definition.id == pack.Id);
                if (product == null) continue;
                offers.Add(new Offer { Pack = pack, Price = product.metadata.localizedPriceString });
            }
            shop.FetchPurchases(Store);
        };
        shop.OnProductsFetchFailed += (store, why) => { Debug.Log("No cash packs in the store: " + why.FailureReason); shop.FetchPurchases(Store); };
        shop.OnPurchasesFetched += (store, orders) => { };
        shop.OnPurchasesFetchFailed += (store, why) => Debug.Log("The store doesn't say what was bought: " + why.Message);
        shop.OnPurchasePending += (store, order) => Redeem(order);
        shop.OnPurchaseConfirmed += (store, order) => { if (order is FailedOrder failed) Debug.LogWarning("The store didn't close the purchase: " + failed.Details); };
        shop.OnPurchaseFailed += (store, order) => Finish(Why(order.FailureReason), false);
        shop.OnPurchaseDeferred += (store, order) => Finish("The store is waiting for the payment. The cash comes when it's through.", false);
    }

    private static string Why(PurchaseFailureReason reason)
    {
        switch (reason)
        {
            case PurchaseFailureReason.UserCancelled: return null;
            case PurchaseFailureReason.PaymentDeclined: return "The payment was declined.";
            case PurchaseFailureReason.ExistingPurchasePending:
            case PurchaseFailureReason.DuplicateTransaction: return "You already paid for one of these. Its cash is on the way.";
            default: return "The store couldn't do that. Please try again later.";
        }
    }

    private static void Look() =>
        shop.FetchProducts(Catalog.Packs.Select(p => new ProductDefinition(p.Id, ProductType.Consumable)).ToList(), Store);

    /// <summary>The store writes the account on the purchase, so nobody else can use it.</summary>
    private static void SayWho()
    {
        buyer = Account.SignedIn ? Account.Session.UserId : null;
        if (buyer == null) return;
        shop.GooglePlayStoreExtendedService?.SetObfuscatedAccountId(buyer);
        if (Guid.TryParse(buyer, out Guid id)) shop.AppleStoreExtendedService?.SetAppAccountToken(id);
    }

    /// <summary>Buys one. finished gets something to say, or null, and whether the cash is there.</summary>
    public static void Buy(CashPack pack, Action<string, bool> finished)
    {
        if (Busy || shop == null || !connected) { finished("The store isn't answering. Please try again.", false); return; }
        SayWho();
        Busy = true;
        done = finished;
        try { shop.PurchaseProduct(pack.Id, Store); }
        catch (Exception e)
        {
            Debug.LogWarning("Can't buy: " + e.Message);
            Finish("The store isn't answering. Please try again.", false);
        }
    }

    private static void Finish(string message, bool paid)
    {
        Action<string, bool> tell = done;
        done = null;
        Busy = false;
        if (tell != null) tell(message, paid);
        else if (message != null) GameHUD.Instance?.Toast(message);
    }

    /// <summary>Something is paid for: just now, or before the game was closed.</summary>
    private static async void Redeem(PendingOrder order)
    {
        string token = order.Info.Google?.PurchaseToken;
        if (string.IsNullOrEmpty(token)) token = order.Info.TransactionID;
        string id = order.CartOrdered.Items().FirstOrDefault()?.Product?.definition.storeSpecificId ?? "";
        // The store can report the same purchase twice.
        if (string.IsNullOrEmpty(token) || !redeeming.Add(token)) return;
        try
        {
            if (Pretend) Progress.GiveHere(Catalog.FindPack(id)?.Cash ?? 0, 0);
            else
            {
                Reply<PlayerState> reply = await Account.Send<PlayerState>("POST", "purchases/redeem", new { Store = ServerStore, ProductId = id, Token = token });
                if (!reply.Ok)
                {
                    // It stays open: it may be another account's, or the server may be away. The store gives the money back
                    // by itself if it's never closed.
                    Finish(reply.Status == 409 ? reply.Error : "Paid! The cash comes as soon as the server can be reached.", false);
                    return;
                }
            }
            shop.ConfirmPurchase(order);
            // Twice: the first may have been on its way since before the cash was given.
            await Progress.Sync();
            await Progress.Sync();
            CashPack pack = Catalog.FindPack(id);
            Finish(pack != null ? $"${pack.Cash} is yours. Nobody needs to know." : null, true);
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            Finish("Something went wrong. If you paid, the cash comes the next time you play.", false);
        }
        finally { redeeming.Remove(token); }
    }
#else
    public static void Prepare() { }
    public static void Buy(CashPack pack, Action<string, bool> finished) => finished(null, false);
#endif
}
