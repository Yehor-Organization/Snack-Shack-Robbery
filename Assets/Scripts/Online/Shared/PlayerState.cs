#nullable disable
using System.Collections.Generic;

namespace SnackShack.Shared
{
    /// <summary>Everything a player has. Settings such as sound stay on the device.</summary>
    public sealed class PlayerState
    {
        public int Cash { get; set; }
        /// <summary>How many jobs are open, from 1.</summary>
        public int Unlocked { get; set; } = 1;
        public int Sugar { get; set; }
        /// <summary>When the lump now on its way began, in unix seconds.</summary>
        public long SugarSince { get; set; }
        public int ArcadeBest { get; set; }
        public List<string> Owned { get; set; } = new List<string>();
        public List<string> Worn { get; set; } = new List<string>();
        /// <summary>The job being played (its index), or -1, and when it began.</summary>
        public int Playing { get; set; } = -1;
        public long PlayingSince { get; set; }
        /// <summary>Progress from before accounts was brought in. Happens once.</summary>
        public bool Imported { get; set; }

        public PlayerState Clone()
        {
            var copy = (PlayerState)MemberwiseClone();
            copy.Owned = new List<string>(Owned);
            copy.Worn = new List<string>(Worn);
            return copy;
        }
    }

    /// <summary>One thing the player did. Kept on the device until the server has it, and never counted twice (by its id).</summary>
    public sealed class GameOp
    {
        public string Id { get; set; } = "";
        public string Kind { get; set; } = "";
        /// <summary>A piece's id, where the kind needs one.</summary>
        public string Target { get; set; } = "";
        /// <summary>A job's index, a score, or cash (spend).</summary>
        public int Amount { get; set; }
        /// <summary>When, in unix seconds, by the device's clock.</summary>
        public long At { get; set; }
        /// <summary>Cosmetics carried out of the job (pass).</summary>
        public List<string> Loot { get; set; } = new List<string>();
        /// <summary>Progress from before accounts (import).</summary>
        public PlayerState Old { get; set; }
    }

    public static class OpKinds
    {
        public const string Start = "start", Pass = "pass", Buy = "buy", Wear = "wear", TakeOff = "takeoff", Arcade = "arcade", Spend = "spend", Import = "import";
    }

    /// <summary>Numbers the admin web can change. The game keeps the last ones it was sent for playing offline.</summary>
    public sealed class GameConfig
    {
        public int StartingCash { get; set; } = 50;
        public int SugarMax { get; set; } = 5;
        public int SugarMinutes { get; set; } = 8;
        public int AdSugar { get; set; } = 1;
        public int AdCash { get; set; } = 40;
        /// <summary>Prices that differ from the catalog's, by piece.</summary>
        public Dictionary<string, int> Prices { get; set; } = new Dictionary<string, int>();

        public int PriceOf(Piece piece) => Prices != null && Prices.TryGetValue(piece.Id, out int price) ? price : piece.Price;
    }
}
