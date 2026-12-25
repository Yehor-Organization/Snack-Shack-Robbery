using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

/// <summary>
/// Builds the apartment and the fifty mission scenes, each a different place. Everything under "Location" is made
/// here, so change the layout in this file and run the menu item again. The player, UI and game systems come from
/// Assets/Prefabs/GameSystems.prefab, which is shared by every scene.
/// </summary>
public static partial class Places
{
    private const string Folder = "Assets/Scenes/Missions";
    private const string SystemsPath = "Assets/Prefabs/GameSystems.prefab";
    private static readonly Dictionary<string, Item> items = new Dictionary<string, Item>();
    private static Item I(string name) => items[name];

    [MenuItem("Snack Shack/Rebuild All Places")]
    public static void Run()
    {
        Prepare();
        Apartment();
        foreach (string place in All.Where(p => typeof(Places).GetMethod(p) != null)) Build(place);
        SetUpSystems();
        BuildList();
    }

    /// <summary>In the order they are unlocked.</summary>
    public static readonly string[] All =
    {
        "Farm", "LemonadeLane", "Campsite", "Treehouse", "PetrolStation", "Bakery", "FishingPier", "School", "Laundromat", "Fair",
        "GardenCentre", "Beach", "Library", "PizzaPlace", "Diner", "SwimmingPool", "BowlingAlley", "Cinema", "ToyShop", "ConstructionSite",
        "Zoo", "SkiLodge", "Warehouse", "SushiStreet", "WesternTown", "Lighthouse", "FreightYard", "ArcadeHall", "Castle", "Office",
        "Aquarium", "FilmStudio", "Supermarket", "Theatre", "Stadium", "TrainStation", "PoliceStation", "Museum", "HauntedHouse", "Bazaar",
        "Airport", "PirateShip", "Mansion", "CruiseShip", "ArcticBase", "Factory", "JungleTemple", "VolcanoLair", "SpaceCentre", "MoonBase",
        "Junkyard", "Vineyard", "Circus", "Hospital", "SubwayStation", "TvStation", "GrandHotel", "OilRig", "Submarine", "CheeseCave",
        "ChristmasMarket", "RaceTrack", "CanalCity", "HotSprings", "DinoPark", "Pyramid", "WizardSchool", "Airship", "Atlantis", "GiantsKitchen",
    };

    public static void Build(string place) => typeof(Places).GetMethod(place).Invoke(null, null);

    /// <summary>Everything the places need, without building any.</summary>
    public static void Prepare()
    {
        items.Clear();
        PlaceKit.SetUpEffects();
        SetUpItems();
        SetUpPeople();
        SetUpMissions();
        SetUpSystems();
    }

    private static void LoadItems()
    {
        if (items.Count > 0) return;
        foreach (string guid in AssetDatabase.FindAssets("t:Item", new[] { "Assets/Items" }))
        {
            var item = AssetDatabase.LoadAssetAtPath<Item>(AssetDatabase.GUIDToAssetPath(guid));
            items[item.name] = item;
        }
    }

    // ================================================================ things to steal
    public static void SetUpItems()
    {
        StoreDressing.Product("Can", "can", new Vector3(0.14f, 0.28f, 0.14f));
        StoreDressing.Product("Cereal", "cereal", new Vector3(0.10f, 0.50f, 0.40f));
        StoreDressing.Product("ChocolateBar", "chocolate", new Vector3(0.10f, 0.03f, 0.30f));
        Tune("Can", 0.26f, 0f);
        Tune("Cereal", 0.5f, 90f);
        Tune("ChocolateBar", 0.42f, 90f);

        New("Eggs", "eggs", "Eggs", new Vector3(0.30f, 0.17f, 0.16f), 0.42f);
        New("Honey", "honey", "Honey", new Vector3(0.14f, 0.17f, 0.14f), 0.24f);
        New("Pumpkin", "pumpkin", "Pumpkin", new Vector3(0.33f, 0.28f, 0.33f), 0.48f);
        New("Pie", "pie", "Cherry pie", new Vector3(0.29f, 0.08f, 0.29f), 0.42f);
        New("Crisps", "crisps", "Crisps", new Vector3(0.24f, 0.35f, 0.12f), 0.32f);
        New("Soda", "soda", "Soda", new Vector3(0.09f, 0.28f, 0.09f), 0.2f);
        New("Teddy", "teddy", "Teddy bear", new Vector3(0.27f, 0.39f, 0.26f), 0.42f);
        New("Donuts", "donuts", "Donuts", new Vector3(0.34f, 0.24f, 0.28f), 0.5f);
        New("Sneakers", "sneakers", "Sneakers", new Vector3(0.35f, 0.15f, 0.21f), 0.5f);
        New("Radio", "radio", "Radio", new Vector3(0.42f, 0.28f, 0.14f), 0.6f);
        New("Marshmallows", "marshmallows", "Marshmallows", new Vector3(0.24f, 0.28f, 0.12f), 0.34f);
        New("IceCream", "icecream", "Ice cream", new Vector3(0.13f, 0.37f, 0.13f), 0.26f);
        New("Burger", "burger", "Burger", new Vector3(0.22f, 0.16f, 0.22f), 0.36f);
        New("Popcorn", "popcorn", "Popcorn", new Vector3(0.18f, 0.28f, 0.19f), 0.32f);
        New("Laptop", "laptop", "Laptop", new Vector3(0.34f, 0.24f, 0.29f), 0.6f);
        New("GoldenDonut", "golden_donut", "Golden Donut", new Vector3(0.36f, 0.35f, 0.14f), 0.6f);
        New("Cake", "cake", "Party cake", new Vector3(0.36f, 0.29f, 0.36f), 0.7f);
        New("Candy", "candy", "Candy jar", new Vector3(0.17f, 0.21f, 0.17f), 0.3f);
        New("Cheese", "cheese", "Cheese", new Vector3(0.20f, 0.13f, 0.16f), 0.34f);
        New("Console", "console", "Game console", new Vector3(0.36f, 0.30f, 0.12f), 0.5f);
        New("Lemonade", "lemonade", "Lemonade", Size("lemonade"), 0.28f);
        New("Cookies", "cookies", "Cookie jar", Size("cookies"), 0.36f);
        New("Cupcake", "cupcake", "Cupcake", Size("cupcake"), 0.26f);
        New("Fish", "fish", "Fresh fish", Size("fish"), 0.56f);
        New("Pizza", "pizza", "Pizza", Size("pizza"), 0.5f);
        New("Pretzel", "pretzel", "Pretzel", Size("pretzel"), 0.38f);
        New("Lollipop", "lollipop", "Lollipop", Size("lollipop"), 0.24f);
        New("ToyRobot", "toy_robot", "Toy robot", Size("toy_robot"), 0.4f);
        New("Sushi", "sushi", "Sushi", Size("sushi"), 0.46f);
        New("Noodles", "noodles", "Noodles", Size("noodles"), 0.28f);
        New("Banana", "banana", "Bananas", Size("banana"), 0.4f);
        New("HotDog", "hotdog", "Hot dog", Size("hotdog"), 0.36f);
        New("Headphones", "headphones", "Headphones", Size("headphones"), 0.36f);
        New("Trophy", "trophy", "Trophy", Size("trophy"), 0.44f);
        New("Taco", "taco", "Taco", Size("taco"), 0.32f);
        New("Pineapple", "pineapple", "Pineapple", Size("pineapple"), 0.3f);
        New("MoonCheese", "moon_cheese", "Moon cheese", Size("moon_cheese"), 0.42f);
        New("GoldenBanana", "golden_banana", "Golden Banana", Size("golden_banana"), 0.6f);
        New("CottonCandy", "cotton_candy", "Cotton candy", Size("cotton_candy"), 0.32f);
        New("Grapes", "grapes", "Grapes", Size("grapes"), 0.3f);
        New("Jelly", "jelly", "Wobbly jelly", Size("jelly"), 0.3f);
        New("Baguette", "baguette", "Baguettes", Size("baguette"), 0.5f);
        New("Caviar", "caviar", "Caviar", Size("caviar"), 0.24f);
        New("Lobster", "lobster", "Lobster", Size("lobster"), 0.5f);
        New("GoldenCheese", "golden_cheese", "The Big Cheese", Size("golden_cheese"), 0.6f);
        New("Gingerbread", "gingerbread", "Gingerbread man", Size("gingerbread"), 0.24f);
        New("DinoEgg", "dino_egg", "Dinosaur egg", Size("dino_egg"), 0.42f);
        New("Potion", "potion", "Fizzy potion", Size("potion"), 0.26f);
        New("GoldenCookie", "golden_cookie", "The Golden Cookie", Size("golden_cookie"), 0.6f);
        foreach (string guid in AssetDatabase.FindAssets("t:Item", new[] { "Assets/Items" }))
        {
            var item = AssetDatabase.LoadAssetAtPath<Item>(AssetDatabase.GUIDToAssetPath(guid));
            items[item.name] = item;
            Icon(item);
        }
        AssetDatabase.SaveAssets();
    }

    /// <summary>How big a model is, so its collider fits.</summary>
    private static Vector3 Size(string model)
    {
        GameObject made = StoreDressing.Place(model, null, Vector3.zero, 0f);
        Vector3 size = PlaceKit.Local(made).size;
        Object.DestroyImmediate(made);
        return size;
    }

    private static void Tune(string name, float spacing, float turn)
    {
        var item = AssetDatabase.LoadAssetAtPath<Item>("Assets/Items/" + name + ".asset");
        item.ShelfSpacing = spacing;
        item.ShelfTurn = turn;
        EditorUtility.SetDirty(item);
    }

