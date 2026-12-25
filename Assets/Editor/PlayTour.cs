using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Plays through missions by itself, in Play mode: starts each one, watches the people, measures the speed, rides the
/// getaway and checks that it counts as a win. Writes Temp/Tour/report.txt and pictures. Your saved progress is left alone.
/// </summary>
public static class PlayTour
{
    private const string Folder = "Temp/Tour";
    private static readonly StringBuilder report = new StringBuilder();
    private static readonly List<string> errors = new List<string>();
    private static IEnumerator steps;
    private static float waitUntil;

    [MenuItem("Snack Shack/Play Tour of All Missions")]
    private static void All() => Run(Places.All);

    public static string Run(params string[] places)
    {
        if (!Application.isPlaying || GameManager.Instance == null) return "Start Play mode first";
        Directory.CreateDirectory(Folder);
        report.Clear();
        File.Delete(Folder + "/report.txt");
        Application.runInBackground = true;
        SnackShack.Online.Progress.Testing = true;
        steps = Tour(places);
        waitUntil = 0f;
        Application.logMessageReceived -= Note;
        Application.logMessageReceived += Note;
        EditorApplication.update -= Step;
        EditorApplication.update += Step;
        return "started";
    }

    private static void Note(string text, string stack, LogType type)
    {
        if (type != LogType.Log && type != LogType.Warning && !text.Contains("MCP") && !text.Contains("WebSocket")) errors.Add(text + " @ " + stack.Split('\n').FirstOrDefault());
    }

    private static void Step()
    {
        if (Application.isPlaying && Time.unscaledTime < waitUntil) return;
        bool more = Application.isPlaying && steps.MoveNext();
        if (more) { waitUntil = Time.unscaledTime + (steps.Current is float seconds ? seconds : 0f); return; }
        EditorApplication.update -= Step;
        Application.logMessageReceived -= Note;
        File.WriteAllText(Folder + "/report.txt", report + "DONE\n");
    }

