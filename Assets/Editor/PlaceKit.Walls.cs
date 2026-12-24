using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>Hangs things on long empty walls indoors: pictures, clocks, shelves, notices, pipes, banners. What hangs there fits the place.</summary>
public partial class PlaceKit
{
    private struct Stretch { public Vector3 Start, Along, Out; public float Length, Height; public string Color; }

    private readonly List<Stretch> stretches = new List<Stretch>();

    private static readonly string[]
        shops = { "PetrolStation", "Bakery", "Laundromat", "GardenCentre", "Supermarket", "ToyShop", "PizzaPlace", "Diner", "SushiStreet", "SwimmingPool", "BowlingAlley", "Cinema", "ArcadeHall", "Zoo", "Aquarium", "Fair" },
        works = { "Office", "School", "Library", "PoliceStation", "TrainStation", "Airport", "SpaceCentre", "ArcticBase", "MoonBase", "Stadium", "FilmStudio", "Hospital", "SubwayStation", "TvStation" },
        plants = { "Warehouse", "FreightYard", "Factory", "ConstructionSite", "VolcanoLair", "Junkyard", "OilRig", "Submarine" },
        grand = { "Mansion", "Museum", "Theatre", "CruiseShip", "HauntedHouse", "GrandHotel", "Vineyard" },
        ancient = { "Castle", "Bazaar" };

    /// <summary>Where things hang in the place built last, for pictures.</summary>
    public static readonly List<(Vector3 Foot, Vector3 Out)> Hung = new List<(Vector3, Vector3)>();

    private string[] WallThings()
    {
        if (name == "Menu" || name == "PirateShip" || name == "Circus") return new string[0];
        if (name == "JungleTemple") return new[] { "stones" };
        if (ancient.Contains(name)) return new[] { "stones", "banner", "stones", "sconce" };
        if (plants.Contains(name)) return new[] { "pipes", "fuses", "vent", "notices", "extinguisher" };
        if (grand.Contains(name)) return new[] { "picture", "sconce", "picture", "pair" };
        if (works.Contains(name)) return new[] { "chart", "notices", "clock", "extinguisher", "picture", "shelf", "vent" };
        if (shops.Contains(name)) return new[] { "picture", "clock", "shelf", "notices", "pair", "extinguisher", "vent" };
        return new[] { "picture", "shelf", "pair", "clock", "picture", "shelf" };
    }

    /// <summary>Both faces of a full height piece of wall, from u0 to u1 along it.</summary>
    private void RememberWall(Vector3 a, Vector3 along, Vector3 inward, float u0, float u1, float height, string outside, string inside)
    {
        if (u1 - u0 < 1.5f || height < 2.4f) return;
        stretches.Add(new Stretch { Start = a + along * u0 + inward * 0.12f, Along = along, Out = inward, Length = u1 - u0, Height = height, Color = inside });
        stretches.Add(new Stretch { Start = a + along * u0 - inward * 0.12f, Along = along, Out = -inward, Length = u1 - u0, Height = height, Color = outside });
    }

    /// <summary>Tells whether a spot has a ceiling or roof above it.</summary>
    private System.Func<Vector3, bool> Covers()
    {
        // Everything that looks down from above: ceilings and roofs.
        var covers = new List<Vector3[]>();
        foreach (Part part in Solids())
            for (int i = 0; i < part.T.Count; i += 3)
            {
                Vector3 p = part.V[part.T[i]], q = part.V[part.T[i + 1]], r = part.V[part.T[i + 2]], n = Vector3.Cross(q - p, r - p);
                if (n.y < -0.3f * n.magnitude && n.magnitude > 0.5f && Mathf.Min(p.y, q.y, r.y) > 2.1f) covers.Add(new[] { p, q, r });
            }
        bool Covered(Vector3 at)
        {
            float Side(Vector3 p, Vector3 q) => (q.x - p.x) * (at.z - p.z) - (q.z - p.z) * (at.x - p.x);
            foreach (Vector3[] t in covers)
            {
                float a = Side(t[0], t[1]), b = Side(t[1], t[2]), c = Side(t[2], t[0]);
                if (a >= 0f && b >= 0f && c >= 0f || a <= 0f && b <= 0f && c <= 0f) return true;
            }
            return false;
        }
        return Covered;
    }

