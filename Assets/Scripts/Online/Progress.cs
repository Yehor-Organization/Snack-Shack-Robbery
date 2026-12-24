using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Utilities;
using SnackShack.Shared;
using UnityEngine;

namespace SnackShack.Online
{
    /// <summary>
    /// The player's game on this device. Everything happens here straight away and is written down; the server gets it when
    /// it can be reached, does the same on its own copy, and its answer wins.
    /// </summary>
    public static class Progress
    {
        private sealed class Saved
        {
            public PlayerState State;
            public GameConfig Config = new GameConfig();
            public List<GameOp> Waiting = new List<GameOp>();
            /// <summary>The server's clock minus this device's.</summary>
            public long Ahead;
        }

        private const int MostAtOnce = 200;
        private static Saved saved;
        private static PlayerState test;
        private static Task syncing;
        private static float nextTry;
        private static int failures;

        /// <summary>Something changed that wasn't done here: the screens show it.</summary>
        public static event Action Changed;

        public static PlayerState State => test ?? Data.State;
        public static GameConfig Config => Data.Config;
        public static int Waiting => Data.Waiting.Count;
        public static long Now => DateTimeOffset.UtcNow.ToUnixTimeSeconds() + (saved != null ? saved.Ahead : 0);

        /// <summary>Tests play with a copy: nothing they do is kept or sent, and jobs are free.</summary>
        public static bool Testing
        {
            get => test != null;
            set => test = value ? Data.State.Clone() : null;
        }

