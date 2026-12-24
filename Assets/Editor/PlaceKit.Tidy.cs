using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

/// <summary>Once everything stands: no flowers through crates, no trees grown into each other, no cats sunk into sofas.</summary>
public partial class PlaceKit
{
    private static readonly Regex Soft = new Regex("^(grass_tall|flowers|jun_fern|bush)$"), Trees = new Regex("^(tree|pine|pine_snow|palm|cypress|cherry_tree|dead_tree)$"),
        Plants = new Regex("^(grass_tall|flowers|jun_fern|bush|hedge|topiary|corn|tree|pine|pine_snow|palm|cypress|cherry_tree|dead_tree|banana_plant)$"),
        Sits = new Regex("^(kitty_.*|teddy|dino|Bag|pumpkin|radio|laptop|cake|lucky_cat)$"),
        Loose = new Regex("^(crate|bench|hay|barrier|pedestal|chair|chair_red|stool|bin|barrel_.*|plant|pallet_boxes|produce.*|castle_tub|rack|Camera|kitty_.*|teddy|car_cream|car_teal|picnic|cooler|tyres|moving_boxes)$");

    /// <summary>Returns how many things were moved or taken away.</summary>
    private int Tidy()
    {
        int changed = 0;
        for (int pass = 0; pass < 3; pass++)
        {
            var done = new HashSet<Transform>();
            foreach (Clipping.Hit hit in Clipping.Find())
            {
                Transform a = hit.A, b = hit.B;
                if (a == null || b == null || done.Contains(a) || done.Contains(b)) continue;
                string one = a.name, other = b.name;
                if (Soft.IsMatch(one) && !Plants.IsMatch(other) && (hit.Share > 0.04f || hit.Deep > 0.06f) && other != "rails" && !Hides(a) ||
                    one == "flowers" && Plants.IsMatch(other) && hit.Share > 0.2f ||
                    Trees.IsMatch(one) && Trees.IsMatch(other) && hit.Share > 0.18f ||
                    Trees.IsMatch(one) && !Plants.IsMatch(other) && (hit.Share > 0.1f || hit.Deep > 0.25f) ||
                    one == "fish" && hit.Share > 0.3f)
                {
                    done.Add(a);
                    Object.DestroyImmediate(a.gameObject);
                    changed++;
                }
                else if (Trees.IsMatch(other) && !Plants.IsMatch(one) && (hit.Share > 0.05f || hit.Deep > 0.2f) && !Hides(b))
                {
                    // A tree through a fence or a tent.
                    done.Add(b);
                    Object.DestroyImmediate(b.gameObject);
                    changed++;
                }
                else if (Sits.IsMatch(one) && a.position.y > 0.03f && hit.Share > 0.01f) changed += Shift(a, done, new[] { Vector3.up }, 0.4f);
                else if (Loose.IsMatch(one) && hit.Share > 0.02f && a.GetComponentInChildren<Shelf>() == null && a.GetComponent<Getaway>() == null && !Hides(a))
                    changed += Shift(a, done, Enumerable.Range(0, 8).Select(i => Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward).ToArray(), 0.6f);
            }
            if (done.Count == 0) break;
        }
        return changed + OffTheWall();
    }

    /// <summary>Things in exactly the same plane as a wall or a floor flicker: move them half a centimetre.</summary>
    private int OffTheWall()
    {
        int moved = 0;
        for (int pass = 0; pass < 4; pass++)
        {
            PlaceCheck.Flicker();
            int now = 0;
            foreach (var pair in PlaceCheck.Flickering)
            {
                string[] two = pair.Key.Split('+');
                if (two[0] == two[1] || two[0] != "building" && two[1] != "building") continue;
                string name = two[0] == "building" ? two[1] : two[0];
                Transform thing = Root.Cast<Transform>().Where(t => t.name == name).OrderBy(t => t.GetComponentsInChildren<Renderer>().Select(r => r.bounds.SqrDistance(pair.Value)).DefaultIfEmpty(1e9f).Min()).FirstOrDefault();
                if (thing == null) continue;
                thing.position += thing.forward * 0.005f + Vector3.up * 0.005f;
                now++;
            }
            if (now == 0) break;
            moved += now;
        }
        return moved;
    }

    private bool Hides(Transform thing) => Root.GetComponentsInChildren<HideZone>().Any(h => Vector3.ProjectOnPlane(h.transform.position - thing.position, Vector3.up).magnitude < 1.2f);

    /// <summary>The shortest way out that doesn't lead into something else.</summary>
    private static int Shift(Transform thing, HashSet<Transform> done, Vector3[] ways, float most)
    {
        done.Add(thing);
        Vector3 from = thing.position;
        for (float far = 0.04f; far <= most; far += 0.04f)
            foreach (Vector3 way in ways)
            {
                thing.position = from + way * far;
                if (Clipping.Free(thing)) return 1;
            }
        thing.position = from;
        return 0;
    }
}