    /// <summary>There is no wind indoors: plants and flags under a roof get the material that stands still.</summary>
    private int Shelter()
    {
        System.Func<Vector3, bool> covered = Covers();
        Material still = StoreDressing.World("World", 0f, 0f);
        Physics.SyncTransforms();
        int count = 0;
        foreach (MeshRenderer shown in Root.GetComponentsInChildren<MeshRenderer>())
        {
            Material[] looks = shown.sharedMaterials;
            if (!looks.Any(Moves)) continue;
            Vector3 at = shown.bounds.center;
            // The floor below decides, so the street under the apartment is still outside.
            bool roofed = shown.bounds.min.y > -1f && covered(at) || Physics.RaycastAll(at, Vector3.up, 14f, 1, QueryTriggerInteraction.Ignore).Any(h => h.point.y > 2.1f && h.normal.y < -0.5f && !(h.collider.transform.IsChildOf(shown.transform) || shown.transform.IsChildOf(h.collider.transform)));
            if (!roofed) continue;
            shown.sharedMaterials = looks.Select(m => Moves(m) ? still : m).ToArray();
            count++;
        }
        return count;
    }
    private static bool Moves(Material m) => m != null && m.HasProperty("_Bend") && m.GetFloat("_Bend") + m.GetFloat("_Flutter") > 0f;

    private int DressWalls()
    {
        Hung.Clear();
        string[] things = WallThings();
        if (things.Length == 0) return 0;
        var random = new System.Random(name.Sum(c => c * 31) + name.Length);
        Physics.SyncTransforms();
        Bounds[] hung = Root.GetComponentsInChildren<MeshRenderer>().Select(r => r.bounds).ToArray();

        System.Func<Vector3, bool> Covered = Covers();

        int made = 0, next = random.Next(things.Length);
        foreach (Stretch wall in stretches)
        {
            int slots = Mathf.FloorToInt((wall.Length - 0.3f) / 2.2f);
            if (slots == 0 && wall.Length >= 1.5f) slots = 1;
            float each = wall.Length / slots;
            for (int i = 0; i < slots; i++)
            {
                if (slots > 2 && random.NextDouble() < (name == "SubwayStation" ? 0.6 : 0.2)) continue;
                Vector3 foot = wall.Start + wall.Along * (i + 0.5f) * each;
                // A porch is not a room.
                if (!Covered(foot + wall.Out * 0.6f) || !Covered(foot + wall.Out * 1.6f) || !Covered(foot + wall.Out * 2.7f)) continue;
                string thing = things[next % things.Length];
                bool tall = thing == "pipes" || thing == "fuses" || thing == "banner";
                float width = Mathf.Min(each - 0.5f, thing == "clock" || thing == "extinguisher" || thing == "sconce" || thing == "fuses" ? 0.7f : 1.5f);
                float low = thing == "extinguisher" ? 0.6f : tall && thing == "pipes" ? 0.1f : 1.2f, high = Mathf.Min(wall.Height - 0.05f, tall ? 3.2f : 2.45f);
                Vector3 middle = foot + Vector3.up * (low + high) / 2f;
                var half = new Vector3(width / 2f + 0.12f, (high - low) / 2f, 0.16f);
                Quaternion turn = Quaternion.LookRotation(wall.Out);
                if (Physics.CheckBox(middle + wall.Out * 0.2f, half, turn, ~0, QueryTriggerInteraction.Ignore)) continue;
                Vector3 reach = wall.Along * half.x;
                // Signs can be thin and lie flat on the wall.
                var room = new Bounds(middle + wall.Out * 0.18f, new Vector3(Mathf.Abs(reach.x) + Mathf.Abs(wall.Out.x) * 0.19f, half.y, Mathf.Abs(reach.z) + Mathf.Abs(wall.Out.z) * 0.19f) * 2f);
                if (hung.Any(b => b.Intersects(room))) continue;
                Hang(thing, foot, wall, width, random);
                Hung.Add((foot, wall.Out));
                next++;
                made++;
            }
        }
        return made;
    }

