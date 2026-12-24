using System;
using SnackShack.Online;
using SnackShack.Shared;

/// <summary>What the thief owns and wears. What there is to have is in the Catalog, which the server uses too.</summary>
public static class Gear
{
    public const int Worn = Catalog.WornGear;

    public static readonly Piece[] All = Array.FindAll(Catalog.Pieces, p => p.Slot == Slot.Gear);

    public static bool Owns(string id) => Progress.State.Owned.Contains(id);
    public static bool Wears(string id) => Progress.State.Worn.Contains(id);
    public static int Price(Piece piece) => Progress.Config.PriceOf(piece);
    public static int WornCount => Array.FindAll(All, p => Wears(p.Id)).Length;

    // These give back null, or why not.
    public static string Buy(string id) => Progress.Do(OpKinds.Buy, id);
    public static string Toggle(string id) => Progress.Do(Wears(id) ? OpKinds.TakeOff : OpKinds.Wear, id);

    public static float NoiseScale => Wears("shoes") ? 0.5f : 1f;
    public static float WorryScale => Wears("glasses") ? 0.6f : 1f;
    public static float SprintScale => (Wears("runner") ? 1.2f : 1f) * (Fed ? 1.08f : 1f);
    public static float CameraScale => Wears("jammer") ? 2f : 1f;
    public static float HideScale => Wears("gloves") ? 0.5f : 1f;
    public static int ExtraPockets => Wears("pockets") ? 2 : 0;

    /// <summary>A snack from the fridge gives a little extra speed on the next job.</summary>
    public static bool Fed { get; set; }
}
