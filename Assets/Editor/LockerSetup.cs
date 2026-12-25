using System.Collections.Generic;
using System.IO;
using System.Linq;
using SnackShack.Shared;
using UnityEditor;
using UnityEngine;

/// <summary>Makes everything the locker shows: outfit colours, pictures of every piece, and the list of them.</summary>
public static class LockerSetup
{
    private const string Folder = "Assets/Models/Wear", Icons = "Assets/Graphics/UI/Wear", Models = "Assets/Models/Props/";

    // These colours of the thief's palette change with the outfit.
    private static readonly Dictionary<string, int> cells = new Dictionary<string, int> { { "suit", 63 } };

    private static readonly string[] rainbow = { "7A4B8C", "3E6FA8", "3F9C8F", "6FA544", "E5C23A", "D9772F", "C93F33" };

    [MenuItem("Snack Shack/Rebuild Locker")]
    public static void Run()
    {
        Directory.CreateDirectory(Folder);
        Directory.CreateDirectory(Icons);
        CharacterImport.Setup("Assets/Models/Characters/thief.fbx");
        StoreDressing.ImportModels();

        const string path = "Assets/Resources/Locker.asset";
        var art = AssetDatabase.LoadAssetAtPath<LockerArt>(path);
        if (art == null)
        {
            art = ScriptableObject.CreateInstance<LockerArt>();
            AssetDatabase.CreateAsset(art, path);
        }
        art.Thief = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Characters/thief.fbx");
        art.Standing = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/People.controller");
        art.Hair = Model("hair_quiff");
        Transform[] bones = art.Thief.GetComponentsInChildren<Transform>();
        art.HeadTurn = Quaternion.Inverse(bones.First(t => t.name == "Head").rotation) * art.Thief.transform.rotation;
        art.ChestTurn = Quaternion.Inverse(bones.First(t => t.name == "Chest").rotation) * art.Thief.transform.rotation;

        // top, stripe, how many stripes, trim, legs, darker legs, shoes, strings
        art.PlainSuit = Suit("outfit_none", "231C1E", "231C1E", 0, "45434C", "46608A", "374C6E", "7A2F36", "C93F33");
        var suits = new Dictionary<string, Material>
        {
            { "outfit_midnight", Suit("outfit_midnight", "202B42", "5B7BA8", 7, "202B42", "2C2A30", "1F1E23", "45434C", "E5A93A") },
            { "outfit_candy", Suit("outfit_candy", "C93F33", "F2EDE2", 7, "C93F33", "EFE0BF", "D8C69E", "C93F33", "F2EDE2") },
            { "outfit_lime", Suit("outfit_lime", "8DBB35", "CDE36B", 7, "4C7A2C", "3F6535", "2F4D28", "E5A93A", "F2EDE2") },
            { "outfit_gold", Suit("outfit_gold", "E3AC35", "E3AC35", 0, "B47F2A", "D39A2C", "A87322", "F2C95A", "F2EDE2", 0.45f, 0.72f) },
            { "outfit_jail", Suit("outfit_jail", "F2EDE2", "231C1E", 8, "F2EDE2", "45434C", "2C2A30", "231C1E", "7C8089") },
            { "outfit_bee", Suit("outfit_bee", "E5A93A", "231C1E", 6, "231C1E", "231C1E", "1A1517", "E5A93A", "231C1E") },
            { "outfit_tiger", Suit("outfit_tiger", "D9772F", "231C1E", 10, "EFE0BF", "D9772F", "B45F22", "231C1E", "EFE0BF") },
            { "outfit_cream", Suit("outfit_cream", "F2EDE2", "F2EDE2", 0, "7A2F36", "EFE0BF", "D8C69E", "7A2F36", "7A2F36") },
            { "outfit_sailor", Suit("outfit_sailor", "F2EDE2", "2B3F66", 9, "2B3F66", "2B3F66", "202B42", "F2EDE2", "C93F33") },
            { "outfit_melon", Suit("outfit_melon", "3F6535", "8DBB35", 8, "F2EDE2", "C93F33", "A8322B", "231C1E", "F2EDE2") },
            { "outfit_rainbow", Suit("outfit_rainbow", "C93F33", "C93F33", 12, "F2EDE2", "46608A", "374C6E", "F2EDE2", "E5A93A") },
            { "outfit_rig", Suit("outfit_rig", "D9772F", "D8DCE0", -1, "B45F22", "D9772F", "B45F22", "4A3022", "E5A93A") },
            { "outfit_space", Suit("outfit_space", "F2EDE2", "D9772F", -1, "AEB4BD", "E8E2D6", "C9C3B6", "7C8089", "D9772F") }
        };

        var entries = new List<LockerArt.Entry>();
        foreach (Piece piece in Catalog.Pieces.Where(p => p.Slot != Slot.Gear))
            entries.Add(new LockerArt.Entry
            {
                Id = piece.Id,
                Model = piece.Slot == Slot.Outfit ? piece.Id == "outfit_space" ? Model("suit_space") : null : Model(piece.Id),
                Suit = suits.TryGetValue(piece.Id, out Material suit) ? suit : null
            });
        art.Entries = entries.ToArray();
        foreach (LockerArt.Entry entry in art.Entries) entry.Icon = Icon(art, entry);
        EditorUtility.SetDirty(art);
        AssetDatabase.SaveAssets();
    }

