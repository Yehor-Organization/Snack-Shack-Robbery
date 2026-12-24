using System.Collections.Generic;
using SnackShack.Online;
using SnackShack.Shared;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The locker: everything there is to wear, tried on by the thief next to it.</summary>
public partial class GameHUD
{
    private static readonly (Slot Slot, string Name)[] lockerTabs =
        { (Slot.Gear, "Gear"), (Slot.Hat, "Hats"), (Slot.Face, "Faces"), (Slot.Outfit, "Outfits"), (Slot.Bag, "Bags") };

    /// <summary>Opens the locker. picked is what the thief is trying on, if anything.</summary>
    public void ShowLocker(Slot slot) => OpenLocker(slot, null, 1f);

    private void OpenLocker(Slot slot, string message, float scrolled)
    {
        GameManager game = GameManager.Instance;
        game.OpenMenu();
        OpenOverlay(null);
        Transform panel = AddDialog(new Vector2(1210f, 660f), new Vector2(0f, -4f));

        // The thief
        Image frame = AddImage(panel, "panel", Sea, false);
        Place(frame.rectTransform, new Vector2(0f, 0f), new Vector2(26f, 26f), new Vector2(312f, 596f));
        var picture = new GameObject("Thief", typeof(RectTransform)).AddComponent<RawImage>();
        picture.transform.SetParent(frame.transform, false);
        Place(picture.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), new Vector2(292f, 576f));
        LockerStage stage = LockerStage.Make(picture, Sea);
        stage.Show(Progress.State.Worn, slot == Slot.Bag);

        // The tabs
        for (int i = 0; i < lockerTabs.Length; i++)
        {
            Slot tab = lockerTabs[i].Slot;
            AddButton(panel, lockerTabs[i].Name, tab == slot ? Tomato : Kraft, new Vector2(358f + i * 134f, -34f), new Vector2(128f, 54f), () => OpenLocker(tab, null, 1f), 0f, new Vector2(0f, 1f));
        }
        AddCashPill(panel, new Vector2(1f, 1f), new Vector2(-28f, -36f)).text = game.Cash.ToString();

        TextMeshProUGUI detail = AddBody(panel, message ?? (slot == Slot.Gear ? $"Gear helps on the job. You can wear {Catalog.WornGear} at a time." : "Tap something to try it on. Some things can only be stolen."), 19, message == null ? Ink : Tomato);
        Place(detail.rectTransform, new Vector2(0f, 1f), new Vector2(358f, -98f), new Vector2(820f, 30f));

        // What there is
        Piece[] pieces = System.Array.FindAll(Catalog.Pieces, p => p.Slot == slot);
        const float width = 196f, height = 202f, gap = 9f;
        Image window = AddImage(panel, null, Color.clear, true);
        Place(window.rectTransform, new Vector2(0f, 1f), new Vector2(356f, -136f), new Vector2(828f, 424f));
        window.gameObject.AddComponent<RectMask2D>();
        var list = (RectTransform)new GameObject("List", typeof(RectTransform)).transform;
        list.SetParent(window.transform, false);
        list.anchorMin = list.anchorMax = list.pivot = new Vector2(0.5f, 1f);
        list.sizeDelta = new Vector2(828f, (pieces.Length + 3) / 4 * (height + gap));
        var scroll = window.gameObject.AddComponent<ScrollRect>();
        scroll.content = list;
        scroll.viewport = window.rectTransform;
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 30f;

