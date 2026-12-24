// A few of the game's jobs for the board on the home page: number, title, place, words and pay as in the game
// (Assets/Missions and Catalog.cs), with a picture from public/art.
export type Job = { no: number; title: string; place: string; text: string; pay: number; art: string };

export const jobCount = 50;

export const jobs: Job[] = [
  { no: 1, title: "Easy Pickings", place: "Old farm", text: "Grab a cherry pie while Jo isn't looking.", pay: 20, art: "pie" },
  { no: 2, title: "Sour Business", place: "Maple Lane", text: "Two kids, one lemonade stand, zero mercy.", pay: 25, art: "lemonade_stand" },
  { no: 18, title: "Now Showing: Theft", place: "Starlight cinema", text: "It's dark in there. Bring popcorn. Lots of it.", pay: 80, art: "popcorn" },
  { no: 26, title: "Lights Out", place: "Foghorn Point", text: "The beam goes round. So should you.", pay: 100, art: "lighthouse_tower" },
  { no: 29, title: "Storm the Larder", place: "Castle Crumpet", text: "A royal feast, a moat, and guards who take it seriously.", pay: 112, art: "castle_tower" },
  { no: 37, title: "Copping a Donut", place: "Precinct 12", text: "Rob the cops. Drive home in their car.", pay: 170, art: "police_car" },
  { no: 38, title: "The Golden Donut", place: "Museum of Snacks", text: "One donut. Solid gold. Four guards.", pay: 180, art: "golden_donut" },
  { no: 41, title: "Nothing to Declare", place: "Snackport International", text: "Through security, past the gate, onto the runway.", pay: 192, art: "jet_airliner" },
  { no: 47, title: "Curse of the Golden Banana", place: "Temple of Bananas", text: "One golden banana. One hundred angry statues.", pay: 260, art: "golden_banana" },
  { no: 50, title: "One Giant Bite", place: "Moon Base Brie", text: "It really is made of cheese. Take it home.", pay: 500, art: "moon_cheese" },
];