        private static Saved Data
        {
            get
            {
                if (saved == null) Open();
                return saved;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            saved = null;
            test = null;
            syncing = null;
            Changed = null;
            nextTry = 0f;
            failures = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Begin()
        {
            AotHelper.EnsureDictionary<string, int>();
            var keeper = new GameObject("Progress keeper").AddComponent<ProgressKeeper>();
            UnityEngine.Object.DontDestroyOnLoad(keeper.gameObject);
        }

        // ------------------------------------------------------------ on this device
        private static string FileOf(string who) => Path.Combine(Application.persistentDataPath, "player-" + who + ".json");
        private static string Who => Account.SignedIn ? Account.Session.UserId : "guest";

        /// <summary>Reads the game of whoever is signed in now.</summary>
        public static void Open()
        {
            string file = FileOf(Who);
            saved = Read(file) ?? Read(file + ".old") ?? new Saved();
            saved.Config = saved.Config ?? new GameConfig();
            saved.Waiting = saved.Waiting ?? new List<GameOp>();
            if (saved.State == null) saved.State = GameRules.New(saved.Config, Now);
            nextTry = 0f;
            failures = 0;
            if (!saved.State.Imported) BringOld();
            Changed?.Invoke();
        }

        private static Saved Read(string file)
        {
            try { return File.Exists(file) ? JsonConvert.DeserializeObject<Saved>(File.ReadAllText(file)) : null; }
            catch (Exception e) when (e is IOException || e is JsonException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning("Can't read the saved game: " + e.Message);
                return null;
            }
        }

        private static void Write()
        {
            string file = FileOf(Who);
            try
            {
                // Never a half-written save: the last one stays until the new one is complete.
                File.WriteAllText(file + ".new", JsonConvert.SerializeObject(saved));
                if (File.Exists(file))
                {
                    File.Delete(file + ".old");
                    File.Move(file, file + ".old");
                }
                File.Move(file + ".new", file);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) { Debug.LogWarning("Can't save the game: " + e.Message); }
        }

        /// <summary>The account is gone: so is its game here.</summary>
        public static void Forget()
        {
            foreach (string end in new[] { "", ".old", ".new" }) File.Delete(FileOf(Who) + end);
            saved = null;
        }

        /// <summary>Progress from before accounts goes to the first one that signs in here, once.</summary>
        private static void BringOld()
        {
            PlayerState old = null;
            string guest = FileOf("guest");
            if (Account.SignedIn && File.Exists(guest)) old = Read(guest)?.State;
            else if (PlayerPrefs.HasKey("UnlockedMissions") || PlayerPrefs.HasKey("Cash"))
            {
                old = new PlayerState { Cash = PlayerPrefs.GetInt("Cash", 50), Unlocked = PlayerPrefs.GetInt("UnlockedMissions", 1), ArcadeBest = PlayerPrefs.GetInt("Arcade", 0) };
                foreach (Piece piece in Catalog.Pieces)
                {
                    if (PlayerPrefs.GetInt("Own " + piece.Id, 0) == 1) old.Owned.Add(piece.Id);
                    if (PlayerPrefs.GetInt("Wear " + piece.Id, 0) == 1) old.Worn.Add(piece.Id);
                }
            }
            if (old == null || Do(OpKinds.Import, old: old) != null) return;
            foreach (string key in new[] { "UnlockedMissions", "Cash", "Arcade", "Sugar", "SugarTime" }) PlayerPrefs.DeleteKey(key);
            foreach (Piece piece in Catalog.Pieces)
            {
                PlayerPrefs.DeleteKey("Own " + piece.Id);
                PlayerPrefs.DeleteKey("Wear " + piece.Id);
            }
            PlayerPrefs.Save();
            if (Account.SignedIn && File.Exists(guest))
            {
                File.Delete(guest);
                File.Delete(guest + ".old");
            }
        }

        // ------------------------------------------------------------ playing
        /// <summary>Does it, or says why not.</summary>
        public static string Do(string kind, string target = "", int amount = 0, List<string> loot = null, PlayerState old = null)
        {
            var op = new GameOp { Id = Guid.NewGuid().ToString("N"), Kind = kind, Target = target, Amount = amount, At = Now, Loot = loot ?? new List<string>(), Old = old };
            if (test != null)
            {
                if (kind == OpKinds.Start) return null;
                if (kind == OpKinds.Pass)
                {
                    test.Playing = amount;
                    test.PlayingSince = 0;
                }
                return GameRules.Apply(test, op, Config, Now);
            }
            string error = GameRules.Apply(Data.State, op, saved.Config, op.At);
            if (error != null) return error;
            if (Server.On && Account.SignedIn) saved.Waiting.Add(op);
            Write();
            // Soon, but several things done together go together.
            nextTry = Mathf.Min(nextTry, Time.realtimeSinceStartup + 2f);
            return null;
        }

        /// <summary>Without a server, a reward is just given. With one, only the server gives rewards.</summary>
        public static void GiveHere(int cash, int sugar)
        {
            if (Server.On) return;
            GameRules.Give(State, cash, sugar);
            if (test == null) Write();
            Changed?.Invoke();
        }

        /// <summary>Keeps the sugar filling up with time.</summary>
        public static void Refill() => GameRules.Refill(State, Config, Now);

        // ------------------------------------------------------------ the server
        public static void Tick()
        {
            if (!Server.On || !Account.SignedIn || Account.Expired || Time.realtimeSinceStartup < nextTry) return;
            if (syncing == null || syncing.IsCompleted) _ = Sync();
        }

        public static void Soon() => nextTry = 0f;

        /// <summary>Sends what's waiting and takes the server's answer. Doesn't throw; offline it just tries again later.</summary>
        public static Task Sync()
        {
            if (!Server.On || !Account.SignedIn) return Task.CompletedTask;
            if (syncing == null || syncing.IsCompleted) syncing = SyncNow();
            return syncing;
        }

        private static async Task SyncNow()
        {
            Saved mine = Data;
            do
            {
                var request = new SyncRequest { Platform = Application.platform.ToString(), AppVersion = Application.version };
                request.Ops.AddRange(mine.Waiting.GetRange(0, Mathf.Min(MostAtOnce, mine.Waiting.Count)));
                Reply<SyncResponse> reply = await Account.Send<SyncResponse>("POST", "game/sync", request);
                // Someone else signed in meanwhile: this answer isn't theirs.
                if (saved != mine) return;
                if (!reply.Ok || reply.Value?.State == null)
                {
                    failures++;
                    nextTry = Time.realtimeSinceStartup + Mathf.Min(600f, 15f * Mathf.Pow(2f, Mathf.Min(failures, 6)));
                    return;
                }
                failures = 0;
                // Every minute while playing is enough to notice a gift or another device.
                nextTry = Time.realtimeSinceStartup + 60f;

                SyncResponse answer = reply.Value;
                mine.Waiting.RemoveRange(0, request.Ops.Count);
                mine.Ahead = answer.Now - DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                if (answer.Config != null) mine.Config = answer.Config;
                mine.State = answer.State;
                // What was done while the answer was on its way.
                foreach (GameOp op in mine.Waiting) GameRules.Apply(mine.State, op, mine.Config, op.At);
                foreach (RejectedOp no in answer.Rejected ?? new List<RejectedOp>()) Debug.Log("The server didn't take " + no.Id + ": " + no.Error);
                Write();
                Changed?.Invoke();
            }
            while (mine.Waiting.Count > 0);
        }
    }

    /// <summary>Syncs now and then, when the game comes back to the front, and before it goes away.</summary>
    public sealed class ProgressKeeper : MonoBehaviour
    {
        private void Update() => Progress.Tick();

        private void OnApplicationFocus(bool focused)
        {
            if (focused) Progress.Soon();
        }

        private void OnApplicationPause(bool paused) => Progress.Soon();
    }
}