    private static IEnumerator Tour(string[] places)
    {
        foreach (string place in places)
        {
            errors.Clear();
            GameManager game = GameManager.Instance;
            int index = System.Array.FindIndex(game.Missions, m => m != null && m.Scene == place);
            if (index < 0 || !Application.CanStreamedLevelBeLoaded(place)) { report.AppendLine(place + ": not in the build"); continue; }
            float asked = Time.unscaledTime;
            game.StartMission(index);
            yield return 0.5f;
            while ((SceneManager.GetActiveScene().name != place || GameManager.Instance == null || GameManager.Instance.State != GameManager.EState.Playing) && Time.unscaledTime < asked + 15f) yield return 0.1f;
            game = GameManager.Instance;
            float loading = Time.unscaledTime - asked;
            yield return 1.5f;
            ScreenCapture.CaptureScreenshot($"{Folder}/{place}_1.png");

            NPC[] people = Object.FindObjectsByType<NPC>();
            Vector3[] before = people.Select(p => p.transform.position).ToArray();
            Critter[] animals = Object.FindObjectsByType<Critter>();
            Vector3[] animalsBefore = animals.Select(a => a.transform.position).ToArray();
            Transform[] cars = Object.FindObjectsByType<Traffic>().SelectMany(t => t.transform.Cast<Transform>()).ToArray();
            Vector3[] carsBefore = cars.Select(c => c.position).ToArray();
            int frames = Time.frameCount;
            float from = Time.unscaledTime;
            yield return 3f;
            float fps = (Time.frameCount - frames) / (Time.unscaledTime - from);
            int moved = people.Where((p, i) => p != null && Vector3.Distance(p.transform.position, before[i]) > 0.3f).Count();
            string life = $"animals {animals.Where((a, i) => a != null && Vector3.Distance(a.transform.position, animalsBefore[i]) > 0.05f).Count()}/{animals.Length}, cars {cars.Where((c, i) => c != null && Vector3.Distance(c.position, carsBefore[i]) > 0.5f).Count()}/{cars.Length}, sounds {Object.FindObjectsByType<AudioSource>().Count(a => a.isPlaying && a.volume > 0.005f)}";
            int stock = AisleStocker.Instance == null ? 0 : AisleStocker.Instance.Spots.Count(s => !s.IsEmpty);
            string short_ = string.Join(",", game.Mission.Objectives.Where(o => AisleStocker.Instance.Spots.Count(s => s.Item == o.Item && !s.IsEmpty) < o.Amount).Select(o => o.Item.name));

            // Really steal one: stand at the shelf, look at it, take it and hide it.
            string took = "nothing to take";
            PlayerController player = PlayerController.Instance;
            AisleStocker.Spot spot = AisleStocker.Instance == null ? null : AisleStocker.Instance.Spots.FirstOrDefault(s => !s.IsEmpty && game.StillNeeds(s.Item));
            if (spot != null && game.State == GameManager.EState.Playing)
            {
                Vector3 back = Vector3.ProjectOnPlane(spot.StandPoint - spot.Position, Vector3.up).normalized;
                Vector3 feet = spot.StandPoint + back * 0.25f;
                Rigidbody body = player.GetComponent<Rigidbody>();
                player.transform.position = feet + Vector3.up * (player.transform.position.y - Location.Current.transform.position.y > 5f ? 0.1f : 0.05f);
                body.position = player.transform.position;
                body.linearVelocity = Vector3.zero;
                yield return 0.1f;
                Vector3 aim = spot.Position + Vector3.up * 0.1f - player.Camera.transform.position;
                player.transform.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(aim, Vector3.up));
                typeof(PlayerController).GetField("currentPitch", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(player, -Mathf.Atan2(aim.y, new Vector2(aim.x, aim.z).magnitude) * Mathf.Rad2Deg);
                yield return 0.9f;
                ScreenCapture.CaptureScreenshot($"{Folder}/{place}_3.png");
                yield return 0.1f;
                Inventory bag = game.Inventory;
                int hiddenBefore = bag.HiddenItems;
                aim = spot.Position + Vector3.up * 0.1f - player.Camera.transform.position;
                typeof(PlayerController).GetMethod("TryTake", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(player, new object[] { new Ray(player.Camera.transform.position, aim) });
                Item got = bag.HandItem;
                bag.SendMessage("OnHand");
                yield return 1.9f;
                took = got == null ? $"COULD NOT TAKE {spot.Item.name} ({aim.magnitude:F1} m)" : bag.HiddenItems > hiddenBefore ? "took and hid " + got.name : "took " + got.name + " but NOT HIDDEN";
            }
            string state = player.IsGrabbed && game.State == GameManager.EState.Playing ? "Caught" : game.State.ToString();

            // Somebody else's view: over the shoulder of the first person who walks.
            Getaway away = Location.Current.Getaway;
            string ride = "on foot";
            if (state == "Playing")
            {
                if (away.OnFoot) game.Pass();
                else
                {
                    away.StartCoroutine((IEnumerator)typeof(Getaway).GetMethod("Ride", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(away, new object[] { game }));
                    Vector3 start = away.transform.position;
                    yield return 1.6f;
                    ScreenCapture.CaptureScreenshot($"{Folder}/{place}_2.png");
                    yield return 1.2f;
                    ride = Vector3.Distance(start, away.transform.position).ToString("F0") + " m";
                    yield return 1.2f;
                }
                yield return 0.3f;
            }
            report.AppendLine($"{place}: load {loading:F1}s, fps {fps:F0}, people {moved}/{people.Length} moved, {life}, stock {stock}{(short_ == "" ? "" : " SHORT OF " + short_)}, {took}, then {state}, ride {ride}, end {game.State}, errors {errors.Count}{(errors.Count > 0 ? ": " + string.Join(" || ", errors.Distinct().Take(3)) : "")}");
            File.WriteAllText(Folder + "/report.txt", report.ToString());
        }
        SnackShack.Online.Progress.Testing = false;
    }
}
