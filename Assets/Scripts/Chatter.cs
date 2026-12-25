using UnityEngine;

/// <summary>Everything people say. {item} and {guard} are filled in by whoever speaks.</summary>
public static class Chatter
{
    public static readonly string[]
        Crouching = { "Why are you crouching?", "Did you lose something down there?", "Is that... sneaking?", "Are your knees OK?" },
        Running = { "Slow down!", "Where's the fire?", "Whoa, no running!" },
        Staring = { "Can I help you?", "Do I have something on my face?", "Stop staring at me.", "Do I know you?" },
        Close = { "Personal space, please.", "Um, a bit close...", "Excuse me?!" },
        Bumped = { "Hey! Watch it!", "Ow! Mind where you're going!", "Rude!" },
        Stealing = { "Did you just pocket that?!", "Hey! You didn't pay for that!", "I saw that!" },
        Lurking = { "Why are you just standing there?", "Are you waiting for someone?" },
        Telling = { "I'm telling the {guard}!", "That's it, I'm getting the {guard}." },
        Told = { "That one over there! Acting really strange!", "Someone's up to no good over there!" },
        GuardTold = { "Leave it to me.", "Is that so? I'll take a look." },
        Calmed = { "Oh. No harm done.", "Fine. Just... be normal.", "OK, OK. Have a nice day." },
        NotAgain = { "You said that last time.", "I don't believe you any more." },
        Panic = { "Eek!", "What's going on?!", "A robber?! Here?!", "I just came for snacks!", "Somebody do something!" },
        AfterPanic = { "Is it over?", "My heart is racing...", "Best shopping trip ever." },
        Taking = { "Ooh, {item}!", "{item}. Don't mind if I do.", "One {item}, please and thank you.", "I shouldn't... but {item}!" },
        Empty = { "They're out of {item}!", "Who took all the {item}?", "I swear there was {item} here." },
        Paying = { "How much?!", "Do you take buttons?", "Keep the change.", "Just this, thanks." },
        Leaving = { "Well, I'm off.", "Now where did I park?", "Bye now!" },
        Alone = { "Hmm hmm hmmm...", "What was I looking for?", "Did I leave the oven on?", "Snacks, snacks, snacks...", "I need a holiday." },
        WorkerAlone = { "Is it five o'clock yet?", "Boxes. Always more boxes.", "They don't pay me enough.", "Somebody keeps emptying this shelf." },
        WorkerUneasy = { "Can I help you with something?", "Are you finding everything OK?", "Customers don't usually do that." },
        GuardAlone = { "All quiet.", "Nobody steals on my watch.", "My feet hurt.", "Could go for a donut right now." },
        GuardShadow = { "I've got my eye on you.", "You look like trouble.", "Something about you smells like stolen snacks.", "Just browsing, are we?" },
        GuardFine = { "Hmm. Move along.", "Fine. But I'll remember that face.", "Must be my imagination." },
        GuardChase = { "STOP! THIEF!", "Get back here!", "You're going to jail!", "Drop the snacks!" },
        GuardLost = { "Where did they go?", "You can't hide forever!", "Come out, come out...", "Lost them. Think!" },
        GuardQuiet = { "Must have been the wind.", "Nothing here.", "Getting too old for this." },
        GuardHeard = { "What was that noise?", "Who's running over there?", "I heard something." },
        GuardAlert = { "On my way!", "I'll check it out." },
        GuardCaught = { "Gotcha!", "End of the line, snack bandit!" },
        Rain = { "Some weather, huh?", "I'm soaked!", "Forgot my umbrella. Again." },
        Storm = { "Did you hear that thunder?!", "This storm is wild!" },
        Snow = { "It's snowing!", "My nose is freezing.", "Perfect snowball weather." },
        Fog = { "Can't see a thing out there.", "This fog gives me the creeps." };

