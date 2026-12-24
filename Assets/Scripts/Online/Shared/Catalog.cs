#nullable disable
using System.Collections.Generic;

namespace SnackShack.Shared
{
    /// <summary>Where something is worn. One piece per slot, except gear, which has two pockets of its own.</summary>
    public enum Slot { Gear, Hat, Face, Outfit, Bag }

    /// <summary>Something to own: gear that helps on a job, or a cosmetic that only looks good.</summary>
    public sealed class Piece
    {
        public string Id = "", Name = "", Text = "", Icon = "";
        public Slot Slot;
        /// <summary>In stolen cash. 0: not for sale, it has to be stolen.</summary>
        public int Price;
        /// <summary>The scene it can be stolen in, or empty.</summary>
        public string FoundIn = "";
    }

    /// <summary>A pile of cash sold for real money. The price is the store's own.</summary>
    public sealed class CashPack
    {
        public string Id = "", Name = "";
        public int Cash;
    }

    /// <summary>
    /// What there is to earn, buy and steal. The game and the server both compile this file, so they always agree.
    /// No Unity types here.
    /// </summary>
    public static class Catalog
    {
        public const int WornGear = 2;

        /// <summary>Every job's scene and pay, in order. A test in the editor checks it against the mission assets.</summary>
        public static readonly (string Scene, int Reward)[] Missions =
        {
            ("Farm", 20), ("LemonadeLane", 25), ("Campsite", 30), ("Treehouse", 32), ("PetrolStation", 35),
            ("Bakery", 45), ("FishingPier", 48), ("School", 50), ("Laundromat", 52), ("Fair", 50),
            ("GardenCentre", 56), ("Beach", 60), ("Library", 62), ("PizzaPlace", 66), ("Diner", 70),
            ("SwimmingPool", 72), ("BowlingAlley", 76), ("Cinema", 80), ("ToyShop", 82), ("ConstructionSite", 84),
            ("Zoo", 88), ("SkiLodge", 90), ("Warehouse", 90), ("SushiStreet", 95), ("WesternTown", 98),
            ("Lighthouse", 100), ("FreightYard", 105), ("ArcadeHall", 108), ("Castle", 112), ("Office", 120),
            ("Aquarium", 124), ("FilmStudio", 130), ("Supermarket", 150), ("Theatre", 152), ("Stadium", 156),
            ("TrainStation", 160), ("PoliceStation", 170), ("Museum", 180), ("HauntedHouse", 184), ("Bazaar", 188),
            ("Airport", 192), ("PirateShip", 200), ("Mansion", 210), ("CruiseShip", 220), ("ArcticBase", 235),
            ("Factory", 300), ("JungleTemple", 260), ("VolcanoLair", 285), ("SpaceCentre", 320), ("MoonBase", 500)
        };

        public static readonly Piece[] Pieces =
        {
            Gear("shoes", "Soft socks", 40, "crouch", "Guards hear you running from half as far."),
            Gear("glasses", "Fake moustache", 60, "eye", "People get suspicious 40% slower."),
            Gear("runner", "Racing trainers", 80, "burst", "Sprint 20% faster."),
            Gear("pockets", "Deep pockets", 110, "bag", "Two extra pockets, as quick as the others."),
            Gear("jammer", "Camera jammer", 140, "shield", "Cameras stay off twice as long, from twice as far."),
            Gear("gloves", "Quick gloves", 160, "check", "Hide loot in half the time."),

            Sold("hat_beanie", Slot.Hat, "Burglar beanie", 60, "The classic. Itchy, but honest work."),
            Sold("hat_cap", Slot.Hat, "Backwards cap", 90, "Nobody suspects a skater."),
            Sold("hat_top", Slot.Hat, "Top hat", 420, "For the gentleman thief."),
            Sold("hat_party", Slot.Hat, "Party hat", 150, "Every robbery is somebody's birthday."),
            Found("hat_straw", Slot.Hat, "Farmer's straw hat", "Farm", "Smells of hay."),
            Found("hat_chef", Slot.Hat, "Baker's hat", "Bakery", "Still warm."),
            Found("hat_hard", Slot.Hat, "Hard hat", "ConstructionSite", "Safety first, stealing second."),
            Found("hat_cowboy", Slot.Hat, "Sheriff's hat", "WesternTown", "This town was big enough."),
            Found("hat_crown", Slot.Hat, "King's crown", "Castle", "It suits you better."),
            Found("hat_police", Slot.Hat, "Police cap", "PoliceStation", "The boldest hat there is."),
            Found("hat_pirate", Slot.Hat, "Captain's hat", "PirateShip", "Yo ho ho."),

            Sold("face_mask", Slot.Face, "Bandit mask", 50, "Hides everything but the eyes."),
            Sold("face_shades", Slot.Face, "Cool shades", 120, "Indoors, at night, always."),
            Sold("face_monocle", Slot.Face, "Monocle", 300, "Inspect the merchandise."),
            Found("face_goggles", Slot.Face, "Swim goggles", "SwimmingPool", "Slightly foggy."),
            Found("face_star", Slot.Face, "Film star glasses", "FilmStudio", "No autographs, please."),

            Sold("outfit_midnight", Slot.Outfit, "Midnight stripes", 180, "Dark blue, for the late shift."),
            Sold("outfit_candy", Slot.Outfit, "Candy stripes", 240, "Red and white and sweet all over."),
            Sold("outfit_lime", Slot.Outfit, "Lime soda", 240, "Very hard to miss."),
            Sold("outfit_gold", Slot.Outfit, "Golden thief", 2500, "Crime pays."),
            Found("outfit_space", Slot.Outfit, "Moon suit", "MoonBase", "One giant leap for thief-kind."),

            Sold("bag_red", Slot.Bag, "Tomato sack", 70, "Goes with everything stolen."),
            Sold("bag_money", Slot.Bag, "Money bag", 350, "With a big $ on it. Subtle."),
            Found("bag_teddy", Slot.Bag, "Teddy backpack", "ToyShop", "He holds your snacks for you.")
        };

        public static readonly CashPack[] Packs =
        {
            new CashPack { Id = "cash_small", Name = "Pocket money", Cash = 500 },
            new CashPack { Id = "cash_medium", Name = "Stuffed wallet", Cash = 1500 },
            new CashPack { Id = "cash_large", Name = "Sack of cash", Cash = 4000 },
            new CashPack { Id = "cash_huge", Name = "The whole till", Cash = 10000 }
        };

        private static Dictionary<string, Piece> byId;

        /// <summary>The piece with this id, or null.</summary>
        public static Piece Find(string id)
        {
            if (byId == null)
            {
                var made = new Dictionary<string, Piece>();
                foreach (Piece piece in Pieces) made.Add(piece.Id, piece);
                byId = made;
            }
            return id != null && byId.TryGetValue(id, out Piece found) ? found : null;
        }

        public static CashPack FindPack(string id)
        {
            foreach (CashPack pack in Packs) if (pack.Id == id) return pack;
            return null;
        }

        private static Piece Gear(string id, string name, int price, string icon, string text) =>
            new Piece { Id = id, Name = name, Price = price, Icon = icon, Text = text, Slot = Slot.Gear };

        private static Piece Sold(string id, Slot slot, string name, int price, string text) =>
            new Piece { Id = id, Name = name, Price = price, Text = text, Slot = slot };

        private static Piece Found(string id, Slot slot, string name, string scene, string text) =>
            new Piece { Id = id, Name = name, FoundIn = scene, Text = text, Slot = slot };
    }
}