    private static void New(string name, string model, string title, Vector3 size, float spacing)
    {
        string prefab = "Assets/Prefabs/GameObjects/" + name + ".prefab", path = "Assets/Items/" + name + ".asset";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefab) == null) AssetDatabase.CopyAsset("Assets/Prefabs/GameObjects/Cereal.prefab", prefab);
        var item = AssetDatabase.LoadAssetAtPath<Item>(path);
        if (item == null)
        {
            item = ScriptableObject.CreateInstance<Item>();
            AssetDatabase.CreateAsset(item, path);
        }
        StoreDressing.Product(name, model, size);
        StoreDressing.Edit(name, root =>
        {
            root.name = name;
            root.transform.Find("Model").localPosition = Vector3.up * size.y * 0.5f;
            root.transform.Find("Model").localRotation = Quaternion.identity;
            root.GetComponent<ItemInstance>().item = item;
        });
        item.ItemName = title;
        item.MaxAmountStacked = 2;
        item.Prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefab);
        item.ShelfSpacing = spacing;
        EditorUtility.SetDirty(item);
    }

    private static void Icon(Item item)
    {
        var made = Object.Instantiate(item.Prefab);
        made.transform.rotation = Quaternion.Euler(0f, item.ShelfTurn, 0f);
        foreach (LODGroup g in made.GetComponentsInChildren<LODGroup>()) g.ForceLOD(0);
        item.Icon = CutOut(made, made.GetComponentInChildren<MeshRenderer>().bounds, Quaternion.Euler(0f, 24f, 0f) * new Vector3(0f, 0.38f, 1f).normalized, "Assets/Graphics/UI/Items/" + item.name + ".png", 0.92f);
        EditorUtility.SetDirty(item);
    }

    /// <summary>Photographs the thing on black and on white, which gives a clean cut-out. Uses it up.</summary>
    public static Sprite CutOut(GameObject thing, Bounds b, Vector3 from, string path, float room)
    {
        const int size = 256;
        var shots = new Color[2][];
        for (int i = 0; i < 2; i++)
        {
            var studio = new PreviewRenderUtility();
            studio.AddSingleGO(i == 0 ? Object.Instantiate(thing) : thing);
            studio.camera.orthographic = true;
            studio.camera.orthographicSize = b.extents.magnitude * room;
            studio.camera.nearClipPlane = 0.01f;
            studio.camera.farClipPlane = 10f;
            studio.camera.transform.position = b.center + from * 3f;
            studio.camera.transform.LookAt(b.center);
            studio.camera.clearFlags = CameraClearFlags.SolidColor;
            studio.camera.backgroundColor = i == 0 ? Color.black : Color.white;
            studio.ambientColor = new Color(0.55f, 0.55f, 0.55f);
            studio.lights[0].intensity = 1.5f;
            studio.lights[0].transform.rotation = Quaternion.LookRotation(-from) * Quaternion.Euler(16f, 12f, 0f);
            studio.BeginStaticPreview(new Rect(0, 0, size, size));
            studio.camera.Render();
            shots[i] = studio.EndStaticPreview().GetPixels();
            studio.Cleanup();
        }
        var icon = new Texture2D(size, size, TextureFormat.RGBA32, false);
        icon.SetPixels(shots[0].Select((dark, n) =>
        {
            Color light = shots[1][n];
            float alpha = Mathf.Clamp01(1f - ((light.r - dark.r) + (light.g - dark.g) + (light.b - dark.b)) / 3f);
            return alpha < 0.02f ? Color.clear : new Color(dark.r / alpha, dark.g / alpha, dark.b / alpha, alpha);
        }).ToArray());
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllBytes(path, icon.EncodeToPNG());
        AssetDatabase.ImportAsset(path);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.mipmapEnabled = true;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static void SetUpPeople()
    {
        CharacterImport.MakePrefab("farmer", "Farmer", 1.02f, new Material[0]);
        CharacterImport.Setup("Assets/Models/Characters/thief.fbx");
    }

    // ================================================================ missions
    private static void SetUpMissions()
    {
        int number = 0;
        Set(++number, "Farm", "Old farm", "Easy Pickings", "Grab a cherry pie while Jo isn't looking.", 0, 20, 1, 0, 2, 0, false, "Pie", 1);
        Set(++number, "LemonadeLane", "Maple Lane", "Sour Business", "Two kids, one lemonade stand, zero mercy.", 0, 25, 1, 0, 4, 0, false, "Lemonade", 1, "Cookies", 1);
        Set(++number, "Campsite", "Lake camp", "Camp Snatch", "Swipe the marshmallows, then slip away over the lake.", 0, 30, 1, 0, 4, 0, false, "Marshmallows", 2);
        Set(++number, "Treehouse", "The Treehouse Club", "No Grown-Ups", "Secret club, secret password, not so secret cookies.", 0, 32, 1, 0, 4, 0, false, "Cookies", 2);
        Set(++number, "PetrolStation", "Petrol station", "Fill and Run", "Crisps and a soda. Mind the camera.", 0, 35, 1, 1, 4, 0, false, "Crisps", 1, "Soda", 1);
        Set(++number, "Bakery", "Old town bakery", "Sweet Dreams", "Donuts and a pie, fresh from the oven.", 480, 45, 1, 1, 6, 0, false, "Donuts", 1, "Pie", 1);
        Set(++number, "FishingPier", "Old Salt Pier", "Something Fishy", "Take the catch of the day before the cats do.", 0, 48, 1, 1, 5, 0, false, "Fish", 2);
        Set(++number, "School", "Crumbly School", "Lunch Money", "The canteen is open. So is the back door.", 420, 50, 2, 1, 8, 0, false, "Cupcake", 2, "Banana", 1);
        Set(++number, "Laundromat", "Bubbles Laundromat", "Clean Getaway", "Somebody hides sweets in the dryers.", 420, 52, 1, 1, 6, 1, false, "Candy", 2, "Sneakers", 1);
        Set(++number, "Fair", "Town fair", "Fair Game", "Win some prizes the easy way. Watch your pockets!", 420, 50, 2, 1, 10, 1, false, "Teddy", 1, "Donuts", 1);
        Set(++number, "GardenCentre", "Green Thumb Garden Centre", "Low Hanging Fruit", "Glasshouses, ponds and very expensive pineapples.", 420, 56, 2, 1, 8, 0, false, "Pineapple", 2, "Honey", 1);
        Set(++number, "Beach", "Sunny beach", "Cold Hard Cones", "Ice cream first, then the lifeguards' speedboat.", 420, 60, 2, 1, 9, 1, false, "IceCream", 2, "Soda", 1);
        Set(++number, "Library", "City Library", "Quiet Please", "Shhh. They hear everything in here.", 420, 62, 2, 2, 6, 0, false, "Cookies", 2, "Headphones", 1);
        Set(++number, "PizzaPlace", "Piazza Mozzarella", "Slice of Life", "Thirty minutes or it's free. It's always free.", 420, 66, 2, 2, 9, 1, false, "Pizza", 2, "Soda", 1);
        Set(++number, "Diner", "Route 9 Diner", "Burger Burglar", "Two burgers to go. Very much to go.", 420, 70, 2, 2, 7, 0, false, "Burger", 2, "Soda", 1);
        Set(++number, "SwimmingPool", "Splash Lagoon", "Deep End", "No running by the pool. No stealing either.", 420, 72, 2, 1, 9, 0, false, "IceCream", 2, "Pretzel", 1);
        Set(++number, "BowlingAlley", "Lucky Pins Lanes", "Strike Three", "Ten pins, two guards, one trophy case.", 420, 76, 2, 2, 8, 1, false, "Trophy", 1, "HotDog", 2);
        Set(++number, "Cinema", "Starlight cinema", "Now Showing: Theft", "It's dark in there. Bring popcorn. Lots of it.", 420, 80, 2, 2, 9, 1, false, "Popcorn", 3);
        Set(++number, "ToyShop", "Tick Tock Toys", "Child's Play", "Three storeys of toys squeezed into one.", 420, 82, 2, 2, 8, 1, false, "ToyRobot", 2, "Teddy", 1);
        Set(++number, "ConstructionSite", "Tower Nine Site", "Hard Hat Job", "The builders left their lunch. Big mistake.", 480, 84, 3, 3, 0, 0, true, "Taco", 2, "Radio", 1, "Donuts", 1);
        Set(++number, "Zoo", "Pocket Zoo", "Monkey Business", "The monkeys are watching. They want a cut.", 480, 88, 3, 2, 10, 1, true, "Banana", 3, "Pretzel", 2);
        Set(++number, "SkiLodge", "Mount Marshmallow", "Slippery Slope", "Steal the snacks, then take the fast way down.", 480, 90, 3, 1, 8, 0, true, "Marshmallows", 2, "Pretzel", 2);
        Set(++number, "Warehouse", "Big Box Depot", "Night Shift", "Dark, guarded and full of boxes. Find the bag first.", 480, 90, 3, 2, 0, 0, true, "Radio", 2, "Console", 2, "Sneakers", 1);
        Set(++number, "SushiStreet", "Lantern Street", "Raw Deal", "A night market in the rain. Follow the lanterns.", 480, 95, 3, 2, 10, 1, true, "Sushi", 2, "Noodles", 2);
        Set(++number, "WesternTown", "Dusty Gulch", "Sundown Snatch", "This town ain't big enough for all these tacos.", 480, 98, 3, 2, 8, 1, true, "Taco", 3, "Lemonade", 1);
        Set(++number, "Lighthouse", "Foghorn Point", "Lights Out", "The beam goes round. So should you.", 480, 100, 3, 1, 0, 0, true, "Fish", 2, "Cheese", 2, "Honey", 1);
        Set(++number, "FreightYard", "Freight yard", "The Snack Express", "Empty the wagons, then leave with the train.", 480, 105, 3, 2, 0, 0, true, "Cereal", 2, "Candy", 2, "Sneakers", 2);
        Set(++number, "ArcadeHall", "Pixel Palace", "Insert Coin", "Neon, noise and a prize counter that never pays.", 480, 108, 3, 2, 9, 2, true, "ToyRobot", 2, "Console", 2);
        Set(++number, "Castle", "Castle Crumpet", "Storm the Larder", "A royal feast, a moat, and guards who take it seriously.", 480, 112, 4, 2, 8, 0, true, "Pie", 2, "Cheese", 2, "Pretzel", 1);
        Set(++number, "Office", "Snack OS office", "Office Party", "Everybody has gone home. Their laptops haven't.", 420, 120, 3, 2, 3, 0, true, "Laptop", 4);
        Set(++number, "Aquarium", "Deep Blue Aquarium", "Tank Heist", "Glass tunnels, slow sharks, fast guards.", 480, 124, 3, 2, 9, 1, true, "Sushi", 2, "Teddy", 2);
        Set(++number, "FilmStudio", "Bigshot Studios", "Lights, Camera, Theft", "Every set is fake. The catering is real.", 480, 130, 4, 3, 6, 0, true, "Trophy", 1, "Donuts", 2, "Popcorn", 2);
        Set(++number, "Supermarket", "Supermarket", "The Big Heist", "Fill the bag and get out before closing time.", 480, 150, 4, 3, 10, 2, true, "Cereal", 2, "Can", 3, "ChocolateBar", 3);
        Set(++number, "Theatre", "Grand Velvet Theatre", "Curtain Call", "Sneak behind the scenes while the show goes on.", 480, 152, 4, 2, 10, 1, true, "Trophy", 1, "ChocolateBar", 3);
        Set(++number, "Stadium", "Big League Stadium", "Home Run", "Fifty thousand seats and every stand sells hot dogs.", 480, 156, 4, 3, 10, 2, true, "HotDog", 3, "Trophy", 1, "Soda", 2);
        Set(++number, "TrainStation", "Grand Central Snacks", "Mind the Gap", "Lost luggage. Lost by you, in a minute.", 480, 160, 4, 2, 10, 2, true, "Headphones", 2, "Pretzel", 2, "Laptop", 1);
        Set(++number, "PoliceStation", "Precinct 12", "Copping a Donut", "Rob the cops. Drive home in their car.", 480, 170, 5, 2, 0, 0, true, "Donuts", 4, "Radio", 1);
        Set(++number, "Museum", "Museum of Snacks", "The Golden Donut", "One donut. Solid gold. Four guards.", 480, 180, 4, 1, 8, 1, true, "GoldenDonut", 1, "Cheese", 2);
        Set(++number, "HauntedHouse", "Grimsby House", "Trick, No Treat", "Nobody lives here. So who's guarding the candy?", 480, 184, 4, 0, 0, 0, true, "Candy", 3, "Pumpkin", 2);
        Set(++number, "Bazaar", "Sandstone Bazaar", "Forty and One Thieves", "Rooftops, rugs and a very fast way out.", 480, 188, 4, 3, 10, 2, true, "Pineapple", 2, "Honey", 2, "Teddy", 1);
        Set(++number, "Airport", "Snackport International", "Nothing to Declare", "Through security, past the gate, onto the runway.", 480, 192, 5, 3, 10, 1, true, "Headphones", 2, "Laptop", 2, "Pretzel", 1);
        Set(++number, "PirateShip", "Skull Cove", "Yo Ho Ho-ld Up", "Steal from pirates. What could go wrong?", 480, 200, 5, 1, 0, 0, true, "Pineapple", 2, "Trophy", 1, "Fish", 2);
        Set(++number, "Mansion", "Crumb Manor", "Uninvited Guest", "A garden party. You're not on the list, but the cake is.", 480, 210, 5, 2, 10, 1, true, "Cake", 2, "Cheese", 2, "IceCream", 1);
        Set(++number, "CruiseShip", "MS Buffet", "All You Can Take", "The midnight buffet on a ship in the middle of the sea.", 480, 220, 5, 3, 10, 1, true, "Cake", 2, "Sushi", 2, "Cupcake", 1);
        Set(++number, "ArcticBase", "Station Zero", "Cold Case", "Forty below. The noodles are the only warm thing here.", 480, 235, 5, 2, 0, 0, true, "Noodles", 3, "IceCream", 2);
        Set(++number, "Factory", "Yum Candy Factory", "The Last Bite", "The biggest score of all. Leave in style.", 540, 300, 5, 4, 0, 0, true, "Candy", 5, "ChocolateBar", 3, "Marshmallows", 2);
        Set(++number, "JungleTemple", "Temple of Bananas", "Curse of the Golden Banana", "One golden banana. One hundred angry statues.", 480, 260, 5, 0, 0, 0, true, "GoldenBanana", 1, "Banana", 3);
        Set(++number, "VolcanoLair", "Doctor Crunch's Volcano", "Lava Cake", "A villain, a volcano and a doomsday dessert.", 540, 285, 6, 4, 0, 0, true, "Cake", 2, "Laptop", 2, "Console", 1);
        Set(++number, "SpaceCentre", "Snack Space Centre", "Countdown", "T minus eight minutes. Bring astronaut food.", 540, 320, 6, 4, 0, 0, true, "Laptop", 2, "ToyRobot", 2, "Noodles", 2);
        Set(++number, "MoonBase", "Moon Base Brie", "One Giant Bite", "It really is made of cheese. Take it home.", 600, 500, 6, 3, 0, 0, true, "MoonCheese", 3, "ToyRobot", 1, "Cookies", 2);
        Set(++number, "Junkyard", "Rusty's Scrapyard", "One Man's Trash", "The guard dog is asleep. Keep it that way.", 480, 330, 5, 3, 0, 0, true, "Radio", 2, "HotDog", 2, "Console", 1);
        Set(++number, "Vineyard", "Chateau Crumbeau", "Grapes of Wrath", "Steal the harvest from under the count's long nose.", 480, 340, 5, 1, 8, 0, true, "Grapes", 3, "Cheese", 2);
        Set(++number, "Circus", "Circus Fantastico", "Three Ring Robbery", "The clowns are off duty. The strongman isn't.", 480, 350, 5, 2, 10, 2, true, "CottonCandy", 3, "Popcorn", 2);
        Set(++number, "Hospital", "Saint Biscuit Hospital", "Visiting Hours", "The jelly is the best thing on the menu. Take all of it.", 480, 360, 5, 3, 8, 0, true, "Jelly", 4, "Banana", 2);
        Set(++number, "SubwayStation", "Crumb Street Station", "Underground Economy", "The last train leaves with you on it.", 480, 370, 5, 3, 10, 2, true, "Pretzel", 2, "Headphones", 2, "Baguette", 2);
        Set(++number, "TvStation", "Channel 9 Studios", "Prime Time Crime", "Live on air: the news, the weather and you.", 480, 380, 6, 4, 5, 0, true, "Trophy", 1, "Laptop", 2, "Donuts", 3);
        Set(++number, "GrandHotel", "The Grand Crumpet", "Room Service", "Dress nicely, smile at the porter, empty the kitchen.", 480, 400, 6, 3, 10, 1, true, "Caviar", 2, "Lobster", 2, "Cake", 1);
        Set(++number, "OilRig", "Deep Fry Platform", "Crude Behaviour", "The sea is rough, the crew is rougher, lunch is fried.", 540, 420, 6, 3, 0, 0, true, "Burger", 3, "Lobster", 2, "Can", 2);
        Set(++number, "Submarine", "The Yellow Pickle", "Silent But Hungry", "No windows, no exits, no noise. Follow the pipes.", 540, 450, 6, 2, 0, 0, true, "Noodles", 2, "Caviar", 2, "Can", 3);
        Set(++number, "CheeseCave", "Vault of the Big Cheese", "The Biggest Cheese", "Deep under the mountain waits the king of all snacks.", 600, 750, 7, 3, 0, 0, true, "GoldenCheese", 1, "Cheese", 4, "Grapes", 2);
        Set(++number, "ChristmasMarket", "Jingle Square", "The Naughty List", "Santa is watching. So are his very large elves.", 480, 460, 5, 3, 10, 2, true, "Gingerbread", 4, "ToyRobot", 2);
        Set(++number, "RaceTrack", "Full Throttle Speedway", "Pit Stop", "Everybody is watching the race. Nobody is watching lunch.", 480, 470, 6, 4, 8, 1, true, "Trophy", 1, "HotDog", 3, "Headphones", 2);
        Set(++number, "CanalCity", "Little Venezia", "Canal Plus", "Narrow bridges, dark alleys and very good ice cream.", 480, 480, 6, 2, 10, 2, true, "IceCream", 3, "Pizza", 2, "Cheese", 1);
        Set(++number, "HotSprings", "Steaming Lotus Baths", "In Hot Water", "Steam hides you. It also hides them.", 480, 490, 6, 3, 8, 0, true, "Sushi", 3, "Noodles", 2, "Eggs", 2);
        Set(++number, "DinoPark", "Prehistoric Park", "Egg Hunt", "What could possibly go wrong? Take the eggs and find out.", 540, 520, 6, 3, 6, 0, true, "DinoEgg", 2, "Burger", 2, "Can", 2);
        Set(++number, "Pyramid", "Tomb of King Tut-Tut", "Under Wraps", "The mummy has been saving these snacks for 4000 years.", 540, 540, 7, 0, 0, 0, true, "GoldenDonut", 1, "Honey", 3, "Pie", 2);
        Set(++number, "WizardSchool", "Crumbledore Academy", "Spelling Mistake", "Lights out at nine. The portraits tell on you.", 540, 560, 6, 3, 4, 0, true, "Potion", 3, "Candy", 3, "Cake", 1);
        Set(++number, "Airship", "The Flying Dumpling", "Mile High Snack Club", "Dinner is served at three thousand metres.", 540, 580, 7, 4, 6, 0, true, "Caviar", 2, "Cupcake", 3, "Laptop", 1);
        Set(++number, "Atlantis", "The Sunken City", "Deep Dish", "A whole city at the bottom of the sea, and it has a buffet.", 600, 620, 7, 3, 4, 0, true, "Lobster", 2, "Fish", 3, "Trophy", 1);
        Set(++number, "GiantsKitchen", "The Giant's Kitchen", "Crumbs", "You are as big as a mouse. The cookie is as big as you.", 660, 1000, 7, 2, 0, 0, true, "GoldenCookie", 1, "Cheese", 3, "Cookies", 4);
        AssetDatabase.SaveAssets();
    }

    private static void Set(int number, string scene, string place, string title, string text, float time, int reward, int guards, int workers, int customers, int shoplifters, bool bag, params object[] loot)
    {
        string path = "Assets/Missions/Mission" + number + ".asset";
        var mission = AssetDatabase.LoadAssetAtPath<Mission>(path);
        if (mission == null)
        {
            mission = ScriptableObject.CreateInstance<Mission>();
            AssetDatabase.CreateAsset(mission, path);
        }
        mission.Scene = scene; mission.Place = place; mission.Title = title; mission.Description = text; mission.TimeLimit = time; mission.Reward = reward;
        mission.Guards = guards; mission.Workers = workers; mission.Customers = customers; mission.Shoplifters = shoplifters; mission.HasBag = bag;
        mission.Objectives = Enumerable.Range(0, loot.Length / 2).Select(i => new Mission.Objective { Item = I((string)loot[i * 2]), Amount = (int)loot[i * 2 + 1] }).ToArray();
        EditorUtility.SetDirty(mission);
    }

    // ================================================================ scenes
    /// <summary>Takes the player, UI and managers out of the old scene once. After that the prefab is yours to edit.</summary>
    private static void SetUpSystems()
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(SystemsPath) != null)
        {
            GameObject prefab = PrefabUtility.LoadPrefabContents(SystemsPath);
            var game = new SerializedObject(prefab.GetComponentInChildren<GameManager>());
            SerializedProperty list = game.FindProperty("missions");
            // Only jobs whose place has been built.
            Mission[] ready = Enumerable.Range(0, All.Length).Where(i => File.Exists(Folder + "/" + All[i] + ".unity")).Select(i => AssetDatabase.LoadAssetAtPath<Mission>("Assets/Missions/Mission" + (i + 1) + ".asset")).ToArray();
            list.arraySize = ready.Length;
            for (int i = 0; i < ready.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = ready[i];
            game.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(prefab, SystemsPath);
            PrefabUtility.UnloadPrefabContents(prefab);
            return;
        }
        Scene old = EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        var root = new GameObject("GameSystems");
        string[] wanted = { "UI", "Player", "Global Volume", "EventSystem", "AlertSystem", "NPCGenerator", "GameManager" };
        foreach (GameObject part in old.GetRootGameObjects())
            if (wanted.Contains(part.name)) part.transform.SetParent(root.transform, true);
        root.transform.Find("Player").SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        PrefabUtility.SaveAsPrefabAsset(root, SystemsPath);
        // The old scene itself is not saved, so it stays as it was.
    }

    private static PlaceKit Begin(string scene, float playerX, float playerZ, float playerTurn)
    {
        LoadItems();
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var systems = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(SystemsPath));
        systems.transform.Find("Player").SetPositionAndRotation(new Vector3(playerX, 0.05f, playerZ), Quaternion.Euler(0f, playerTurn, 0f));
        PrefabUtility.RecordPrefabInstancePropertyModifications(systems.transform.Find("Player"));
        var kit = new PlaceKit(scene)
        {
            SolidMaterial = StoreDressing.World("World", 0f, 0f),
            GlassMaterial = Glass()
        };
        return kit;
    }

    private static void End(PlaceKit kit, string scene, Getaway getaway, Transform checkout, Transform exit, BagPickup bag, params Area[] areas)
    {
        var place = kit.Root.gameObject.AddComponent<Location>();
        place.Areas = areas;
        place.Checkout = checkout;
        place.Exit = exit;
        place.Getaway = getaway;
        place.Bag = bag;
        if (scene == "Farm")
        {
            place.GuardPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/GameObjects/Farmer.prefab").GetComponent<NPC>();
            place.GuardName = "farmer";
        }
        kit.Prize(scene, bag);
        Directory.CreateDirectory(Folder);
        AssetDatabase.Refresh();
        kit.Finish(Folder);
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), Folder + "/" + scene + ".unity");
    }

    private static Material Glass()
    {
        const string path = "Assets/Models/Props/Glass.mat";
        var glass = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (glass != null) { NoGlare(glass); return glass; }
        glass = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        glass.SetFloat("_Surface", 1f);
        glass.SetFloat("_Blend", 0f);
        glass.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        glass.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        glass.SetFloat("_ZWrite", 0f);
        glass.SetOverrideTag("RenderType", "Transparent");
        glass.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        glass.renderQueue = (int)RenderQueue.Transparent;
        glass.SetColor("_BaseColor", new Color(0.72f, 0.88f, 0.90f, 0.16f));
        glass.SetFloat("_Smoothness", 0.92f);
        NoGlare(glass);
        AssetDatabase.CreateAsset(glass, path);
        return glass;
    }

    /// <summary>Without this every flat pane shows its own little sun.</summary>
    private static void NoGlare(Material glass)
    {
        glass.SetFloat("_SpecularHighlights", 0f);
        glass.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
        EditorUtility.SetDirty(glass);
    }

    private static void Sky(string scene, float pitch, float yaw, Color sun, float power, Color above, Color around, Color below, Color top, Color middle, float stars, Color fog, float fogFrom, float fogTo)
    {
        var light = new GameObject("Sun").AddComponent<Light>();
        light.type = LightType.Directional;
        light.transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
        light.color = sun;
        light.intensity = power;
        light.shadows = LightShadows.Soft;
        light.shadowStrength = 0.75f;
        RenderSettings.sun = light;

        string path = Folder + "/" + scene + " Sky.mat";
        Directory.CreateDirectory(Folder);
        Shader shader = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Graphics/SkyGradient.shader");
        var sky = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (sky == null)
        {
            sky = new Material(shader);
            AssetDatabase.CreateAsset(sky, path);
        }
        sky.shader = shader;
        sky.SetColor("_Top", top);
        sky.SetColor("_Middle", middle);
        sky.SetColor("_Horizon", fog);
        sky.SetColor("_Sun", sun);
        sky.SetFloat("_Stars", stars);
        EditorUtility.SetDirty(sky);
        RenderSettings.skybox = sky;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = above;
        RenderSettings.ambientEquatorColor = around;
        RenderSettings.ambientGroundColor = below;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = fog;
        RenderSettings.fogStartDistance = fogFrom;
        RenderSettings.fogEndDistance = fogTo;
    }

    private static Color C(float r, float g, float b) => new Color(r, g, b);

    private static void Hills(PlaceKit k, string color, float distance)
    {
        for (int i = 0; i < 9; i++)
        {
            float a = i * 0.698f + 0.3f;
            k.Hill(Mathf.Sin(a) * distance, Mathf.Cos(a) * distance, 34f + i % 3 * 9f, 9f + i * 5 % 7 * 1.6f, i % 2 == 0 ? color : "leaf_dark");
        }
    }

    // ---------------------------------------------------------------- 1. the farm
    public static void Farm()
    {
        PlaceKit k = Begin("Farm", -1f, -14.5f, 0f);
        Sky("Farm", 42f, 35f, C(1f, 0.93f, 0.78f), 1.5f, C(0.58f, 0.66f, 0.74f), C(0.56f, 0.55f, 0.48f), C(0.36f, 0.34f, 0.24f), C(0.20f, 0.52f, 0.80f), C(0.50f, 0.76f, 0.90f), 0f, C(0.86f, 0.92f, 0.90f), 45f, 150f);
        k.Ground(-120f, -120f, 120f, 120f, "grass");
        k.Bounds(-34f, -26f, 32f, 38f);
        k.Road(-120f, 120f, -21f);
        k.Ground(-2.6f, -17.6f, 1.6f, 2f, "soil", 0.015f);
        k.Ground(-7f, 2f, 26f, 23f, "soil", 0.015f);
        k.Ground(-29f, -7f, -9f, 19f, "soil", 0.015f);
        Hills(k, "grass", 112f);

        // Barn, open towards the yard, with a small door round the back
        k.Wall(10f, 4f, 24f, 4f, 4.2f, "red", "wood", false, PlaceKit.Window(5.5f, 8.5f, 1.5f, 2.8f));
        k.Wall(24f, 4f, 24f, 20f, 4.2f, "red", "wood", false, PlaceKit.Door(11.5f, 13f, 2.4f));
        k.Wall(24f, 20f, 10f, 20f, 4.2f, "red", "wood", false, PlaceKit.Window(5.5f, 8.5f, 1.5f, 2.8f));
        k.Wall(10f, 20f, 10f, 4f, 4.2f, "red", "wood", false, PlaceKit.Door(5.5f, 10.5f, 3.5f));
        k.Gable(10f, 4f, 24f, 20f, 4.3f, 3.6f, "red_dark", "red");
        k.Ground(10.1f, 4.1f, 23.9f, 19.9f, "straw", 0.02f);
        foreach (float x in new[] { 14f, 20f }) k.Box(new Vector3(x, 2.1f, 12f), new Vector3(0.25f, 4.2f, 0.25f), "wood_dark", null, true);
        k.Box(new Vector3(17f, 4.25f, 12f), new Vector3(13.8f, 0.25f, 0.25f), "wood_dark");
        k.Lamp(17f, 3.9f, 12f, 14f, 13f, C(1f, 0.85f, 0.6f), false);
        k.Table("table_plain", 14.5f, 6f, 0f, true, I("Honey"), I("Eggs"));
        k.Table("table_farm", 19.5f, 17.5f, 180f, true, I("Eggs"), I("Honey"), I("Pumpkin"));
        foreach (Vector3 h in new[] { new Vector3(21.5f, 0f, 6.2f), new Vector3(21.5f, 0.55f, 6.2f), new Vector3(20.2f, 0f, 6.4f), new Vector3(12f, 0f, 18.6f), new Vector3(13.3f, 0f, 18.7f), new Vector3(12.6f, 0.55f, 18.6f), new Vector3(17f, 0f, 12.8f), new Vector3(18.1f, 0f, 12.6f), new Vector3(17.5f, 0.55f, 12.7f) })
            k.Put("hay", h.x, h.z, h.x * 47f % 14f, h.y);
        k.Put("crate", 22.9f, 18.6f); k.Put("crate", 22.9f, 17.7f, 8f); k.Put("crate", 22.9f, 18.2f, 20f, 0.8f); k.Put("barrel_red", 11f, 5.2f);
        k.Hide(23f, 8.6f, 1.6f, 1.8f, false);

        // A stall for the horse in the corner of the barn
        foreach (float x in new[] { 14.7f, 17.2f }) for (int i = 0; i < 3; i++) k.Box(new Vector3(x, 0.35f + i * 0.42f, 18.2f), new Vector3(0.07f, 0.30f, 3.2f), "wood", null, true);
        foreach (float x in new[] { 14.7f, 17.2f }) k.Box(new Vector3(x, 0.85f, 16.6f), new Vector3(0.16f, 1.7f, 0.16f), "wood_dark", null, true);
        k.Put("horse", 15.95f, 18.2f, 0f);

        // Animals: a meadow with cows and sheep, a muddy pen with pigs, and a house for the chickens
        k.Fence(12.5f, -4f, 12.5f, -8.2f); k.Fence(12.5f, -10.6f, 12.5f, -15f); k.Fence(12.5f, -4f, 18.4f, -4f); k.Fence(18.4f, -4f, 30.8f, -4f); k.Fence(12.5f, -15f, 30.8f, -15f);
        k.Put("cow", 17.2f, -6.8f, 200f); k.Put("cow", 23.6f, -12.4f, 70f); k.Put("cow", 28.2f, -6.6f, 300f);
        k.Put("sheep", 24f, -6.6f, 30f); k.Put("sheep", 17.4f, -12.8f, 140f); k.Put("sheep_black", 21.6f, -8.8f, 250f);
        k.Put("trough", 22.6f, -4.7f, 0f);
        k.Ground(18.6f, -3.8f, 25f, 2.6f, "brown", 0.018f); k.Disc(21.2f, -0.6f, 1.7f, 1.3f, "soil", 0.022f, 0.08f);
        k.Fence(18.4f, -4f, 18.4f, 2.8f); k.Fence(18.4f, 2.8f, 25.2f, 2.8f); k.Fence(25.2f, 2.8f, 25.2f, -4f);
        k.Put("pig", 20.4f, 0.8f, 110f); k.Put("pig", 23.4f, -1.4f, 250f); k.Put("pig", 21.4f, -2.4f, 20f); k.Put("trough", 21.8f, 2.1f, 0f);
        k.Put("coop", -4.4f, 20.6f, 0f); k.Put("well", 1.9f, 19.7f, 25f);
        k.Put("windmill_tower", -7.7f, -4.4f, 0f, 0f, false); k.Collider(new Vector3(-7.7f, 1.5f, -4.4f), new Vector3(2.3f, 3f, 2.3f), Quaternion.identity);
        k.Spin("windmill_wheel", -7.7f, 7.42f, -5.0f, 38f, Vector3.forward);

        // Jo's stall in the yard
        k.Put("tent_red", 0f, 7f, 0f, 0f, false);
        foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) k.Collider(new Vector3(x * 1.45f, 1.2f, 7f + z * 1.45f), new Vector3(0.12f, 2.4f, 0.12f), Quaternion.identity);
        k.Table("table_farm", 0f, 7.6f, 180f, true, I("Pie"));
        k.Table("table_plain", -4.2f, 9.4f, 215f, true, I("Pumpkin"), I("Pie"));
        k.Table("table_plain", 4.0f, 9.8f, 145f, true, I("Eggs"), I("Honey"));
        k.Put("sign_farm", 3.6f, -15.5f, 165f);
        k.Put("mailbox", -3.4f, -16.8f, 180f);
        k.Put("crate", 2.4f, 5.6f, 12f); k.Put("crate", 6.5f, 8.4f, 40f); k.Put("barrel_blue", -2.6f, 5.4f);

        // House
        k.Wall(-6f, 26f, 4f, 26f, 3.4f, "cream", "wall", false, PlaceKit.Window(1.2f, 3.2f, 1f, 2.4f), PlaceKit.Window(6.8f, 8.8f, 1f, 2.4f));
        k.Wall(4f, 26f, 4f, 34f, 3.4f, "cream", "wall", false, PlaceKit.Window(3f, 5f, 1f, 2.4f));
        k.Wall(4f, 34f, -6f, 34f, 3.4f, "cream", "wall", false);
        k.Wall(-6f, 34f, -6f, 26f, 3.4f, "cream", "wall", false, PlaceKit.Window(3f, 5f, 1f, 2.4f));
        k.Gable(-6f, 26f, 4f, 34f, 3.5f, 2.6f, "teal", "cream");
        k.Box(new Vector3(-1f, 1.1f, 25.82f), new Vector3(1.1f, 2.2f, 0.12f), "leaf_dark");
        k.Box(new Vector3(-0.6f, 1.1f, 25.74f), new Vector3(0.08f, 0.08f, 0.08f), "gold");
        k.Box(new Vector3(-1f, 0.1f, 25.2f), new Vector3(2.4f, 0.2f, 1.2f), "wood", null, true);
        foreach (float x in new[] { -4.6f, 2.6f }) k.Put("flowers", x, 25.2f, 0f, 0f, false);

        // Maize with paths cut through it
        foreach (float left in new[] { -28f, -18f })
            foreach (float bottom in new[] { -6f, 7f })
            {
                for (float x = left + 1f; x < left + 8f; x += 2f)
                    for (float z = bottom + 0.75f; z < bottom + 11f; z += 1.5f)
                        k.Put("corn", x, z, (x * 13f + z * 7f) % 2f < 1f ? 0f : 180f, 0f, false);
                k.Hide(left + 4f, bottom + 5.4f, 8f, 11f, true);
            }
        k.Put("scarecrow", -19f, 6f, 120f);
        k.Put("sign_corn", -8.6f, 2.4f, 110f);

        k.Put("tractor", 7f, 17f, 205f);
        k.Put("silo", 28f, 8f);
        k.Put("hay_round", -5.8f, 13.5f, 30f); k.Put("hay_round", 7.8f, 3.0f, 100f); k.Put("hay_round", 5.4f, 20.6f, 60f); k.Put("hay_round", -7f, 17f, 0f);
        for (int i = 0; i < 7; i++) k.Put("chicken", 1f + Mathf.Sin(i * 2.4f) * 6f, 13.5f + Mathf.Cos(i * 2.4f) * 3.4f, i * 77f, 0f, false);
        k.Bush(-6.6f, 1.2f, 20f); k.Bush(5.8f, -1.5f, 80f); k.Bush(-4.4f, -8f, 10f); k.Bush(4.6f, -9f, 60f); k.Bush(8.2f, 22f, 0f); k.Bush(27f, 17f, 90f);
        foreach (Vector2 g in new[] { new Vector2(-7f, -11f), new Vector2(8f, -5f), new Vector2(12f, -1f), new Vector2(15f, -12f), new Vector2(28f, -1f), new Vector2(-12f, -12f) }) { k.Put("grass_tall", g.x, g.y, 0f, 0f, false, 1.4f); k.Hide(g.x, g.y, 2.4f, 1.8f, false); }
        k.Fence(-33f, -16.6f, -3f, -16.6f); k.Fence(2f, -16.6f, 8f, -16.6f); k.Fence(11f, -16.6f, 32f, -16.6f);
        k.Fence(-33f, -16.6f, -33f, 37f); k.Fence(31f, -16.6f, 31f, 37f);

        foreach (Vector3 t in new[] { new Vector3(-9f, 22f, 1.1f), new Vector3(-14f, 28f, 1.3f), new Vector3(9f, 29f, 1.2f), new Vector3(18f, 27f, 1f), new Vector3(27f, 26f, 1.25f), new Vector3(-26f, 26f, 1.1f), new Vector3(20f, -9f, 1.1f), new Vector3(27f, -11f, 1.3f), new Vector3(-22f, -12f, 1.2f), new Vector3(-30f, -13f, 1f), new Vector3(10f, -11f, 0.9f) }) k.Tree("tree", t.x, t.y, t.z);
        for (int i = 0; i < 24; i++) k.Tree(i % 3 == 0 ? "tree" : "pine", Mathf.Sin(i * 0.262f) * (48f + i % 4 * 6f), 5f + Mathf.Cos(i * 0.262f) * (52f + i % 5 * 5f), 1.1f + i % 3 * 0.2f);

        k.Water(-31f, 24f, -20f, 34f); k.Disc(-25.5f, 29f, 6.6f, 6.2f, "leaf_dark", 0.02f, 0.06f);
        k.Put("log_seat", -17.6f, 25.6f, 60f); k.Put("canoe", -19.2f, 31f, 15f); k.Put("campfire", 26f, 23f, 0f, 0f, false);
        k.Put("bench", -3.6f, 24.2f, 0f); k.Put("hay_round", 28.6f, 2.6f, 20f); k.Put("crate", 9f, 5.2f, 15f); k.Put("barrel_red", 9.2f, 18.8f);
        k.Wild(11, 60, -32f, -16f, 30f, 36f, "flowers", "grass_tall", "flowers"); k.Wild(12, 50, -60f, -60f, 60f, -26f, "grass_tall", "bush");
        k.Lawn(-46f, -44f, 44f, 48f); k.Sky(new Rect(-40f, -30f, 80f, 80f), false, false, Weather.EKind.Breezy, Weather.EKind.Sunny, Weather.EKind.Rain, Weather.EKind.Fog, Weather.EKind.Snow);
        Getaway bike = k.Vehicle("bicycle", 5.5f, -18.4f, 90f, new Vector3(0f, 1.75f, -0.75f), "Ride off", "Pedal off on the bike by the road.");
        End(k, "Farm", bike, k.Point("Checkout", 0f, 5.8f, 0f), k.Point("Exit", 22f, -20f, 0f), null, k.Area(0f, 9f, 16f, 18f), k.Area(17f, 12f, 12f, 14f), k.Area(0f, -7f, 12f, 12f));
    }

    // ---------------------------------------------------------------- 2. the petrol station
    public static void PetrolStation()
    {
        PlaceKit k = Begin("PetrolStation", 13f, -16f, -35f);
        Sky("PetrolStation", 30f, -40f, C(1f, 0.86f, 0.68f), 1.35f, C(0.54f, 0.60f, 0.72f), C(0.55f, 0.52f, 0.50f), C(0.34f, 0.32f, 0.30f), C(0.30f, 0.50f, 0.74f), C(0.72f, 0.76f, 0.80f), 0f, C(0.97f, 0.84f, 0.68f), 45f, 150f);
        k.Ground(-120f, -120f, 120f, 120f, "grass");
        k.Bounds(-24f, -28f, 24f, 24f);
        k.Road(-120f, 120f, -23.5f, 8f);
        k.Ground(-22f, -19.5f, 20f, 20f, "grey", 0.01f);
        k.Tiles(-10.6f, -1.6f, 7.6f, 0f, 1f, "tile_a", "tile_b", 0.03f);
        Hills(k, "grass", 112f);

        // An L-shaped shop: glass front, stock room at the back, and a door to the alley
        k.Wall(-10f, 0f, 7f, 0f, 4.4f, "cream", "wall", true, PlaceKit.Window(0.6f, 7f), PlaceKit.Door(8f, 10.2f, 2.7f), PlaceKit.Window(11.2f, 16.4f));
        k.Wall(7f, 0f, 7f, 10f, 4.4f, "cream", "wall", true, PlaceKit.Window(0.6f, 4.6f));
        k.Wall(7f, 10f, -2f, 10f, 4.4f, "cream", "wall", true, PlaceKit.Door(5.6f, 7f, 2.4f));
        k.Wall(-2f, 10f, -2f, 17f, 4.4f, "cream", "wall", true);
        k.Wall(-2f, 17f, -10f, 17f, 4.4f, "cream", "wall", true, PlaceKit.Door(3.4f, 4.8f, 2.4f));
        k.Wall(-10f, 17f, -10f, 0f, 4.4f, "cream", "wall", true, PlaceKit.Window(2f, 5f, 1.6f, 2.8f), PlaceKit.Window(12f, 16f));
        k.Tiles(-9.9f, 0.1f, 6.9f, 9.9f, 1f, "tile_a", "white"); k.Tiles(-9.9f, 9.9f, -2.1f, 16.9f, 1f, "tile_b", "tile_a");
        k.Slab(-9.9f, 0.1f, 6.9f, 9.9f, 3.45f, 0.1f, "wall"); k.Slab(-9.9f, 9.9f, -2.1f, 16.9f, 3.45f, 0.1f, "wall");
        k.Slab(-9.9f, 0.1f, 6.9f, 9.9f, 4.1f, 0.15f, "charcoal"); k.Slab(-9.9f, 9.9f, -2.1f, 16.9f, 4.1f, 0.15f, "charcoal");
        k.Put("sign_mart", -1f, -0.13f, 180f, 3.62f, false);
        foreach (Vector2 l in new[] { new Vector2(-7f, 3f), new Vector2(-1.5f, 3f), new Vector2(4f, 3f), new Vector2(-7f, 7.4f), new Vector2(-1.5f, 7.4f), new Vector2(4f, 7.4f), new Vector2(-6f, 13.4f) }) k.Lamp(l.x, 3.42f, l.y, 5f, 9f, C(1f, 0.95f, 0.85f));

        Item[] snacks = { I("Crisps"), I("ChocolateBar"), I("Soda"), I("Can") };
        k.LowShelf(-7.4f, 3.4f, 90f, snacks); k.LowShelf(-7.4f, 6.6f, 90f, snacks);
        k.LowShelf(-4.4f, 3.4f, 90f, snacks); k.LowShelf(-4.4f, 6.6f, 90f, snacks);
        k.LowShelf(-1.2f, 5.6f, 68f, snacks);
        k.LowShelf(-5.6f, 12.6f, 0f, I("Soda"), I("Can"));
        k.Put("desk", 4.6f, 5.4f, 90f); k.Put("stock_bags", 6.6f, 6f, 90f, 1.6f, false, 0.6f);
        k.Put("fridge_soda", 5.2f, 9.4f, 180f); k.Put("fridge_milk", -1.0f + 0.2f, 9.4f, 180f); k.Put("fridge", -9.4f, 8.6f, 90f);
        k.Put("fridge_ice", -9.4f, 13f, 90f); k.Fort(-3.8f, 15.2f, 0f);
        k.Put("crate", -9.3f, 16.2f); k.Put("crate", -9.2f, 15.2f, 10f); k.Put("baskets", 0.6f, 0.7f); k.Put("display", 1.7f, 2.6f, 200f);
        k.Put("board_cup", 6.86f, 7.6f, -90f, 2.4f, false, 0.7f); k.Put("board_popcorn", -9.86f, 8.4f, 90f, 3f, false, 0.4f); k.Put("poster_camera", -2.12f, 13.5f, -90f, -0.4f, false, 0.9f);
        k.Camera(-9.75f, 3.15f, 0.5f, 45f);

        // Forecourt
        k.Put("canopy", -2f, -10f, 0f, 0f, false);
        foreach (float x in new[] { -5.2f, 1.2f }) { k.Collider(new Vector3(x, 2.3f, -10f), new Vector3(0.44f, 4.6f, 0.44f), Quaternion.identity); k.Box(new Vector3(x, 0.08f, -10f), new Vector3(3.4f, 0.16f, 1.3f), "tile_a", null, true); }
        k.Put("pump", -4.2f, -10f, 0f, 0.16f); k.Put("pump", -6.2f, -10f, 0f, 0.16f); k.Put("pump", 0.2f, -10f, 0f, 0.16f); k.Put("pump", 2.2f, -10f, 0f, 0.16f);
        foreach (float x in new[] { -5.4f, 1.4f }) k.Lamp(x, 4.9f, -10f, 5f, 9f, C(1f, 0.95f, 0.85f), false);
        k.Put("car_red", -5f, -7.8f, 90f); k.Put("car_cream", 1.6f, -12.2f, -90f); k.Put("car_navy", -16f, -3f, 180f); k.Put("van", -19f, -3f, 0f);
        k.Put("price_sign", 17f, -17f, 180f);
        k.Put("ice_chest", -8.4f, -0.75f, 180f); k.Put("vending", -5.6f, -0.7f, 180f); k.Put("bench", 4.4f, -0.8f, 180f); k.Put("bin", 6.2f, -0.7f); k.Put("streetlamp", 9.5f, -2f, -90f); k.Put("streetlamp", -13f, -14f, 90f);

        // The alley behind
        k.Put("dumpster", 3.6f, 11.4f, 180f); k.Put("tyres", 6.4f, 12.4f); k.Put("tyres", 7.3f, 12.9f); k.Put("crate", 0.2f, 13f, 25f); k.Put("crate", 1.0f, 13.6f, 0f); k.Put("barrel_blue", 5.6f, 13.2f); k.Put("barrel_red", 8f, 11f);
        k.Hide(1.4f, 11.3f, 1.6f, 1.6f, false);
        k.Fence(-20f, 19.6f, 19f, 19.6f); k.Fence(-22f, -14f, -22f, 19f); k.Fence(20f, -14f, 20f, 19f);
        void Planted(float x, float z, float turn) { k.Put("planter", x, z, turn, 0.01f, false); k.Bush(x, z, turn, 1.05f); }
        Planted(9.2f, 2.6f, 90f); Planted(-12.4f, 6f, 90f); Planted(-12.4f, 12f, 90f); Planted(8.6f, -9f, 0f); Planted(-11.5f, -8f, 90f); Planted(-4.6f, 18.3f, 0f); Planted(18.4f, -10.5f, 90f);

        // The car wash: you can sneak right through it, between the brushes
        const float wx = 14.6f, w0 = 6.4f, w1 = 16.4f;
        k.Wall(wx - 2.5f, w0, wx - 2.5f, w1, 3.6f, "cream", "tile_a", false, PlaceKit.Window(2.6f, 7.4f, 1.3f, 2.6f)); k.Wall(wx + 2.5f, w1, wx + 2.5f, w0, 3.6f, "cream", "tile_a", false);
        k.Slab(wx - 2.7f, w0 - 0.2f, wx + 2.7f, w1 + 0.2f, 3.6f, 0.24f, "red"); k.Ground(wx - 2.4f, w0 - 3.4f, wx + 2.4f, w1 + 2.4f, "steel", 0.016f); k.Put("wash_sign", wx, w0 - 0.22f, 180f, 3.66f, false);
        foreach (int s in new[] { -1, 1 })
        {
            foreach (float z in new[] { 8.6f, 13.4f }) { k.Spin("wash_brush", wx + s * 1.86f, 0.02f, z, s * 150f, Vector3.up); k.Collider(new Vector3(wx + s * 1.95f, 1.3f, z), new Vector3(0.8f, 2.6f, 0.8f), Quaternion.identity); }
            k.Box(new Vector3(wx + s * 1.1f, 0.05f, (w0 + w1) / 2f), new Vector3(0.12f, 0.1f, w1 - w0), "mustard"); k.Box(new Vector3(wx + s * 2.62f, 1.8f, w0 - 0.1f), new Vector3(0.34f, 3.6f, 0.3f), "teal", null, true);
            k.Disc(wx + s * 0.7f, 5.2f + s * 0.9f, 0.9f, 0.6f, "shirt_blue", 0.024f, 0.2f);
        }
        k.Hide(wx, 11f, 3.6f, 2.6f, true); k.Lamp(wx, 3.3f, 9f, 5f, 8f, C(0.85f, 0.95f, 1f)); k.Lamp(wx, 3.3f, 14f, 5f, 8f, C(0.85f, 0.95f, 1f));
        for (int i = 0; i < 7; i++) k.Disc(wx - 1.6f + i * 1.7f % 3.2f, 6.8f + i * 1.35f, 0.24f + i % 3 * 0.10f, 0.22f + i % 2 * 0.09f, "white", 0.028f, 0.1f);

        // Paint and wear on the forecourt: parking bays, arrows, drains and old oil
        for (int i = 0; i < 6; i++) k.Ground(-21.2f + i * 2.9f - 0.05f, -5.6f, -21.2f + i * 2.9f + 0.05f, -0.6f, "white", 0.018f);
        foreach (float x in new[] { -9.4f, 5.6f }) { k.Ground(x - 0.12f, -13.2f, x + 0.12f, -10.6f, "white", 0.018f); k.Face("white", new Vector3(x - 0.5f, 0.018f, -10.7f), new Vector3(x, 0.018f, -9.6f), new Vector3(x + 0.5f, 0.018f, -10.7f)); }
        foreach (Vector3 o in new[] { new Vector3(-4.9f, 0.5f, -8.3f), new Vector3(1.9f, 0.4f, -8.4f), new Vector3(-13.6f, 0.6f, -3.4f), new Vector3(9.8f, 0.45f, -13.6f), new Vector3(4.4f, 0.35f, 13.4f) }) k.Disc(o.x, o.z, o.y, o.y * 0.7f, "charcoal", 0.02f, 0.2f);
        for (int i = 0; i < 8; i++) k.Ground(-7.9f + i * 1.6f, -14.9f, -7.0f + i * 1.6f, -14.75f, "mustard", 0.018f);
        k.Put("air_pump", 10.6f, -12.4f, 165f); k.Put("tyres", 11.8f, -12.6f); foreach (float x in new[] { -21f, -15.4f }) k.Put("con_cone", x, -6.6f, 20f, 0f, false);
        foreach (Vector3 t in new[] { new Vector3(-17f, 9f, 1.1f), new Vector3(-16f, 16f, 1.3f), new Vector3(9.6f, 16.8f, 1f) }) k.Tree("tree", t.x, t.y, t.z);
        for (int i = 0; i < 22; i++) k.Tree(i % 2 == 0 ? "tree" : "pine", Mathf.Sin(i * 0.2f - 2.1f) * (38f + i % 4 * 6f), 2f + Mathf.Cos(i * 0.2f - 2.1f) * (36f + i % 5 * 5f), 1.1f + i % 3 * 0.2f);

        k.Put("picnic", -17.4f, 12.6f, 20f); k.Put("beach_umbrella", -17.4f, 12.6f, 0f, 0f, false); k.Put("car_teal", -10f, -16.6f, 80f); k.Put("moving_boxes", 6.2f, 15.6f, 30f); k.Put("board_pizza", 7.14f, 7f, 90f, 2.6f, false, 0.6f);
        k.Put("copier", 3.2f, 1.2f, 180f); k.Put("water_cooler", -9.5f, 6.4f, 90f); k.Put("stool", 5.6f, 3.6f);
        k.Wild(21, 45, -40f, -45f, 40f, -28f, "grass_tall", "flowers", "bush"); k.Wild(22, 25, -36f, 20f, 36f, 34f, "flowers", "bush", "grass_tall");
        k.Lawn(-44f, -48f, 44f, 42f); k.Sky(new Rect(-30f, -34f, 60f, 64f), false, false, Weather.EKind.Cloudy, Weather.EKind.Rain, Weather.EKind.Sunny, Weather.EKind.Breezy, Weather.EKind.Storm);
        Getaway moped = k.Vehicle("scooter", 12.5f, -5f, 180f, new Vector3(0f, 1.6f, -0.35f), "Ride off", "Jump on the pizza moped outside.", 20f);
        End(k, "PetrolStation", moped, k.Point("Checkout", 3.4f, 5.4f, 90f), k.Point("Exit", -14f, -18f, 0f), null, k.Area(-1.5f, 5f, 15f, 8f), k.Area(-6f, 13.5f, 6.5f, 5.5f), k.Area(-2f, -6f, 24f, 12f));
    }

    // ---------------------------------------------------------------- 3. the town fair, at dusk
    public static void Fair()
    {
        PlaceKit k = Begin("Fair", 0f, -20f, 0f);
        Sky("Fair", 9f, 60f, C(1f, 0.55f, 0.35f), 0.7f, C(0.30f, 0.30f, 0.48f), C(0.42f, 0.32f, 0.38f), C(0.22f, 0.20f, 0.20f), C(0.05f, 0.13f, 0.27f), C(0.34f, 0.36f, 0.46f), 0.5f, C(0.98f, 0.58f, 0.32f), 40f, 150f);
        k.Ground(-120f, -120f, 120f, 120f, "grass");
        k.Bounds(-33f, -24f, 27f, 30f);
        k.Ground(-2.2f, -40f, 2.2f, -8f, "soil", 0.012f);
        for (int i = 0; i < 24; i++)
        {
            float a = i * Mathf.PI / 12f, b = (i + 1) * Mathf.PI / 12f;
            k.Face("soil", new Vector3(0f, 0.015f, 2f), new Vector3(Mathf.Sin(a) * 11.2f, 0.015f, 2f + Mathf.Cos(a) * 11.2f), new Vector3(Mathf.Sin(b) * 11.2f, 0.015f, 2f + Mathf.Cos(b) * 11.2f));
        }
        Hills(k, "leaf_dark", 112f);

        // Stalls in a ring, all facing the middle
        string[] tents = { "red", "teal", "mustard", "navy" }, signs = { "prizes", "treats", "toys", "treats", "prizes", "toys", "treats", "prizes" };
        Item[][] goods = { new[] { I("Teddy") }, new[] { I("Donuts") }, new[] { I("Teddy"), I("Radio") }, new[] { I("Pie"), I("Donuts") }, new[] { I("Teddy"), I("Console") }, new[] { I("Radio"), I("Teddy") }, new[] { I("Donuts"), I("Soda") }, new[] { I("Crisps"), I("Teddy") } };
        for (int i = 0; i < 8; i++)
        {
            float a = -142f + i * 40.5f;
            Vector3 way = Quaternion.Euler(0f, a, 0f) * Vector3.forward, c = new Vector3(0f, 0f, 2f) + way * 13f, side = Vector3.Cross(Vector3.up, way);
            k.Put("tent_" + tents[i % 4], c.x, c.z, a + 180f, 0f, false);
            foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) { Vector3 p = c + way * z * 1.45f + side * x * 1.45f; k.Collider(p + Vector3.up * 1.2f, new Vector3(0.12f, 2.4f, 0.12f), Quaternion.Euler(0f, a, 0f)); }
            Vector3 f = c - way * 1.1f, r = c + way * 0.9f, s = c - way * 1.62f;
            k.Table("stall_counter", f.x, f.z, a + 180f, false, goods[i]);
            k.Table("table_plain", r.x, r.z, a + 180f, true, goods[i]);
            k.Put("sign_" + signs[i], s.x, s.z, a + 180f, 2.72f, false, 0.8f);
            k.Lamp(c.x, 2.9f, c.z, 5f, 7f, C(1f, 0.78f, 0.48f), false);
            Vector3 back = c + way * 4.2f + side * 1.6f;
            if (i % 2 == 0) k.Bush(back.x, back.z, a); else { k.Put("crate", back.x, back.z, a); k.Put("crate", back.x + side.x * 0.9f, back.z + side.z * 0.9f, a + 12f); k.Put("crate", back.x + side.x * 0.4f, back.z + side.z * 0.4f, a + 5f, 0.8f); }
        }

        // The middle: food, benches and lights
        k.Put("food_truck", 0.5f, 4f, 180f);
        k.Lamp(0f, 3f, 1.4f, 6f, 9f, C(1f, 0.82f, 0.55f), false);
        k.Put("picnic", -5f, 0.4f, 30f); k.Put("picnic", 5f, -0.6f, -25f); k.Put("picnic", -3f, -4.4f, 80f);
        k.Put("clothes_rack", 5.6f, 6f, 0f, 0f, false); k.Hide(5.6f, 6f, 1.5f, 1.5f, false);
        k.Put("clothes_rack", -6.2f, 6.4f, 40f, 0f, false); k.Hide(-6.2f, 6.4f, 1.5f, 1.5f, false);
        k.Put("balloons", -1.6f, -8.4f, 0f, 0f, false); k.Put("balloons", 2.6f, -7.6f, 0f, 0f, false); k.Put("balloons", 7.6f, 2.6f, 0f, 0f, false);
        for (int i = 0; i < 6; i++) { float a = i * 60f + 20f; Vector3 p = new Vector3(0f, 0f, 2f) + Quaternion.Euler(0f, a, 0f) * Vector3.forward * 7.2f; k.Put(i % 2 == 0 ? "lights_string" : "bunting", p.x, p.z, a + 90f, 0f, false); }
        k.Lamp(-5f, 4f, -2f, 7f, 12f, C(1f, 0.8f, 0.5f), false); k.Lamp(6f, 4f, -3f, 7f, 12f, C(1f, 0.8f, 0.5f), false);

        // Rides either side of the way in
        k.Spin("carousel", 19.2f, 0f, -9.6f, 16f, Vector3.up); foreach (float a in new[] { 0f, 30f, 60f }) k.Collider(new Vector3(19.2f, 1.2f, -9.6f), new Vector3(6.4f, 2.4f, 6.4f), Quaternion.Euler(0f, a, 0f));
        k.Lamp(19.2f, 3f, -9.6f, 8f, 11f, C(1f, 0.78f, 0.45f), false);
        k.Put("helter_skelter", -18.6f, -9.4f, 0f, 0f, false); foreach (float a in new[] { 0f, 45f }) k.Collider(new Vector3(-18.6f, 1.5f, -9.4f), new Vector3(3.2f, 3f, 3.2f), Quaternion.Euler(0f, a, 0f));
        k.Lamp(-18.6f, 3f, -12.4f, 8f, 11f, C(1f, 0.70f, 0.42f), false);
        k.Row("rope_post", 13.6f, -13.4f, 0f, 2, 1.94f, 0f); k.Put("hoop_stand", 5.4f, -14.6f, 200f); k.NoGrass(15.4f, -13.4f, 23f, -5.8f); k.NoGrass(-21f, -12f, -16.2f, -7f); k.Put("cooler", -9.4f, -12.2f, 160f);

        k.Put("ferris", 3f, 27f, 90f); k.Lamp(3f, 5f, 23f, 12f, 16f, C(1f, 0.6f, 0.4f), false);
        for (int i = 0; i < 4; i++) k.Put("portaloo", 22f, 5f + i * 1.5f, -90f);
        k.Bush(20.8f, 11.8f, 90f); k.Put("bin", 18f, 3f); k.Put("bin", -3.2f, -11f);
        k.Put("sign_fair", 3.4f, -17f, 180f); k.Put("streetlamp", -3.2f, -17f, 180f); k.Lamp(-3.2f, 5.5f, -15.8f, 8f, 12f, C(1f, 0.85f, 0.6f), false);
        k.Put("van", 17f, 21f, 200f); k.Fort(12f, 19.5f, 20f); k.Fort(-14f, 17.5f, 200f);

        // Fence with a gap in the north-west corner, towards the woods
        k.Fence(-25f, -19f, -3f, -19f, "barrier", 2.3f); k.Fence(4.6f, -19f, 25f, -19f, "barrier", 2.3f); k.Fence(25f, -19f, 25f, 24f, "barrier", 2.3f); k.Fence(-25f, -19f, -25f, 13f, "barrier", 2.3f); k.Fence(-25f, 19f, -25f, 24f, "barrier", 2.3f); k.Fence(-25f, 24f, -3f, 24f, "barrier", 2.3f); k.Fence(9f, 24f, 25f, 24f, "barrier", 2.3f);
        k.Bush(-22f, 10f, 80f); k.Bush(-21.5f, 21f, 20f); k.Bush(-20f, -14f, 0f); k.Bush(20f, -14f, 30f); k.Bush(-21f, -3f, 90f);
        foreach (Vector2 g in new[] { new Vector2(-23f, 15f), new Vector2(-20.5f, 17.5f) }) { k.Put("grass_tall", g.x, g.y, 0f, 0f, false, 1.4f); k.Hide(g.x, g.y, 2.4f, 1.8f, false); }
        k.Put("streetlamp", -26.4f, 12.2f, 60f); k.Lamp(-26f, 5f, 14f, 9f, 11f, C(0.75f, 1f, 0.75f), false);
        for (int i = 0; i < 16; i++) k.Tree(i % 3 == 0 ? "tree" : "pine", -31f - i * 7 % 5 * 3.4f, 4f + i * 1.7f, 1.1f + i % 3 * 0.25f);
        for (int i = 0; i < 22; i++) k.Tree(i % 3 == 0 ? "tree" : "pine", Mathf.Sin(i * 0.2f) * (38f + i % 4 * 6f), 2f + Mathf.Cos(i * 0.2f) * (42f + i % 5 * 5f), 1.1f + i % 3 * 0.2f);

        k.Put("popcorn_machine", -7.4f, -1.4f, 60f); k.Put("popcorn_machine", 7.8f, 0.6f, -80f); k.Put("giant_donut", -2.6f, 19.6f, 180f, 0f, true, 0.8f); k.Put("arcade", 9.6f, 12.4f, 220f); k.Put("arcade", 10.6f, 11.6f, 220f); k.Put("jukebox", -9.4f, 11.6f, 140f);
        k.Put("log_seat", -21f, 13.4f, 40f); k.Row("rope_post", 0.4f, 22f, 0f, 3, 1.94f, 0f);
        k.Wild(31, 50, -32f, -24f, 27f, 30f, "flowers", "grass_tall"); k.Wild(32, 30, -60f, -50f, 60f, -26f, "bush", "grass_tall");
        k.Lawn(-46f, -44f, 42f, 46f); k.Sky(new Rect(-40f, -30f, 74f, 70f), true, false, Weather.EKind.Sunny, Weather.EKind.Breezy, Weather.EKind.Rain, Weather.EKind.Fog);
        var gap = k.Point("Getaway", -28.5f, 16f, 0f);
        gap.localScale = new Vector3(5f, 1f, 8f);
        var run = gap.gameObject.AddComponent<Getaway>();
        run.OnFoot = true;
        run.Hint = "Run for the woods through the gap in the far left fence.";
        End(k, "Fair", run, k.Point("Checkout", 0f, 1.8f, 0f), k.Point("Exit", 0.6f, -22f, 0f), null, k.Area(0f, 2f, 17f, 17f), k.Area(0f, 2f, 36f, 34f));
    }

    // ---------------------------------------------------------------- 4. the warehouse, at night
    public static void Warehouse()
    {
        PlaceKit k = Begin("Warehouse", -27f, -21f, 50f);
        Sky("Warehouse", 38f, 140f, C(0.60f, 0.70f, 1f), 0.62f, C(0.27f, 0.31f, 0.46f), C(0.27f, 0.29f, 0.40f), C(0.18f, 0.18f, 0.23f), C(0.02f, 0.03f, 0.09f), C(0.05f, 0.08f, 0.18f), 1f, C(0.11f, 0.15f, 0.27f), 30f, 120f);
        k.Ground(-120f, -120f, 120f, 120f, "leaf_dark");
        k.Bounds(-34f, -30f, 34f, 38f);
        k.Road(-120f, 120f, -26f, 7f);
        k.Ground(-33f, -22.5f, 33f, 37f, "charcoal", 0.01f);
        Color warm = C(1f, 0.82f, 0.55f), cold = C(0.75f, 0.88f, 1f);

        // Main hall, a loading bay that sticks out in front, and a wing at the back
        const float h = 7f;
        k.Wall(-18f, 0f, -6f, 0f, h, "steel", "grey", false, PlaceKit.Window(2f, 10f, 4.4f, 5.8f));
        k.Wall(-6f, 0f, -6f, -6f, h, "steel", "grey", false, PlaceKit.Door(1.6f, 2.8f, 2.4f));
        k.Wall(-6f, -6f, 6f, -6f, h, "steel", "grey", false, PlaceKit.Door(1.4f, 5f, 3.6f));
        k.Wall(6f, -6f, 6f, 0f, h, "steel", "grey", false);
        k.Wall(6f, 0f, 18f, 0f, h, "steel", "grey", false, PlaceKit.Window(2f, 10f, 4.4f, 5.8f));
        k.Wall(18f, 0f, 18f, 22f, h, "steel", "grey", false, PlaceKit.Door(8f, 9.4f, 2.4f), PlaceKit.Window(15.5f, 20f, 1.1f, 2.6f));
        k.Wall(18f, 22f, 8f, 22f, h, "steel", "grey", false, PlaceKit.Window(3f, 8f, 1.1f, 2.6f));
        k.Wall(8f, 22f, 8f, 30f, h, "steel", "grey", false);
        k.Wall(8f, 30f, -18f, 30f, h, "steel", "grey", false, PlaceKit.Window(4f, 22f, 4.4f, 5.8f));
        k.Wall(-18f, 30f, -18f, 0f, h, "steel", "grey", false, PlaceKit.Door(5f, 6.4f, 2.4f), PlaceKit.Window(12f, 26f, 4.4f, 5.8f));
        k.Tiles(-17.9f, 0.05f, 17.9f, 21.9f, 4f, "tile_b", "grey"); k.Tiles(-17.9f, 21.9f, 7.9f, 29.9f, 4f, "grey", "tile_b"); k.Tiles(-5.9f, -5.9f, 5.9f, 0.05f, 4f, "grey", "tile_b");
        k.Slab(-18f, 0f, 18f, 22f, 6.7f, 0.2f, "navy_dark"); k.Slab(-18f, 22f, 8f, 30f, 6.7f, 0.2f, "navy_dark"); k.Slab(-6f, -6f, 6f, 0f, 6.7f, 0.2f, "navy_dark");
        for (float x = -13.5f; x < 18f; x += 4.5f) k.Box(new Vector3(x, 6.5f, 11f), new Vector3(0.2f, 0.35f, 21.8f), "navy");
        k.Put("roller_door", 3.2f, -6.14f, 180f, 0f, false, 0.9f);
        k.Put("sign_depot", 0f, -6.14f, 180f, 5.6f, false);

        // Painted lanes, aisle numbers and more to creep behind
        foreach (float x in new[] { -16.9f, -7.6f, 1.9f }) k.Ground(x - 0.06f, 1.2f, x + 0.06f, 12.4f, "mustard", 0.034f);
        k.Ground(-16.9f, 12.4f, 8.4f, 12.52f, "mustard", 0.034f); k.Ground(-5.4f, -5.4f, -5.28f, 0f, "mustard", 0.034f); k.Ground(5.28f, -5.4f, 5.4f, 0f, "mustard", 0.034f);
        for (int i = 0; i < 9; i++) k.Ground(-4f + i * 0.95f, -5.7f, -3.5f + i * 0.95f, -5.2f, i % 2 == 0 ? "mustard" : "ink", 0.036f);
        for (int i = 0; i < 5; i++) k.Put("aisle_sign_" + (i + 1), new[] { -12.3f, -7.6f, -3.1f, 1.4f, 6.2f }[i], 2.6f, 180f, 3.6f, false);
        k.Put("stock_crates", 17.2f, 2f, -90f); k.Put("stock_cartons", -17.2f, 13.6f, 90f); k.Put("con_cone", 2.6f, 6f, 0f, 0f, false); k.Put("con_cone", -1.2f, 2.6f, 0f, 0f, false); k.Put("lockers", -15.4f, 0.6f, 180f); k.Put("trolley", 11.2f, 12.6f, 70f); k.Put("moving_boxes", 16.4f, 8.6f, 30f);

        // Office with windows onto the floor
        k.Wall(9f, 22f, 9f, 14f, 3.2f, "teal", "wall", false, PlaceKit.Window(0.8f, 4f, 1f, 2.4f), PlaceKit.Door(5.4f, 6.8f, 2.4f));
        k.Wall(9f, 14f, 18f, 14f, 3.2f, "teal", "wall", false, PlaceKit.Window(1f, 7.6f, 1f, 2.4f));
        k.Tiles(9.1f, 14.1f, 17.9f, 21.9f, 1f, "tile_a", "white", 0.03f);
        k.Slab(9f, 14f, 18f, 22f, 3.2f, 0.12f, "wall");
        k.Put("desk", 14.6f, 18.4f, 0f); k.Put("desk", 11.5f, 21.3f, 180f); k.Put("vending", 17.4f, 15f, -90f); k.Put("plant", 17.2f, 21.2f); k.Put("board_wanted", 17.84f, 17.4f + 0.2f, -90f, 2.35f, false, 0.4f);
        k.Lamp(13.5f, 3.15f, 18f, 7f, 10f, C(1f, 0.93f, 0.8f));
        BagPickup bag = k.Bag(14.6f, 1.0f, 18.4f);

        Item[] loot = { I("Radio"), I("Console"), I("Sneakers"), I("Teddy") };
        foreach (float x in new[] { -14.6f, -10f, -5.2f }) foreach (float z in new[] { 4.6f, 7.45f, 10.3f }) k.Rack(x, z, 90f, loot);
        foreach (float x in new[] { -1f, 3.8f }) foreach (float z in new[] { 8f, 10.85f }) k.Rack(x, z, 90f, loot);
        foreach (float z in new[] { 17f, 21f, 25f }) foreach (float x in new[] { -13.4f, -10.55f }) k.Rack(x, z, 0f, loot);
        k.Rack(-4.4f, 18f, 35f, loot); k.Rack(1.4f, 17.2f, -30f, loot); k.Rack(-3f, 26.6f, 0f, loot); k.Rack(4f, 26.6f, 0f, loot);
        k.Fort(10f, 3.2f, 180f); k.Fort(-1.2f, 22.4f, 45f); k.Fort(-16f, 27.6f, -90f); k.Fort(4.2f, -3.2f, 90f);
        k.Put("pallet_boxes", 14.6f, 3f, 10f); k.Put("pallet_boxes", 14.8f, 6f, 80f); k.Put("pallet_boxes", 6.6f, 5f, 20f); k.Put("pallet_boxes", 7.2f, 17f, 0f); k.Put("pallet_boxes", -7.2f, 14f, 30f); k.Put("crate", 12f, 7f, 20f); k.Put("crate", 12.9f, 7.4f, 5f); k.Put("crate", 12.4f, 7.2f, 14f, 0.8f); k.Put("barrel_blue", 17f, 11.4f); k.Put("barrel_red", 17.1f, 12.2f); k.Put("barrel_blue", 16.3f, 11.9f);
        k.Put("forklift", 1.2f, 3.6f, 215f); k.Put("forklift", 6.2f, 22.4f, 20f);
        // Pools of light with dark in between
        foreach (Vector3 l in new[] { new Vector3(-12.3f, 6f, 8f), new Vector3(1.4f, 6f, 5f), new Vector3(11f, 6f, 6f), new Vector3(-8f, 6f, 19f), new Vector3(3f, 6f, 23f), new Vector3(0f, 6f, -3f) }) k.Lamp(l.x, l.y, l.z, 24f, 14f, warm);
        k.Camera(-17.7f, 4.3f, 0.5f, 45f); k.Camera(17.7f, 4.3f, 0.5f, -45f); k.Camera(7.7f, 4.3f, 29.5f, 225f);

        // Yard
        k.Put("container_orange", -24f, -11f, 0f); k.Put("container_teal", -13f, -14.5f, 28f); k.Put("container_orange", 14f, -10f, 90f); k.Put("container_teal", 24f, 2f, 90f); k.Put("container_orange", 24f, 2f, 90f, 2.62f); k.Put("container_teal", -26f, 8f, 90f); k.Put("container_orange", 25f, 14f, 60f);
        k.Put("pallet_boxes", -9f, -5f, 10f); k.Put("pallet_boxes", -20f, -5f, 60f); k.Put("crate", -8f, -9f, 30f); k.Put("crate", 9f, -8f, 10f); k.Put("crate", 9.6f, -9f, 0f); k.Put("dumpster", -20.4f, 3f, 90f); k.Put("dumpster", 20.4f, 18f, -90f); k.Put("tyres", 10f, -4.6f); k.Put("tyres", 11f, -4.4f);
        k.Hide(-20.6f, 5.2f, 1.6f, 1.6f, false); k.Hide(20.6f, 15.8f, 1.6f, 1.6f, false); k.Fort(-15f, -4.6f, 0f);
        foreach (Vector3 p in new[] { new Vector3(-30f, -18f, 45f), new Vector3(8f, -16f, 0f), new Vector3(-22f, 16f, 90f), new Vector3(22f, 9f, -90f), new Vector3(28f, -14f, -60f) })
        {
            k.Put("streetlamp", p.x, p.y, p.z);
            Vector3 lamp = new Vector3(p.x, 0f, p.y) + Quaternion.Euler(0f, p.z, 0f) * Vector3.forward * 1.4f;
            k.Lamp(lamp.x, 6f, lamp.z, 22f, 14f, cold, false);
        }
        k.Fence(-33f, -22f, -5f, -22f, "barrier", 2.3f); k.Fence(5f, -22f, 33f, -22f, "barrier", 2.3f); k.Fence(-33f, -22f, -33f, 37f, "barrier", 2.3f); k.Fence(33f, -22f, 33f, 37f, "barrier", 2.3f); k.Fence(-33f, 37f, 33f, 37f, "barrier", 2.3f);
        k.Bush(-30f, -8f, 90f); k.Bush(-30.5f, 2f, 80f); k.Bush(-12f, 33f, 0f); k.Bush(3f, 34f, 20f); k.Bush(14f, 27f, 40f); k.Bush(30f, 24f, 90f); k.Bush(-24f, 24f, 60f);
        for (int i = 0; i < 26; i++) k.Tree("pine", Mathf.Sin(i * 0.242f) * (46f + i % 4 * 5f), 6f + Mathf.Cos(i * 0.242f) * (46f + i % 5 * 5f), 1.2f + i % 3 * 0.25f);

        k.Put("conveyor", -3f, 13.6f, 0f); k.Put("conveyor", 1f, 13.6f, 0f); k.Put("conveyor", 5f, 13.6f, 0f); k.Put("moving_boxes", -3.6f, 13.6f, 0f, 0.94f, false, 0.6f); k.Put("moving_boxes", 4.6f, 13.6f, 90f, 0.94f, false, 0.6f);
        k.Put("office_desk", 13.2f, 14.75f, 0f); k.Put("office_chair", 13.2f, 15.75f, 180f); k.Put("water_cooler", 9.4f, 19.6f, 90f); k.Put("copier", 17.4f, 19f, -90f); k.Put("pipes", 13f, -0.6f, 180f, 1f, false); k.Put("pipes", 9f, -0.6f, 180f, 1f, false);
        k.Lawn(-52f, -48f, 52f, 54f, 0.2f, "leaf_dark", "leaf"); k.Sky(new Rect(-40f, -36f, 80f, 80f), true, false, Weather.EKind.Rain, Weather.EKind.Storm, Weather.EKind.Fog, Weather.EKind.Cloudy, Weather.EKind.Snow);
        Getaway van = k.Vehicle("van", 0f, -18.5f, 180f, new Vector3(0f, 3.1f, -6.2f), "Steal the van", "Steal the delivery van in the yard.", 24f);
        End(k, "Warehouse", van, k.Point("Checkout", 0f, -9f, 0f), k.Point("Exit", -2f, -24f, 0f), bag, k.Area(0f, 11f, 34f, 20f), k.Area(-5f, 26f, 24f, 7f), k.Area(0f, -10f, 44f, 14f));
    }

    // ---------------------------------------------------------------- 5. the supermarket
    public static void Supermarket()
    {
        PlaceKit k = Begin("Supermarket", 5f, -22f, -10f);
        Sky("Supermarket", 50f, 30f, C(1f, 0.96f, 0.88f), 1.4f, C(0.58f, 0.62f, 0.70f), C(0.56f, 0.54f, 0.50f), C(0.42f, 0.40f, 0.36f), C(0.18f, 0.48f, 0.80f), C(0.48f, 0.74f, 0.92f), 0f, C(0.84f, 0.92f, 0.94f), 60f, 170f);
        k.Ground(-120f, -120f, 120f, 120f, "grass");
        k.Bounds(-36f, -38f, 42f, 46f);
        k.Road(-120f, 120f, -34f, 8f);
        k.Ground(-34f, -30f, 40f, -2.6f, "charcoal", 0.01f);
        k.Tiles(-22f, -2.6f, 32f, 0f, 1.3f, "tile_a", "tile_b", 0.05f); k.Tiles(17f, 0f, 32f, 6f, 1.3f, "tile_a", "tile_b", 0.05f);
        Hills(k, "grass", 120f);

        // Main hall, a garden and clothing wing to the east, and a stock room at the back
        const float h = 6.2f;
        k.Wall(-17f, 0f, 17f, 0f, h, "cream", "wall", true, PlaceKit.Window(1f, 7.4f, 0.5f, 3.4f), PlaceKit.Window(7.8f, 13.6f, 0.5f, 3.4f), PlaceKit.Door(14.6f, 19.4f, 3.1f), PlaceKit.Window(20.4f, 26.2f, 0.5f, 3.4f), PlaceKit.Window(26.6f, 33f, 0.5f, 3.4f));
        k.Wall(17f, 0f, 17f, 6f, h, "cream", "wall", true, PlaceKit.Window(0.8f, 5.2f, 0.5f, 3.4f));
        k.Wall(17f, 6f, 29f, 6f, h, "teal", "wall", true, PlaceKit.Window(0.8f, 11.2f, 0.5f, 3.4f));
        k.Wall(29f, 6f, 29f, 20f, h, "teal", "wall", true, PlaceKit.Window(1f, 6.4f, 0.5f, 3.4f), PlaceKit.Door(7.4f, 9f, 2.5f));
        k.Wall(29f, 20f, 17f, 20f, h, "teal", "wall", true);
        k.Wall(17f, 20f, 17f, 32f, h, "cream", "wall", true, PlaceKit.Window(2f, 10f, 3.6f, 5f));
        k.Wall(17f, 32f, -3f, 32f, h, "cream", "wall", true);
        k.Wall(-3f, 32f, -17f, 32f, h, "wall", "wall", true, PlaceKit.Door(5f, 7.4f, 2.6f));
        k.Wall(-3f, 32f, -3f, 41f, h, "cream", "grey", false);
        k.Wall(-3f, 41f, -17f, 41f, h, "cream", "grey", false, PlaceKit.Door(2f, 5.4f, 3.2f));
        k.Wall(-17f, 41f, -17f, 0f, h, "cream", "wall", true, PlaceKit.Window(14f, 22f, 3.6f, 5f), PlaceKit.Window(26f, 34f, 3.6f, 5f));
        k.Tiles(-16.9f, 0.1f, 16.9f, 31.9f, 2f, "tile_a", "white"); k.Tiles(16.9f, 6.1f, 28.9f, 19.9f, 1.5f, "wood", "straw"); k.Tiles(-16.9f, 31.9f, -3.1f, 40.9f, 3f, "grey", "tile_b");
        k.Slab(-16.9f, 0f, 16.9f, 32f, 5.2f, 0.12f, "wall"); k.Slab(16.9f, 6f, 28.9f, 20f, 5.2f, 0.12f, "wall"); k.Slab(-16.9f, 32f, -3.1f, 41f, 5.2f, 0.12f, "grey");
        k.Slab(-16.9f, 0f, 16.9f, 32f, 5.9f, 0.12f, "charcoal"); k.Slab(16.9f, 6f, 28.9f, 20f, 5.9f, 0.12f, "charcoal"); k.Slab(-16.9f, 32f, -3.1f, 41f, 5.9f, 0.12f, "charcoal");
        k.Put("storefront", 0f, -0.14f, 180f, 4.75f, false); k.Put("awning", 0f, -0.14f, 180f, 3.6f, false);
        foreach (float x in new[] { -13.6f, -6.8f, 0f, 6.8f, 13.6f }) foreach (float z in new[] { 5f, 13f, 21f, 28f }) k.Lamp(x, 5.15f, z, 7f, 10f, C(1f, 0.96f, 0.88f));
        k.Lamp(23f, 5.15f, 10f, 8f, 10f, C(1f, 0.93f, 0.8f)); k.Lamp(23f, 5.15f, 16f, 8f, 10f, C(1f, 0.93f, 0.8f)); k.Lamp(-10f, 5.15f, 36.5f, 9f, 11f, C(1f, 0.85f, 0.65f));

        // Long aisles on the left, short ones across on the right, and an open middle
        Item[] food = { I("Cereal"), I("Can"), I("ChocolateBar"), I("Crisps"), I("Soda"), I("Honey") }, sweets = { I("ChocolateBar"), I("Donuts"), I("Crisps"), I("Cereal") }, fresh = { I("Pie"), I("Eggs"), I("Honey"), I("Can") };
        k.Aisle(-12.6f, 17f, 90f, 16, "red", "yum", "pizza", food, "jars", "bags", "rolls", "crates", "cartons", "bottles");
        k.Aisle(-8.4f, 17f, 90f, 16, "teal", "donut", "camera", food, "crates", "cartons", "bags", "bottles", "jars", "rolls");
        k.Aisle(-4.2f, 17f, 90f, 16, "mustard", "wanted", "chili", food, "bottles", "rolls", "cartons", "jars", "crates", "bags");
        k.Aisle(8.6f, 12.4f, 180f, 11, "navy", "cone", "popcorn", sweets, "bags", "jars", "crates", "rolls");
        k.Aisle(8.6f, 16.8f, 180f, 11, "red", "cup", "banana", sweets, "cartons", "bottles", "bags", "jars");
        k.Aisle(8.6f, 21.2f, 180f, 11, "teal", "camera", "yum", fresh, "rolls", "crates", "bottles", "cartons");
        string[] cold = { "fridge", "fridge_milk", "fridge_ice", "fridge_soda", "fridge_milk", "fridge" };
        for (int i = 0; i < 6; i++) k.Put(cold[i], 15.4f - i * 2.5f, 31.4f, 180f);
        k.LowShelf(4f, 26.6f, 0f, sweets); k.LowShelf(9.6f, 26.6f, 12f, food);
        for (int i = 0; i < 4; i++) k.Put("aisle_sign_" + (i + 1), new[] { -14.8f, -10.5f, -6.3f, -1.8f }[i], 7.4f, 180f, 4.0f, false);
        k.Put("board_popcorn", -16.84f, 8f, 90f, 3.3f, false); k.Put("board_wanted", 16.84f, 24f + 2f, -90f, 3f, false, 0.8f); k.Put("board_donut", -10f + 12f, 31.84f, 180f, 4.1f, false); k.Put("board_cone", 23f, 19.84f, 180f, 3.3f, false);

        k.Put("counter", -10f, 3.8f, 0f); k.Put("desk", 5.6f, 3.6f, 0f);
        k.Put("display", 11f, 4.6f, 160f); k.Put("display_chips", 0.8f, 12.4f, 0f); k.Put("display", 0.4f, 19.6f, 90f);
        for (int i = 0; i < 4; i++) k.Put("trolley", 13f + i * 0.62f, 1.3f, 0f);
        k.Put("baskets", 3.4f, 0.8f); k.Put("plant", -3.2f, 0.8f); k.Put("plant", 16.2f, 9f, 40f); k.Put("plant", 28.2f, 19.2f, 110f);

        // East wing: coats to hide in, and the market corner
        k.Put("clothes_rack", 20f, 9f, 0f, 0f, false); k.Hide(20f, 9f, 1.5f, 1.5f, false); k.Put("clothes_rack", 23.6f, 8.6f, 50f, 0f, false); k.Hide(23.6f, 8.6f, 1.5f, 1.5f, false); k.Put("clothes_rack", 21.8f, 12f, 20f, 0f, false); k.Hide(21.8f, 12f, 1.5f, 1.5f, false);
        k.Put("produce", 20f, 16.4f, 0f); k.Put("produce_red", 24.4f, 16.8f, 20f); k.Put("tent_teal", 26.4f, 11.6f, 0f, 0f, false, 0.9f); k.Table("table_plain", 26.4f, 11.6f, 90f, true, I("Pie"), I("Pumpkin"));

        // Stock room
        Item[] store = { I("Cereal"), I("Can"), I("ChocolateBar"), I("Soda") };
        k.Rack(-14.6f, 36.2f, 90f, store); k.Rack(-14.6f, 39.05f - 0.1f, 90f, store); k.Rack(-6f, 37.4f, 90f, store); k.Fort(-10.6f, 38.6f, 180f); k.Put("pallet_boxes", -4.4f, 33.6f, 0f); k.Put("crate", -16.2f, 33f);
        k.Put("sign_staff", -9.2f, 31.86f, 180f, 3.2f, false);
        BagPickup bag = k.Bag(5.6f, 1.0f, 3.6f);
        k.Camera(-16.7f, 4.4f, 0.6f, 45f); k.Camera(16.7f, 4.4f, 31.4f, 225f); k.Camera(-16.7f, 4.4f, 31.4f, 135f); k.Camera(28.7f, 4.4f, 19.6f, 225f);

        // Car park
        for (int i = 0; i < 12; i++) k.Ground(-30f + i * 3.4f, -14f, -29.88f + i * 3.4f, -8.6f, "cream", 0.02f);
        for (int i = 0; i < 16; i++) k.Ground(-30f + i * 3.4f, -26f, -29.88f + i * 3.4f, -20.6f, "cream", 0.02f);
        for (int i = 0; i < 5; i++) k.Ground(-2f + i * 0.9f, -8f, -1.5f + i * 0.9f, -2.7f, "cream", 0.02f);
        string[] cars = { "car_red", "car_cream", "car_navy", "car_cream", "car_red", "car_navy" };
        float[] spots = { -28.2f, -21.4f, -18f, -11.2f, 26.4f, 19.6f };
        for (int i = 0; i < 6; i++) k.Put(cars[i], spots[i], i % 2 == 0 ? -11.4f : -23.2f, i % 4 < 2 ? 0f : 180f);
        k.Put("van", 33f, -8f, 180f); k.Put("trolley", 8.4f, -9f, 70f); k.Put("trolley", -7f, -17f, 200f);
        k.Put("streetlamp", -14f, -17f, 0f); k.Put("streetlamp", 12f, -17f, 0f); k.Put("streetlamp", 30f, -17f, 0f); k.Put("bench", -8f, -1.2f, 180f); k.Put("bench", 9f, -1.2f, 180f); k.Put("bin", -5.4f, -1.1f); k.Put("vending", 12.6f, -0.7f, 180f);
        k.Put("picnic", 22f, 2.6f, 10f); k.Put("picnic", 27f, 2.2f, -15f); k.Put("dumpster", -19.4f, 36f, 90f); k.Put("dumpster", 19.2f, 26f, 0f); k.Put("pallet_boxes", -1f, 36f, 20f); k.Hide(-19.5f, 38.4f, 1.8f, 1.8f, false);
        k.Bush(-20f, 6f, 90f); k.Bush(-20f, 14f, 85f); k.Bush(-20f, 24f, 95f); k.Bush(31.6f, 12f, 90f); k.Bush(22f, 23f, 0f); k.Bush(5f, 34.4f, 0f); k.Bush(15f, 34.6f, 10f); k.Bush(-14f, -27.4f, 0f); k.Bush(3f, -27.4f, 0f); k.Bush(-24f, -4f, 0f);
        foreach (Vector3 t in new[] { new Vector3(-26f, 8f, 1.2f), new Vector3(-27f, 20f, 1f), new Vector3(-25f, 32f, 1.3f), new Vector3(36f, 8f, 1.1f), new Vector3(35f, 24f, 1.2f), new Vector3(26f, 32f, 1f), new Vector3(8f, 40f, 1.3f), new Vector3(-20f, -28f, 0.9f), new Vector3(9f, -28f, 0.9f), new Vector3(24f, -28f, 0.9f) }) k.Tree("tree", t.x, t.y, t.z);
        for (int i = 0; i < 20; i++) k.Tree(i % 3 == 0 ? "tree" : "pine", Mathf.Sin(i * 0.17f - 1.6f) * (52f + i % 4 * 6f), 10f + Mathf.Cos(i * 0.17f - 1.6f) * (46f + i % 5 * 5f), 1.2f + i % 3 * 0.2f);

        k.Put("popcorn_machine", 12.6f, 9f, 200f); k.Put("arcade", 16.3f, 3.6f, -90f); k.Put("arcade", 16.3f, 2.5f, -90f); k.Put("giant_donut", 1.2f, 9f, 180f, 0f, true, 0.62f); k.Put("umbrella_teal", 22f, 2.6f, 0f, 0f, false); k.Put("beach_umbrella", 27f, 2.2f, 0f, 0f, false);
        k.Put("sofa", 27.8f, 15.6f, -90f); k.Put("wardrobe", 18f, 19.4f, 180f); k.Put("car_taxi", -28f, -6f, 90f); k.Row("topiary", -12f, -1.2f, 0f, 1, 0f, 0f); k.Put("topiary", 16f, -1.2f);
        k.Wild(51, 60, -48f, -46f, 48f, -39f, "flowers", "grass_tall"); k.Wild(52, 30, -34f, 0f, -19f, 44f, "flowers", "grass_tall");
        k.Lawn(-54f, -54f, 58f, 60f); k.Sky(new Rect(-42f, -42f, 90f, 96f), false, false, Weather.EKind.Sunny, Weather.EKind.Cloudy, Weather.EKind.Rain, Weather.EKind.Breezy, Weather.EKind.Snow);
        Getaway car = k.Vehicle("car_teal", 10f, -17.4f, 90f, new Vector3(0f, 2.5f, -5f), "Jump in the car", "Your friend is waiting in the teal car outside.", -4f);
        End(k, "Supermarket", car, k.Point("Checkout", -10f, 5.6f, 180f), k.Point("Exit", -4f, -28f, 0f), bag, k.Area(0f, 16f, 31f, 28f), k.Area(23f, 13f, 10f, 12f), k.Area(-10f, 36.5f, 12f, 7f));
    }

    public static void BuildList()
    {
        EditorBuildSettings.scenes = new[] { "Assets/Scenes/Menu.unity" }.Concat(All.Select(place => Folder + "/" + place + ".unity").Where(File.Exists)).Select(p => new EditorBuildSettingsScene(p, true)).ToArray();
        EditorSceneManager.OpenScene("Assets/Scenes/Menu.unity");
    }
}