        string worn = slot == Slot.Gear ? null : Progress.State.Worn.Find(id => Catalog.Find(id)?.Slot == slot);
        for (int i = 0; i < pieces.Length; i++)
        {
            Piece piece = pieces[i];
            bool owns = Gear.Owns(piece.Id), wears = Gear.Wears(piece.Id);
            int price = Gear.Price(piece);
            Image card = AddImage(list, "panel", wears ? Leaf : owns ? Color.white : Kraft, true);
            Place(card.rectTransform, new Vector2(0f, 1f), new Vector2(6f + i % 4 * (width + gap), -2f - i / 4 * (height + gap)), new Vector2(width, height));

            LockerArt.Entry art = LockerArt.Current != null ? LockerArt.Current.Find(piece.Id) : null;
            Image back = AddImage(card.transform, "circle", slot == Slot.Gear ? Ink : new Color(1f, 1f, 1f, 0.5f), false);
            Place(back.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -10f), new Vector2(92f, 92f));
            Image icon = AddIcon(back.transform, slot == Slot.Gear ? Icon(piece.Icon) : art?.Icon, slot == Slot.Gear ? 54f : 104f);
            if (slot == Slot.Gear) icon.color = Paper;
            TextMeshProUGUI label = AddTitle(card.transform, piece.Name, 22, Ink);
            Place(label.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -106f), new Vector2(width - 16f, 30f));

            // Touching the card puts it on the thief, even when it isn't owned yet.
            var touch = card.gameObject.AddComponent<Button>();
            touch.transition = Selectable.Transition.None;
            touch.navigation = new Navigation { mode = Navigation.Mode.None };
            touch.onClick.AddListener(() =>
            {
                Sfx.Click();
                detail.text = piece.Text;
                detail.color = Ink;
                if (slot == Slot.Gear) return;
                var trying = new List<string>(Progress.State.Worn);
                trying.RemoveAll(id => Catalog.Find(id)?.Slot == slot);
                trying.Add(piece.Id);
                stage.Show(trying, slot == Slot.Bag);
            });

            if (!owns && price <= 0)
            {
                Mission place = System.Array.Find(game.Missions, m => m.Scene == piece.FoundIn);
                TextMeshProUGUI where = AddBody(card.transform, "Steal it:\n" + (place != null ? place.Place : "somewhere"), 17, Ink);
                Place(where.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 10f), new Vector2(width - 16f, 50f));
                continue;
            }
            bool can = owns || game.Cash >= price;
            AddButton(card.transform, wears ? "Take off" : owns ? "Wear" : "$" + price, can ? Mustard : Kraft, new Vector2(0f, 10f), new Vector2(164f, 50f), () =>
            {
                string no = null;
                if (!can) no = "You can't afford that yet. Time for another job!";
                else if (owns) no = Gear.Toggle(piece.Id);
                else
                {
                    no = Gear.Buy(piece.Id);
                    if (no == null)
                    {
                        Sfx.Play("cash", 0.45f);
                        // Straight on, unless both gear places are taken.
                        Gear.Toggle(piece.Id);
                    }
                }
                OpenLocker(slot, no, scroll.verticalNormalizedPosition);
            }, 0f);
        }
        list.anchoredPosition = new Vector2(0f, (1f - scrolled) * Mathf.Max(0f, list.sizeDelta.y - 424f));

        CashShop.Prepare();
        if (CashShop.Ready)
            AddButton(panel, "Get cash", Leaf, new Vector2(Ads.Ready ? -606f : -262f, 24f), new Vector2(226f, 62f), () => ShowCash(slot, null), 0.1f, new Vector2(1f, 0f));
        if (Ads.Ready)
            AddButton(panel, "Watch an ad  +$" + Ads.Gives(Ads.Cash), Leaf, new Vector2(-262f, 24f), new Vector2(330f, 62f), () => Ads.Show(Ads.Cash, earned =>
            {
                if (earned) Sfx.Play("cash", 0.45f);
                OpenLocker(slot, earned ? $"${Ads.Gives(Ads.Cash)} for you. Easier than stealing!" : null, 1f);
            }), 0.1f, new Vector2(1f, 0f));
        AddButton(panel, "Done", Mustard, new Vector2(-28f, 24f), new Vector2(220f, 62f), game.EnterHome, 0.1f, new Vector2(1f, 0f));
    }

    /// <summary>Cash for real money. back is the locker tab to return to.</summary>
    private void ShowCash(Slot back, string message)
    {
        OpenOverlay(null);
        Transform panel = AddDialog(new Vector2(1000f, 520f), Vector2.zero);
        TextMeshProUGUI title = AddTitle(panel, "Easy money", 60, Tomato);
        Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -38f), new Vector2(700f, 68f));
        AddCashPill(panel, new Vector2(1f, 1f), new Vector2(-28f, -36f)).text = GameManager.Instance.Cash.ToString();
        TextMeshProUGUI text = AddBody(panel, message ?? "Pretend cash for real money. Ask whoever pays before you buy.", 20, message == null ? Ink : Tomato);
        Place(text.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -112f), new Vector2(920f, 32f));

        const float width = 222f, gap = 12f;
        float left = -(CashShop.Offers.Count - 1) * 0.5f * (width + gap);
        for (int i = 0; i < CashShop.Offers.Count; i++)
        {
            CashShop.Offer offer = CashShop.Offers[i];
            Image card = AddImage(panel, "panel", Kraft, false);
            Place(card.rectTransform, new Vector2(0.5f, 1f), new Vector2(left + i * (width + gap), -156f), new Vector2(width, 262f));
            // A bigger pile for a bigger pack.
            for (int coin = 0; coin <= i * 2; coin++)
            {
                Image one = AddImage(card.transform, "coin", Color.white, false);
                int row = coin < 4 ? 0 : 1, inRow = row == 0 ? Mathf.Min(4, i * 2 + 1) : i * 2 - 3;
                Place(one.rectTransform, new Vector2(0.5f, 1f), new Vector2(((row == 0 ? coin : coin - 4) - (inRow - 1) * 0.5f) * 36f, -48f + row * 32f), new Vector2(54f, 54f));
            }
            TextMeshProUGUI amount = AddTitle(card.transform, "$" + offer.Pack.Cash, 42, Ink);
            Place(amount.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -108f), new Vector2(width - 16f, 48f));
            TextMeshProUGUI label = AddBody(card.transform, offer.Pack.Name, 19, Ink);
            Place(label.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -156f), new Vector2(width - 16f, 28f));
            AddButton(card.transform, offer.Price, Mustard, new Vector2(0f, 14f), new Vector2(188f, 56f), () =>
            {
                if (CashShop.Busy) return;
                text.text = "Waiting for the store...";
                text.color = Ink;
                CashShop.Buy(offer.Pack, (say, paid) =>
                {
                    if (paid) Sfx.Play("cash", 0.45f);
                    // They may have walked off meanwhile.
                    if (text != null) ShowCash(back, say);
                    else if (say != null) Toast(say);
                });
            }, 0f);
        }
        AddButton(panel, "Back", Paper, new Vector2(0f, 24f), new Vector2(220f, 62f), () => OpenLocker(back, null, 1f), 0.1f);
    }
}
