#nullable disable
using System;
using System.Collections.Generic;

namespace SnackShack.Shared
{
    /// <summary>
    /// What each thing a player does changes, and what isn't allowed. The game runs it straight away, so everything works
    /// offline; the server runs the same code later on its own copy, and the server's answer wins.
    /// </summary>
    public static class GameRules
    {
        /// <summary>Nobody finishes a job faster than this.</summary>
        public const int ShortestJob = 8;
        private const int MostImportedCash = 20000, MostArcade = 100000;

        public static PlayerState New(GameConfig config, long now) =>
            new PlayerState { Cash = config.StartingCash, Sugar = config.SugarMax, SugarSince = now };

        /// <summary>Adds the lumps that time has brought.</summary>
        public static void Refill(PlayerState state, GameConfig config, long now)
        {
            // A clock that was set back must not lock anyone out.
            if (state.SugarSince > now) state.SugarSince = now;
            if (state.Sugar >= config.SugarMax) return;
            long lump = Math.Max(1, config.SugarMinutes) * 60L, more = (now - state.SugarSince) / lump;
            if (more <= 0) return;
            state.Sugar = (int)Math.Min(config.SugarMax, state.Sugar + more);
            state.SugarSince += more * lump;
        }

        /// <summary>Seconds until the next lump, 0 when full.</summary>
        public static int Wait(PlayerState state, GameConfig config, long now) =>
            state.Sugar >= config.SugarMax ? 0 : (int)Math.Max(0, Math.Max(1, config.SugarMinutes) * 60L - (now - state.SugarSince));

        /// <summary>From an ad, a purchase or an admin. Bought or given lumps may go over the usual most.</summary>
        public static void Give(PlayerState state, int cash, int sugar)
        {
            state.Cash = (int)Math.Max(0, Math.Min(int.MaxValue, (long)state.Cash + cash));
            state.Sugar = (int)Math.Max(0, Math.Min(999, (long)state.Sugar + sugar));
        }

        /// <summary>Does it, or says why not and changes nothing. <paramref name="now"/> is the time it counts as happening.</summary>
        public static string Apply(PlayerState state, GameOp op, GameConfig config, long now)
        {
            Refill(state, config, now);
            switch (op.Kind)
            {
                case OpKinds.Start: return Start(state, op, config, now);
                case OpKinds.Pass: return Pass(state, op, config, now);
                case OpKinds.Buy: return Buy(state, op, config);
                case OpKinds.Wear: return Wear(state, op);
                case OpKinds.TakeOff:
                    state.Worn.Remove(op.Target);
                    return null;
                case OpKinds.Arcade:
                    if (op.Amount < 0 || op.Amount > MostArcade) return "That score isn't possible.";
                    state.ArcadeBest = Math.Max(state.ArcadeBest, op.Amount);
                    return null;
                case OpKinds.Spend:
                    // A bribe on the job.
                    if (op.Amount <= 0) return "Nothing to pay.";
                    if (state.Cash < op.Amount) return "Not enough cash.";
                    state.Cash -= op.Amount;
                    return null;
                case OpKinds.Import: return Import(state, op);
                default: return "Unknown: " + op.Kind;
            }
        }

        private static string Start(PlayerState state, GameOp op, GameConfig config, long now)
        {
            if (op.Amount < 0 || op.Amount >= Catalog.Missions.Length || op.Amount >= state.Unlocked) return "That job isn't open yet.";
            if (state.Sugar <= 0) return "Out of sugar.";
            if (state.Sugar >= config.SugarMax) state.SugarSince = now;
            state.Sugar--;
            state.Playing = op.Amount;
            state.PlayingSince = now;
            return null;
        }

        private static string Pass(PlayerState state, GameOp op, GameConfig config, long now)
        {
            if (state.Playing < 0 || op.Amount != state.Playing) return "That job wasn't started.";
            if (now - state.PlayingSince < ShortestJob) return "That was too quick.";
            var (scene, reward) = Catalog.Missions[op.Amount];
            state.Playing = -1;
            state.Cash += reward;
            // A clean getaway gives the lump back.
            if (state.Sugar < config.SugarMax) state.Sugar++;
            state.Unlocked = Math.Max(state.Unlocked, Math.Min(op.Amount + 2, Catalog.Missions.Length));
            foreach (string id in op.Loot ?? new List<string>())
            {
                Piece piece = Catalog.Find(id);
                if (piece != null && piece.FoundIn == scene && !state.Owned.Contains(id)) state.Owned.Add(id);
            }
            return null;
        }

        private static string Buy(PlayerState state, GameOp op, GameConfig config)
        {
            Piece piece = Catalog.Find(op.Target);
            if (piece == null) return "There's no such thing.";
            if (state.Owned.Contains(piece.Id)) return "You already have that.";
            int price = config.PriceOf(piece);
            if (price <= 0) return "That isn't for sale. It has to be stolen.";
            if (state.Cash < price) return "Not enough cash.";
            state.Cash -= price;
            state.Owned.Add(piece.Id);
            return null;
        }

        private static string Wear(PlayerState state, GameOp op)
        {
            Piece piece = Catalog.Find(op.Target);
            if (piece == null || !state.Owned.Contains(piece.Id)) return "You don't have that.";
            if (state.Worn.Contains(piece.Id)) return null;
            if (piece.Slot == Slot.Gear)
            {
                if (state.Worn.FindAll(id => Catalog.Find(id)?.Slot == Slot.Gear).Count >= Catalog.WornGear) return "Take something off first.";
            }
            else state.Worn.RemoveAll(id => Catalog.Find(id)?.Slot == piece.Slot);
            state.Worn.Add(piece.Id);
            return null;
        }

        /// <summary>Progress from before accounts, once, and never less than the account has already.</summary>
        private static string Import(PlayerState state, GameOp op)
        {
            if (state.Imported) return "Old progress was already brought in.";
            state.Imported = true;
            PlayerState old = op.Old;
            if (old == null) return null;
            state.Cash = Math.Max(state.Cash, Math.Min(old.Cash, MostImportedCash));
            state.Unlocked = Math.Max(state.Unlocked, Math.Min(old.Unlocked, Catalog.Missions.Length));
            state.ArcadeBest = Math.Max(state.ArcadeBest, Math.Min(old.ArcadeBest, MostArcade));
            foreach (string id in old.Owned ?? new List<string>())
                if (Catalog.Find(id)?.Slot == Slot.Gear && !state.Owned.Contains(id)) state.Owned.Add(id);
            foreach (string id in old.Worn ?? new List<string>()) Wear(state, new GameOp { Target = id });
            return null;
        }
    }
}