    private static readonly System.Collections.Generic.Dictionary<string, string[]> looks = new System.Collections.Generic.Dictionary<string, string[]>
    {
        { "hat_beanie", new[] { "Red beanie... where have I seen that?", "Nice beanie. Very... burglar." } },
        { "hat_top", new[] { "Good evening, your lordship.", "Fancy hat!" } },
        { "hat_party", new[] { "Happy birthday!", "Whose party is it?" } },
        { "hat_chef", new[] { "Compliments to the chef!", "Do you do takeaway?" } },
        { "hat_hard", new[] { "Is something falling down?!", "Working hard or hardly working?" } },
        { "hat_cowboy", new[] { "Howdy, partner!", "Where's your horse?" } },
        { "hat_crown", new[] { "Your Majesty!", "Is that real gold?" } },
        { "hat_police", new[] { "Evening, officer.", "I didn't do anything!" } },
        { "hat_pirate", new[] { "Arrr!", "Lost your ship?" } },
        { "hat_straw", new[] { "Good harvest this year?", "Lovely hat. Very summery." } },
        { "face_mask", new[] { "Is it carnival already?", "I can't quite see your face..." } },
        { "face_shades", new[] { "It's not even sunny.", "Too cool for us, huh?" } },
        { "face_monocle", new[] { "Quite. Indeed.", "Did you lose the other half?" } },
        { "face_goggles", new[] { "The pool's that way.", "Expecting a flood?" } },
        { "face_star", new[] { "Are you famous?!", "Can I get a selfie?" } },
        { "outfit_gold", new[] { "My eyes!", "Is that pyjama made of gold?" } },
        { "outfit_space", new[] { "One small step...", "Houston, we have a customer." } },
        { "outfit_candy", new[] { "You look delicious.", "Is it Christmas?" } },
        { "outfit_lime", new[] { "I can see you from space.", "Very... green." } },
        { "bag_money", new[] { "Is there money in that?", "That bag has a dollar sign on it." } },
        { "hat_beret", new[] { "Ooh la la.", "Are you a painter?" } },
        { "hat_bunny", new[] { "Aww, those ears!", "Did you lose some eggs?" } },
        { "hat_frog", new[] { "Ribbit yourself.", "Your hat is looking at me." } },
        { "hat_viking", new[] { "Is this a raid?", "Mind the horns!" } },
        { "hat_wizard", new[] { "Do a trick!", "You shall not... shop?" } },
        { "hat_bellhop", new[] { "My bags are over there.", "Room 12, please." } },
        { "hat_diver", new[] { "Can you breathe in there?", "Hello? HELLO?" } },
        { "hat_cheese", new[] { "Now I'm hungry.", "Is that real cheese?" } },
        { "hat_propeller", new[] { "Ready for take-off?", "Does it spin?" } },
        { "hat_chicken", new[] { "There's a chicken on your head.", "Does she lay eggs up there?" } },
        { "hat_santa", new[] { "Santa?!", "I've been good this year!" } },
        { "hat_racer", new[] { "Where did you park?", "No running in here, champ." } },
        { "hat_gondola", new[] { "Sing us a song!", "How much for a ride?" } },
        { "hat_pharaoh", new[] { "Your majesty.", "Mummy's calling you." } },
        { "hat_pilot", new[] { "Good flight?", "Cleared for landing." } },
        { "hat_octopus", new[] { "Is it... alive?", "Your hat just winked at me." } },
        { "hat_thimble", new[] { "Mind the needles.", "Sew, what are you up to?" } },
        { "face_pig", new[] { "Oink?", "Somebody's hungry." } },
        { "face_alien", new[] { "We come in peace!", "Which planet are you from?" } },
        { "face_cucumber", new[] { "Can you see anything?", "Someone's having a spa day." } },
        { "face_3d", new[] { "The film's over, you know.", "Do I look flat to you?" } },
        { "face_heart", new[] { "Someone's in love!", "Love the glasses." } },
        { "face_beard", new[] { "Morning, grandpa.", "Ho ho ho?" } },
        { "face_clown", new[] { "Honk honk!", "I don't like clowns..." } },
        { "face_doctor", new[] { "Doctor, my knee hurts.", "Is something going round?" } },
        { "outfit_jail", new[] { "Shouldn't you be somewhere?", "Did you... escape?" } },
        { "outfit_bee", new[] { "Bzzz!", "Please don't sting me." } },
        { "outfit_tiger", new[] { "Here, kitty kitty.", "Rawr!" } },
        { "outfit_cream", new[] { "Off to a wedding?", "Careful near the ketchup." } },
        { "outfit_rig", new[] { "Did something leak?", "You smell like chips." } },
        { "outfit_sailor", new[] { "Ahoy, sailor!", "Where's your boat?" } },
        { "outfit_melon", new[] { "You look juicy.", "Mind the pips!" } },
        { "outfit_rainbow", new[] { "So many colours!", "Is there gold at the end of you?" } },
        { "bag_snail", new[] { "Take your time.", "Is that snail looking at me?" } },
        { "bag_fishbowl", new[] { "Don't trip!", "What are the fish called?" } },
        { "bag_egg", new[] { "Your egg is hatching!", "Aww, it's got tiny claws." } },
        { "bag_cauldron", new[] { "Something smells... green.", "Is that soup?" } },
        { "bag_guitar", new[] { "Play us a song!", "Know any lullabies?" } },
        { "bag_turtle", new[] { "Is that a turtle?", "Slow down, turtle." } },
        { "bag_jetpack", new[] { "Does that thing fly?!", "Please don't start it in here." } },
        { "bag_basket", new[] { "Good harvest!", "Can I have a grape?" } },
        { "bag_tv", new[] { "What's on tonight?", "Your bag is smiling at me." } },
        { "bag_teddy", new[] { "Aww, what's the bear's name?", "Your bear is staring at me." } }
    };

