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

        if (Ads.Ready)
            AddButton(panel, "Watch an ad  +$" + Ads.Gives(Ads.Cash), Leaf, new Vector2(-262f, 24f), new Vector2(330f, 62f), () => Ads.Show(Ads.Cash, earned =>
            {
                if (earned) Sfx.Play("cash", 0.45f);
                OpenLocker(slot, earned ? $"${Ads.Gives(Ads.Cash)} for you. Easier than stealing!" : null, 1f);
            }), 0.1f, new Vector2(1f, 0f));
        AddButton(panel, "Done", Mustard, new Vector2(-28f, 24f), new Vector2(220f, 62f), game.EnterHome, 0.1f, new Vector2(1f, 0f));
    }
}