    private static GameObject Model(string id)
    {
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(Models + id + ".fbx");
        if (model == null) Debug.LogError("No model for " + id);
        return model;
    }

    private static Material Suit(string id, string top, string stripe, int stripes, string trim, string legs, string legsDark, string shoes, string strings, float metal = 0f, float smooth = 0.15f)
    {
        // The palette is 8 x 8 colours. The top's own square is laid out by height, so it can hold stripes.
        var palette = new Texture2D(2, 2);
        palette.LoadImage(File.ReadAllBytes("Assets/Models/Characters/CharacterPalette.png"));
        int from = palette.width / 8;
        const int cell = 64;
        var changed = new Dictionary<int, string> { { Cell("c_trim"), trim }, { Cell("c_legs"), legs }, { Cell("c_legs_dark"), legsDark }, { Cell("c_shoes"), shoes }, { Cell("c_accent"), strings } };
        var made = new Texture2D(cell * 8, cell * 8, TextureFormat.RGB24, false);
        for (int y = 0; y < made.height; y++)
            for (int x = 0; x < made.width; x++)
            {
                int index = y / cell * 8 + x / cell;
                Color color = changed.TryGetValue(index, out string hex) ? Hex(hex) : palette.GetPixel(x / cell * from + from / 2, y / cell * from + from / 2);
                if (index == cells["suit"])
                {
                    float up = (y % cell + 0.5f) / cell;
                    bool band = stripes > 0 ? Mathf.Repeat(up * stripes, 1f) > 0.5f : stripes < 0 && (up > 0.60f && up < 0.65f || up > 0.28f && up < 0.33f);
                    color = Hex(id == "outfit_rainbow" ? rainbow[(int)(up * stripes) % rainbow.Length] : band ? stripe : top);
                }
                made.SetPixel(x, y, color);
            }
        string picture = Folder + "/" + id + ".png";
        File.WriteAllBytes(picture, made.EncodeToPNG());
        AssetDatabase.ImportAsset(picture);
        var importer = (TextureImporter)AssetImporter.GetAtPath(picture);
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();

        string path = Folder + "/" + id + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(AssetDatabase.LoadAssetAtPath<Material>("Assets/Models/Characters/Character.mat"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(picture));
        material.SetFloat("_Metallic", metal);
        material.SetFloat("_Smoothness", smooth);
        EditorUtility.SetDirty(material);
        return material;
    }

    /// <summary>Where a colour is in the palette: read from the Blender script, so the two can't drift apart.</summary>
    private static int Cell(string color)
    {
        if (cells.TryGetValue(color, out int known)) return known;
        string text = File.ReadAllText("ArtSource/Blender/characters.py");
        text = text.Substring(text.IndexOf("PALETTE = {"));
        text = text.Substring(0, text.IndexOf("\n}"));
        int i = 0;
        foreach (System.Text.RegularExpressions.Match name in System.Text.RegularExpressions.Regex.Matches(text, "\"(\\w+)\": \"[0-9A-F]{6}\"")) cells[name.Groups[1].Value] = i++;
        return cells[color];
    }

    private static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color color);
        return color;
    }

    private static Sprite Icon(LockerArt art, LockerArt.Entry entry)
    {
        GameObject made;
        Quaternion from;
        if (entry.Suit != null)
        {
            made = Object.Instantiate(art.Thief);
            foreach (SkinnedMeshRenderer body in made.GetComponentsInChildren<SkinnedMeshRenderer>()) body.sharedMaterial = entry.Suit;
            foreach (LODGroup g in made.GetComponentsInChildren<LODGroup>()) g.ForceLOD(0);
            from = Quaternion.Euler(-6f, 24f, 0f);
        }
        else
        {
            made = Object.Instantiate(entry.Model);
            from = Quaternion.Euler(-14f, entry.Id.StartsWith("bag") ? 156f : 28f, 0f);
        }
        Bounds b = made.GetComponentInChildren<Renderer>().bounds;
        // An outfit's picture is of the top half.
        if (entry.Suit != null) b = new Bounds(new Vector3(0f, 1.20f, 0f), new Vector3(0.62f, 0.62f, 0.1f));
        return Places.CutOut(made, b, from * Vector3.forward, Icons + "/" + entry.Id + ".png", entry.Id == "face_monocle" || entry.Id == "hat_party" || entry.Id == "hat_wizard" || entry.Id == "bag_guitar" ? 1.02f : 0.80f);
    }
}