    /// <summary>What people say about one of the things worn, or null.</summary>
    public static string[] About(System.Collections.Generic.List<string> worn)
    {
        var known = worn.FindAll(looks.ContainsKey);
        return known.Count == 0 ? null : looks[known[Random.Range(0, known.Count)]];
    }

    /// <summary>Two people take turns, starting with the first.</summary>
    public static readonly string[][] Talks =
    {
        new[] { "Have you heard about the Snack Bandit?", "The one with the red beanie?", "They say nobody ever sees them coming.", "Good thing the {guard} is here!" },
        new[] { "Is it me, or are prices going up?", "Everything costs more these days.", "At this rate I'll have to steal my lunch.", "Ha! ...You're joking, right?" },
        new[] { "Is {item} any good?", "Life changing.", "Really?", "I named my dog after it." },
        new[] { "I'm on a diet.", "You're holding three snacks.", "It's a snack diet." },
        new[] { "My cousin got robbed last week.", "Oh no! What did they take?", "Just the donuts.", "Monsters." },
        new[] { "Did you see the match last night?", "Don't tell me the score!", "We lost.", "I SAID DON'T TELL ME!" },
        new[] { "Are those cameras even real?", "I think they switch off now and then.", "Don't say that so loud!" },
        new[] { "The {guard} looks tired today.", "Double shift, I heard.", "Someone should bring them a coffee." },
        new[] { "Do you ever feel like you're being watched?", "By whom?", "By someone hiding in the bushes.", "You need more sleep." },
        new[] { "What's your favourite snack?", "Anything that isn't mine.", "You'd make a great thief!" },
        new[] { "I heard thieves hide behind the coats.", "In the clothes rack? Really?", "I checked. Just coats. So far." },
        new[] { "Lovely place, isn't it?", "I only come for the free samples.", "There are free samples?!" },
        new[] { "How's the family?", "The cat finally talks to me again.", "...The cat?", "Long story." },
        new[] { "I saw somebody crouching in a bush earlier.", "Gardener?", "With a red beanie and a mask?", "...A stylish gardener." },
        new[] { "Psst. Watch your pockets here.", "Why, are there pickpockets?", "Look out for people with backpacks." }
    };

    public static string Pick(string[] lines) => lines[Random.Range(0, lines.Length)];

    public static string Fill(string line, string item = null)
    {
        string guard = Location.Current != null ? Location.Current.GuardName : "guard";
        return line.Replace("{guard}", guard).Replace("{item}", (item ?? AnyItem()).ToLower());
    }

    private static string AnyItem()
    {
        AisleStocker.Spot spot = AisleStocker.Instance != null ? AisleStocker.Instance.RandomSpot(false) : null;
        return spot != null ? spot.Item.ItemName : "crisps";
    }

    /// <summary>Something about the weather, or null when there is nothing to say about it.</summary>
    public static string[] AboutWeather()
    {
        if (Weather.Current == null) return null;
        switch (Weather.Current.Kind)
        {
            case Weather.EKind.Rain: return Rain;
            case Weather.EKind.Storm: return Storm;
            case Weather.EKind.Snow: return Snow;
            case Weather.EKind.Fog: return Fog;
            default: return null;
        }
    }
}