    private void Hang(string thing, Vector3 foot, Stretch wall, float width, System.Random random)
    {
        Vector3 right = Vector3.Cross(Vector3.up, -wall.Out);
        Quaternion turn = Quaternion.LookRotation(wall.Out);
        float Some(float from, float to) => Mathf.Lerp(from, to, (float)random.NextDouble());
        string Pick(params string[] from)
        {
            string[] other = from.Where(c => c != wall.Color).ToArray();
            return other[random.Next(other.Length)];
        }
        // x to the right, y up from the floor, from depth d0 to d1 in front of the wall.
        void Bar(float x, float y, float w, float h, float d0, float d1, string color, float tilt = 0f) =>
            Box(foot + right * x + Vector3.up * y + wall.Out * (d0 + d1) / 2f, new Vector3(w, h, d1 - d0), color, turn * Quaternion.Euler(0f, 0f, tilt));
        Vector3 At(float x, float y, float d) => foot + right * x + Vector3.up * y + wall.Out * d;
        void Round(float x, float y, float r, float d, string color, string side)
        {
            const int n = 18;
            Vector3 Rim(int i, float depth) => At(x + r * Mathf.Sin(i * 2f * Mathf.PI / n), y + r * Mathf.Cos(i * 2f * Mathf.PI / n), depth);
            Face(color, Enumerable.Range(0, n).Select(i => Rim(i, d)).ToArray());
            if (side != null) for (int i = 0; i < n; i++) Face(side, Rim(i, d), Rim(i, -0.01f), Rim(i + 1, -0.01f), Rim(i + 1, d));
        }
        void Picture(float x, float y, float w, float h)
        {
            string frame = grand.Contains(name) ? "gold" : Pick("wood_dark", "charcoal", "white", "wood");
            Bar(x, y, w, h, -0.01f, 0.05f, frame);
            Bar(x, y, w - 0.1f, h - 0.1f, 0.04f, 0.058f, "cream");
            float iw = w - 0.22f, ih = h - 0.22f, left = x - iw / 2f, down = y - ih / 2f;
            float Px(float t) => left + iw * t;
            float Py(float t) => down + ih * t;
            switch (random.Next(5))
            {
                case 0:     // hills at sunset
                    Bar(x, y, iw, ih, 0.05f, 0.066f, Pick("orange", "shirt_blue", "skin2"));
                    Round(Px(Some(0.25f, 0.75f)), Py(0.62f), ih * 0.15f, 0.073f, "mustard", null);
                    Face("teal", At(Px(0f), Py(0f), 0.08f), At(Px(0f), Py(0.3f), 0.08f), At(Px(0.35f), Py(0.6f), 0.08f), At(Px(0.8f), Py(0.12f), 0.08f), At(Px(0.8f), Py(0f), 0.08f));
                    Face("leaf_dark", At(Px(0.2f), Py(0f), 0.087f), At(Px(0.72f), Py(0.42f), 0.087f), At(Px(1f), Py(0.25f), 0.087f), At(Px(1f), Py(0f), 0.087f));
                    break;
                case 1:     // a noble burger
                    Bar(x, y, iw, ih, 0.05f, 0.066f, Pick("teal", "navy", "mustard"));
                    float bw = Mathf.Min(iw, ih) * 0.7f;
                    string[] layers = { "tan", "leaf", "red", "brown", "tan" };
                    for (int i = 0; i < 5; i++) Bar(x, y + bw * (-0.32f + 0.16f * (4 - i)), bw * (i == 0 || i == 4 ? 0.9f : 1f), bw * 0.13f, 0.05f, 0.075f, layers[i]);
                    break;
                case 2:     // somebody important
                    Bar(x, y, iw, ih, 0.05f, 0.066f, Pick("maroon", "olive", "navy"));
                    float s = Mathf.Min(iw, ih);
                    Face(Pick("black", "red_dark", "leaf_dark"), At(x - s * 0.36f, Py(0f), 0.073f), At(x - s * 0.26f, Py(0.34f), 0.073f), At(x + s * 0.26f, Py(0.34f), 0.073f), At(x + s * 0.36f, Py(0f), 0.073f));
                    Round(x, Py(0.55f), s * 0.2f, 0.08f, Pick("skin1", "skin2", "skin3"), null);
                    Bar(x, Py(0.55f) + s * 0.17f, s * 0.44f, s * 0.05f, 0.06f, 0.087f, "black");
                    Bar(x, Py(0.55f) + s * 0.27f, s * 0.28f, s * 0.18f, 0.06f, 0.094f, "black");
                    Bar(x, Py(0.55f) - s * 0.06f, s * 0.16f, s * 0.035f, 0.06f, 0.094f, Pick("hair_brown", "hair_grey", "black"));
                    break;
                case 3:     // modern art
                    Bar(x, y, iw, ih, 0.05f, 0.066f, "white");
                    for (int i = 0; i < 4; i++)
                        Bar(Px(Some(0.25f, 0.75f)), Py(Some(0.25f, 0.75f)), iw * Some(0.15f, 0.42f), ih * Some(0.12f, 0.42f), 0.06f, 0.074f + i * 0.007f, Pick("red", "teal", "mustard", "navy", "orange"));
                    break;
                default:    // a boat on the sea
                    Bar(x, y, iw, ih, 0.05f, 0.066f, "shirt_blue");
                    Bar(x, Py(0.16f), iw, ih * 0.32f, 0.05f, 0.073f, "denim");
                    float b = Mathf.Min(iw, ih) * 0.42f, bx = Px(Some(0.35f, 0.65f)), by = Py(0.32f);
                    Face("red", At(bx - b * 0.5f, by + b * 0.18f, 0.08f), At(bx + b * 0.5f, by + b * 0.18f, 0.08f), At(bx + b * 0.32f, by - b * 0.12f, 0.08f), At(bx - b * 0.32f, by - b * 0.12f, 0.08f));
                    Face("cream", At(bx, by + b * 0.24f, 0.087f), At(bx, by + b * 1.2f, 0.087f), At(bx + b * 0.46f, by + b * 0.24f, 0.087f));
                    break;
            }
        }

        switch (thing)
        {
            case "picture":
                float pw = Some(0.75f, 1f) * width;
                Picture(0f, 1.85f, pw, Mathf.Min(1.05f, pw * Some(0.68f, 0.95f)));
                break;

            case "pair":
                float each = Mathf.Min(0.6f, width / 2f - 0.06f);
                Picture(-width * 0.25f, 1.9f, each, each * 1.25f);
                Picture(width * 0.25f, 1.78f, each, each);
                break;

            case "clock":
                Round(0f, 2.05f, 0.29f, 0.05f, "charcoal", "charcoal");
                Round(0f, 2.05f, 0.25f, 0.057f, "cream", null);
                for (int i = 0; i < 12; i++)
                    Bar(0.21f * Mathf.Sin(i * Mathf.PI / 6f), 2.05f + 0.21f * Mathf.Cos(i * Mathf.PI / 6f), i % 3 == 0 ? 0.035f : 0.018f, i % 3 == 0 ? 0.035f : 0.018f, 0.05f, 0.065f, "charcoal");
                Bar(0.05f, 2.09f, 0.03f, 0.15f, 0.05f, 0.072f, "charcoal", turnFor(50f));
                Bar(-0.03f, 2.13f, 0.02f, 0.2f, 0.05f, 0.079f, "red", turnFor(-20f));
                break;

            case "shelf":
                string board = Pick("wood_dark", "wood", "white");
                float up = 1.62f;
                Bar(0f, up, width, 0.045f, -0.01f, 0.24f, board);
                foreach (float s in new[] { -1f, 1f }) Bar(s * (width / 2f - 0.16f), up - 0.09f, 0.04f, 0.14f, -0.01f, 0.17f, "charcoal");
                float x = -width / 2f + 0.08f;
                while (x < width / 2f - 0.16f)
                {
                    if (random.NextDouble() < 0.16) { x += Some(0.1f, 0.22f); continue; }
                    if (random.NextDouble() < 0.2)
                    {
                        // a jar with a lid
                        string filling = Pick("mustard", "red", "leaf", "orange");
                        Bar(x + 0.07f, up + 0.11f, 0.13f, 0.18f, 0.05f, 0.18f, filling);
                        Bar(x + 0.07f, up + 0.215f, 0.14f, 0.035f, 0.045f, 0.185f, "cream");
                        x += 0.19f;
                        continue;
                    }
                    float bookW = Some(0.035f, 0.065f), bookH = Some(0.2f, 0.31f);
                    Bar(x + bookW / 2f, up + 0.0225f + bookH / 2f, bookW - 0.005f, bookH, 0.03f, Some(0.17f, 0.215f), Pick("red", "teal", "mustard", "navy", "leaf_dark", "maroon", "cream", "denim"));
                    x += bookW;
                }
                break;

            case "notices":
                float nw = Mathf.Min(width, 1.35f);
                Bar(0f, 1.8f, nw, 0.9f, -0.01f, 0.04f, "wood_dark");
                Bar(0f, 1.8f, nw - 0.1f, 0.8f, 0.03f, 0.048f, "card");
                int column = Mathf.Max(1, Mathf.FloorToInt((nw - 0.15f) / 0.3f));
                for (int i = 0; i < column * 2; i++)
                {
                    if (random.NextDouble() < 0.2) continue;
                    float nx = (i % column - (column - 1) / 2f) * (nw - 0.2f) / column, ny = 1.8f + (i < column ? 0.19f : -0.19f) + Some(-0.03f, 0.03f);
                    float tilt = Some(-7f, 7f);
                    Bar(nx, ny, 0.2f, 0.27f, 0.04f, 0.056f, i % 3 == 1 ? Pick("mustard", "shirt_blue", "orange") : "white", tilt);
                    Bar(nx, ny + 0.11f, 0.025f, 0.025f, 0.04f, 0.07f, "red");
                    for (int line = 0; line < 3; line++) Bar(nx, ny + 0.05f - line * 0.05f, line == 2 ? 0.08f : 0.13f, 0.014f, 0.045f, 0.063f, "grey", tilt);
                }
                break;

            case "chart":
                float cw = Mathf.Min(width, 1.4f);
                Bar(0f, 1.8f, cw, 0.9f, -0.01f, 0.035f, "steel");
                Bar(0f, 1.8f, cw - 0.08f, 0.82f, 0.03f, 0.043f, "white");
                int bars = Mathf.Max(3, Mathf.FloorToInt(cw / 0.2f));
                for (int i = 0; i < bars; i++)
                {
                    float bh = 0.12f + 0.4f * (i + 1f) / bars * Some(0.6f, 1.1f);
                    Bar((i - (bars - 1) / 2f) * (cw - 0.3f) / bars, 1.5f + bh / 2f, (cw - 0.3f) / bars * 0.62f, bh, 0.035f, 0.051f, new[] { "red", "teal", "mustard", "navy" }[i % 4]);
                }
                Bar(0f, 1.488f, cw - 0.26f, 0.018f, 0.035f, 0.058f, "charcoal");
                Bar(-cw * 0.16f, 2.12f, cw * 0.42f, 0.035f, 0.035f, 0.051f, "charcoal");
                Bar(0f, 1.36f, cw * 0.5f, 0.03f, -0.01f, 0.1f, "steel");
                break;

            case "extinguisher":
                Bar(0f, 1.02f, 0.17f, 0.46f, 0.04f, 0.2f, "red");
                Bar(0f, 1.29f, 0.07f, 0.08f, 0.08f, 0.16f, "charcoal");
                Bar(0.05f, 1.33f, 0.16f, 0.03f, 0.1f, 0.14f, "charcoal");
                Bar(0f, 1.05f, 0.13f, 0.14f, 0.1f, 0.207f, "cream");
                Bar(0f, 1.02f, 0.05f, 0.5f, -0.01f, 0.05f, "charcoal");
                Bar(0f, 1.8f, 0.32f, 0.32f, -0.01f, 0.02f, "red");
                Bar(0f, 1.8f, 0.26f, 0.26f, 0.01f, 0.027f, "white");
                Bar(0f, 1.77f, 0.08f, 0.15f, 0.015f, 0.034f, "red");
                break;

            case "vent":
                float vy = Mathf.Min(wall.Height - 0.5f, 2.2f), vw = Mathf.Min(width, 0.9f);
                Bar(0f, vy, vw, 0.44f, -0.01f, 0.035f, "steel");
                Bar(0f, vy, vw - 0.09f, 0.35f, 0.02f, 0.042f, "charcoal");
                for (int i = 0; i < 5; i++) Bar(0f, vy - 0.14f + i * 0.07f, vw - 0.09f, 0.025f, 0.03f, 0.06f, "steel");
                break;

            case "pipes":
                float top = wall.Height - 0.02f;
                string pipe = Pick("steel", "red_dark", "teal", "mustard"), second = Pick("steel", "brass", "grey");
                foreach (float s in new[] { -1f, 1f })
                {
                    float px = s * 0.17f, thick = s < 0f ? 0.13f : 0.08f;
                    Bar(px, top / 2f, thick, top, 0.05f, 0.05f + thick, s < 0f ? pipe : second);
                    for (float y = 0.5f; y < top - 0.2f; y += 1.1f)
                    {
                        Bar(px, y, thick + 0.05f, 0.07f, 0.03f, 0.07f + thick, "charcoal");
                        Bar(px, y, 0.05f, 0.05f, -0.01f, 0.04f, "charcoal");
                    }
                }
                Round(-0.17f, 1.35f, 0.13f, 0.27f, "red", null);
                Bar(-0.17f, 1.35f, 0.04f, 0.04f, 0.1f, 0.28f, "charcoal");
                Bar(0.17f, 1.7f, 0.2f, 0.2f, 0.05f, 0.17f, "charcoal");
                Bar(0.17f, 1.7f, 0.14f, 0.14f, 0.1f, 0.177f, "cream");
                break;

            case "fuses":
                Bar(0f, 1.6f, 0.52f, 0.72f, -0.01f, 0.14f, "grey");
                Bar(0f, 1.6f, 0.46f, 0.66f, 0.1f, 0.147f, "steel");
                Bar(0.17f, 1.6f, 0.03f, 0.12f, 0.1f, 0.17f, "charcoal");
                Face("mustard", At(-0.11f, 1.66f, 0.154f), At(-0.01f, 1.84f, 0.154f), At(0.09f, 1.66f, 0.154f));
                Bar(-0.01f, 1.735f, 0.02f, 0.07f, 0.14f, 0.161f, "black");
                float roof = wall.Height - 0.02f;
                foreach (float px in new[] { -0.12f, 0.02f }) Bar(px, (roof + 1.95f) / 2f, 0.045f, roof - 1.95f, 0.02f, 0.065f, "charcoal");
                break;

            case "sconce":
                Bar(0f, 1.95f, 0.13f, 0.34f, -0.01f, 0.03f, "brass");
                Bar(0f, 1.88f, 0.04f, 0.04f, 0.02f, 0.16f, "brass");
                Bar(0f, 1.95f, 0.05f, 0.14f, 0.12f, 0.17f, "cream");
                Bar(0f, 2.05f, 0.2f, 0.17f, 0.05f, 0.24f, Pick("cream", "mustard", "orange"));
                Bar(0f, 1.965f, 0.22f, 0.025f, 0.04f, 0.25f, "brass");
                Bar(0f, 2.135f, 0.22f, 0.025f, 0.04f, 0.25f, "brass");
                break;

            case "banner":
                float bannerTop = Mathf.Min(wall.Height - 0.25f, 3.1f), wide = Mathf.Min(width, 0.85f), long_ = Mathf.Min(1.5f, bannerTop - 1.3f);
                string cloth = Pick("red_dark", "navy", "teal", "maroon"), trim = Pick("gold", "cream");
                Bar(0f, bannerTop, wide + 0.2f, 0.05f, 0.02f, 0.07f, "wood_dark");
                float x0 = wide / 2f, low = bannerTop - long_;
                Face(trim, At(-x0, bannerTop, 0.03f), At(x0, bannerTop, 0.03f), At(x0, low, 0.03f), At(0f, low - 0.22f, 0.03f), At(-x0, low, 0.03f));
                Face(cloth, At(-x0 + 0.06f, bannerTop, 0.037f), At(x0 - 0.06f, bannerTop, 0.037f), At(x0 - 0.06f, low + 0.02f, 0.037f), At(0f, low - 0.15f, 0.037f), At(-x0 + 0.06f, low + 0.02f, 0.037f));
                Round(0f, bannerTop - long_ * 0.45f, wide * 0.27f, 0.044f, trim, null);
                Round(0f, bannerTop - long_ * 0.45f, wide * 0.1f, 0.051f, cloth, null);
                break;

            case "stones":
                // A few blocks where the plaster has come off.
                string stone = Pick("tan", "grey", "brown", "steel");
                float sy = Some(1.2f, 1.7f);
                for (int row = 0; row < 3; row++)
                    for (int i = 0; i < 3; i++)
                    {
                        if (row != 1 && random.NextDouble() < 0.45) continue;
                        float sw = Some(0.32f, 0.4f);
                        Bar((i - 1) * 0.43f + (row % 2) * 0.2f - 0.1f, sy + row * 0.23f, sw, 0.2f, -0.01f, Some(0.025f, 0.06f), stone);
                    }
                break;
        }

        // Clockwise, as the viewer sees it.
        float turnFor(float degrees) => degrees * (Vector3.Dot(turn * Vector3.right, right) > 0f ? -1f : 1f);
    }
}
