using System.Collections.Generic;

namespace EmilyIsAwayAccess
{
    // Spoken names and short picture descriptions for the buddy icons (the little
    // 100 by 100 pixel-art pictures next to a screen name). Written from the icon
    // images dumped out of the game (DevTools "dumpicons").
    internal static class Icons
    {
        private static readonly Dictionary<BuddyIconType, string> Names = new Dictionary<BuddyIconType, string>
        {
            { BuddyIconType.None, "Locked icon, a blank grey square" },

            // Chapter 1 (2002)
            { BuddyIconType.LogoWhite, "Senior, white: the word SENIOR in orange on white" },
            { BuddyIconType.LogoBlack, "Senior, black: the word SENIOR in orange on black" },
            { BuddyIconType.LogoBlue, "Senior, blue: the word SENIOR in light blue on dark purple" },
            { BuddyIconType.LogoGreen, "Senior, green: the word SENIOR in bright green on dark purple" },
            { BuddyIconType.DaysLater, "28 Days Later: a red and white biohazard-style 28 logo on red" },
            { BuddyIconType.TheRing, "The Ring: a white ring of light on black with scratchy writing" },
            { BuddyIconType.HarryPotter, "Harry Potter: yellow lightning-bolt HP letters on a stormy background" },
            { BuddyIconType.LordoftheRings, "Lord of the Rings: the title in white on red and gold" },
            { BuddyIconType.Blink182, "Blink-182: the word blink above three red, yellow and green smiley faces, on black" },
            { BuddyIconType.RedHotChiliPeppers, "Red Hot Chili Peppers: the red asterisk logo with RHCP in black, on white" },
            { BuddyIconType.Eminem, "Eminem: EMINEM in white block letters, the E backwards, on black" },
            { BuddyIconType.Avril, "Avril Lavigne: SK8ER BOI in yellow letters on green" },

            // Chapter 2 (2003)
            { BuddyIconType.Dog, "Dog: a cream puppy face with a brown ear and its tongue out, on red" },
            { BuddyIconType.Cat, "Cat: a yellow cat face with a pink nose, on purple" },
            { BuddyIconType.Koala, "Koala: a grey koala face with round ears, on mint green" },
            { BuddyIconType.Monkey, "Monkey: a brown monkey face, on blue" },
            { BuddyIconType.Matrix, "The Matrix: falling green code on black" },
            { BuddyIconType.Nemo, "Finding Nemo: NEMO in orange over blue water" },
            { BuddyIconType.Pirates, "Pirates of the Caribbean: a skull in a red bandana over crossed swords" },
            { BuddyIconType.KillBill, "Kill Bill: KILL BILL in red on yellow, split by a sword blade" },
            { BuddyIconType.Beyonce, "Beyonce: Beyonce posing in a white top, on a pale blue background" },
            { BuddyIconType.Britney, "Britney Spears: her name in pink on a pale blue background" },
            { BuddyIconType.FiftyCent, "50 Cent: 50 CENT in dark red on cream, with a cracked line" },
            { BuddyIconType.LinkinPark, "Linkin Park: a white blocky band logo on brown and black" },

            // Chapter 3 (2004)
            { BuddyIconType.Panda, "Panda: a black and white panda face, on blue" },
            { BuddyIconType.Bear, "Bear: a brown teddy bear face, on pink" },
            { BuddyIconType.Rabbit, "Rabbit: a grey rabbit face with tall ears, on bright green" },
            { BuddyIconType.Tiger, "Tiger: a yellow tiger cub face with stripes, on purple" },
            { BuddyIconType.Incredibles, "The Incredibles: the black and orange i logo on red" },
            { BuddyIconType.EternalSunshine, "Eternal Sunshine of the Spotless Mind: the title in orange over a pale blue sky and water" },
            { BuddyIconType.MeanGirls, "Mean Girls: MEAN GIRLS in pink on light pink" },
            { BuddyIconType.Saw, "Saw: SAW in black scratchy letters on white" },
            { BuddyIconType.Usher, "Usher: USHER in brown letters on black" },
            { BuddyIconType.EminemEncore, "Eminem, Encore: ENCORE in white on black above rows of seats" },
            { BuddyIconType.BlackEyedPeas, "Black Eyed Peas: a grey elephant face in a cream circle, on dark teal" },
            { BuddyIconType.GreenDay, "Green Day: a red heart-shaped hand grenade held in a white hand, on black" },

            // Chapter 4 (2005)
            { BuddyIconType.Frog, "Frog: a smiling green frog face, on red" },
            { BuddyIconType.Pig, "Pig: a pink pig face with a big snout, on green" },
            { BuddyIconType.Hamster, "Hamster: an orange and white hamster face with pink ears, on purple" },
            { BuddyIconType.Octopus, "Octopus: a red octopus, on turquoise" },
            { BuddyIconType.WeddingCrashers, "Wedding Crashers: WEDDING CRASHERS in red on white" },
            { BuddyIconType.VForVendetta, "V for Vendetta: the red V symbol in a circle, on black" },
            { BuddyIconType.Batman, "Batman Begins: the black bat symbol over a swarm of brown bats" },
            { BuddyIconType.SinCity, "Sin City: SIN CITY in red over black and white rain" },
            { BuddyIconType.Coldplay, "Coldplay, X and Y: a column of small coloured blocks on dark blue" },
            { BuddyIconType.SystemOfADown, "System of a Down: a blue sculpted face above the letters SOAD" },
            { BuddyIconType.Gorillaz, "Gorillaz: four cartoon band members in a grid of squares" },
            { BuddyIconType.MariahCarey, "Mariah Carey: a gold figure between the letters M and C, on black" },

            // Chapter 5 (2006)
            { BuddyIconType.Elephant, "Elephant: a grey elephant, on purple" },
            { BuddyIconType.Snake, "Snake: a coiled green snake with its tongue out, on pink" },
            { BuddyIconType.Whale, "Whale: a blue whale spouting water, on orange" },
            { BuddyIconType.Penguin, "Penguin: a penguin's head with a yellow beak, on purple" },
            { BuddyIconType.ThreeHundred, "300: the title in red over a dark battlefield" },
            { BuddyIconType.Borat, "Borat: BORAT in black on cream above a brown stripe" },
            { BuddyIconType.Cars, "Cars: a red and white racing logo on red" },
            { BuddyIconType.HighSchoolMusical, "High School Musical: the title in yellow on dark red" },
            { BuddyIconType.RedHotChiliPeppers2, "Red Hot Chili Peppers, Stadium Arcadium: a yellow and orange planet ring in blue space" },
            { BuddyIconType.GnarlesBarkley, "Gnarls Barkley: a figure in a black and white suit with colourful splattered hair" },
            { BuddyIconType.JustinTimberlake, "Justin Timberlake: a man in a black suit stepping on a white floor" },
            { BuddyIconType.DanielPowter, "Daniel Powter: a man walking along a dusty yellow road" },

            // Emily's icons, one per chapter
            { BuddyIconType.EmilyColdplay, "Coldplay, A Rush of Blood to the Head: COLDPLAY in white over a golden globe" },
            { BuddyIconType.EmilySnowPatrol, "Snow Patrol, Final Straw: a yellow and orange half circle with white tally marks" },
            { BuddyIconType.EmilyMuse, "Muse: MUSE in white over a grey and blue pattern" },
            { BuddyIconType.EmilyDeathCab, "Death Cab for Cutie, Plans: PLANS in grey under a dark red flower on black" },
            { BuddyIconType.EmilySnowPatrol2, "Snow Patrol, Eyes Open: a grey figure in a misty scene" },

            // Secret icons (unlocked with special screen names)
            { BuddyIconType.SecretEmily, "Emily's Coldplay icon: COLDPLAY in white over a golden globe" },
            { BuddyIconType.SecretJulie, "Julie's icon, Good Charlotte: GOOD CHARLOTTE in pink, purple and blue on dark blue" },
            { BuddyIconType.SecretBrad, "Brad's icon, Donnie Darko: a dark blue rabbit face in a light blue circle" },
            { BuddyIconType.SecretTravis, "Travis's icon: a light blue feather-like shape on orange" },
            { BuddyIconType.SecretRobotLovesKitty, "Robot Loves Kitty: a cream cat lying on a grey robot with red eyes" },
            { BuddyIconType.SecretHJTenchi, "HJ Tenchi: a pixel portrait of a smiling bearded man in profile" },
            { BuddyIconType.SecretChilledChaos, "ChilledChaos: a grinning cartoon face with a red cap, on red" },
            { BuddyIconType.SecretKappa, "Kappa: the grey grinning face emote, on purple" },
            { BuddyIconType.SecretZelda, "The Legend of Zelda: the golden Triforce on black" },
            { BuddyIconType.SecretIsaac, "The Binding of Isaac: a crying pink face with blue tears" },
            { BuddyIconType.SecretHalflife, "Half-Life: the orange lambda symbol in a circle, on black" },
            { BuddyIconType.SecretMinecraft, "Minecraft: a grass and dirt block" },
            { BuddyIconType.SecretFallout, "Fallout: the yellow Vault 111 gear on blue" },
            { BuddyIconType.SecretBorderlands, "Borderlands: a bandit symbol on a yellow and orange circle" },
            { BuddyIconType.SecretBioshock, "BioShock: a round brown bronze medallion" },
            { BuddyIconType.SecretDota, "Dota 2: the red Dota logo on black" },
            { BuddyIconType.SecretCibele, "Cibele: a pale blue anime-style girl with long hair" },
            { BuddyIconType.SecretSunlight, "Sunlight: an orange silhouette with a glowing eye, on black" },
            { BuddyIconType.SecretWalkingDead, "The Walking Dead: DEAD in black on cream above a dark landscape" },
            { BuddyIconType.SecretStanley, "The Stanley Parable: a red and pink figure at a desk" },
            { BuddyIconType.SecretDodgeball, "Dodgeball: a blue and white checked ball on a colourful background" },
            { BuddyIconType.SecretElegy, "Elegy for a Dead World: a white exclamation mark in a red circle" },
            { BuddyIconType.SecretJobSim, "Job Simulator: a blue square robot face with a smile" },
            { BuddyIconType.SecretGrimecraft, "Grimecraft: a big red Roman numeral IV on black" },
            { BuddyIconType.SecretUndertale, "Undertale: Flowey the flower's grinning white face, on black" },
            { BuddyIconType.SecretDoge, "Doge: the Shiba Inu dog looking sideways, on blue" },
            { LaterIcons.SecretJohnCena, "John Cena: JOHN CENA in green and white on dark green" },
            { LaterIcons.SecretNyanCat, "Nyan Cat: a grey cat in a pink pop-tart with a rainbow trail, in space" },
            { LaterIcons.SecretPortal, "Portal: a blue portal and an orange portal" },
            { LaterIcons.SecretClippy, "Clippy: the Microsoft Office paperclip with eyes" },
            { BuddyIconType.SecretSigurRos, "Sigur Ros: a pale outline of a curled-up figure on dark blue" },
            { BuddyIconType.SecretKreygasm, "Kreygasm: the face emote with eyes shut and mouth open, on purple" },
            { LaterIcons.SecretPewDiePie, "PewDiePie: a purple face with a big open mouth" },
            { LaterIcons.SecretSSundee, "SSundee: a blocky face with black sunglasses" },
            { LaterIcons.SecretSqueezie, "Squeezie: a blue S on white" },
            { BuddyIconType.SecretJackSepticEye, "Jacksepticeye: a big green eye" },
            { BuddyIconType.SecretKindaFunny, "Kinda Funny: a blue smiling face outline on white" },
            { BuddyIconType.SecretPokemon, "Pokemon: a red and white Poke Ball" },
            { LaterIcons.SecretTF2, "Team Fortress 2: the brown TF2 logo on dark grey" },
            { LaterIcons.SecretRust, "Rust: a black symbol on rusty red" },
            { LaterIcons.SecretGTA, "Grand Theft Auto, Vice City: pink and white lettering on blue" },
            { BuddyIconType.SecretKingdomHearts, "Kingdom Hearts: a blue heart outline with a gold crown and key" },
            { BuddyIconType.SecretFNAF, "Five Nights at Freddy's: a dark close-up of the bear animatronic" },
            { BuddyIconType.SecretElderScrolls, "The Elder Scrolls: a dark triangle crest on gold" },
            { BuddyIconType.SecretCrash, "Crash Bandicoot: an orange bandicoot face with green eyes" },
            { BuddyIconType.SecretHotlineMiami, "Hotline Miami: a red rooster mask figure on pink" },
            { BuddyIconType.SecretDaftPunk, "Daft Punk: daft punk in grey letters on black" },
            { BuddyIconType.SecretNIN, "Nine Inch Nails: the NIN logo on a pale blue sign" },
            { BuddyIconType.SecretInterpol, "Interpol: INTERPOL in white beside a dark red circle, on grey" },
            { BuddyIconType.SecretDeathCab, "Death Cab for Cutie: a black and red bird on yellow" },
            { BuddyIconType.SecretModestMouse, "Modest Mouse: a grey misty landscape" },
            { BuddyIconType.SecretSnowPatrol, "Snow Patrol: a pale tree over a brown landscape" },
            { BuddyIconType.SecretStrokes, "The Strokes: a black and white close-up of a hand" },
            { BuddyIconType.SecretArcadeFire, "Arcade Fire: a branch above the letters A.F. on brown" },
            { LaterIcons.SecretASevenfold, "Avenged Sevenfold: a grey skull between the letters A and S" },
            { BuddyIconType.SecretDFA1979, "Death From Above 1979: DFA in black above two black figures on pink" },
            { LaterIcons.SecretDodger, "Dodger: a white face with a rainbow cap" },
            { BuddyIconType.SecretMushroom11, "Mushroom 11: a green mushroom shape on black" },
            { BuddyIconType.SecretProdigy, "The Prodigy: a pixel creature with a red hat on cream" },
            { BuddyIconType.SecretRadiohead, "Radiohead: RADIOHEAD in white on red and blue" },
        };

        // A word that unlocks each secret icon when it is part of your screen name at
        // sign-in (from the game's ChatSecrets.DoesSignInUnlockSecret; DevTools
        // "checkhints" verifies each one). "password123" unlocks every icon.
        private static readonly Dictionary<BuddyIconType, string> Keywords = new Dictionary<BuddyIconType, string>
        {
            { BuddyIconType.SecretEmily, "emerly35" }, { BuddyIconType.SecretJulie, "julie" },
            { BuddyIconType.SecretTravis, "travis" }, { BuddyIconType.SecretBrad, "brad" },
            { BuddyIconType.SecretRobotLovesKitty, "robot" }, { BuddyIconType.SecretHJTenchi, "hjtenchi" },
            { BuddyIconType.SecretChilledChaos, "chilledchaos" }, { BuddyIconType.SecretKappa, "kappa" },
            { BuddyIconType.SecretIsaac, "isaac" }, { BuddyIconType.SecretZelda, "zelda" },
            { BuddyIconType.SecretMinecraft, "minecraft" }, { BuddyIconType.SecretHalflife, "halflife" },
            { BuddyIconType.SecretFallout, "fallout" }, { BuddyIconType.SecretBorderlands, "borderlands" },
            { BuddyIconType.SecretDota, "dota" }, { BuddyIconType.SecretBioshock, "bioshock" },
            { BuddyIconType.SecretCibele, "cibele" }, { BuddyIconType.SecretSunlight, "sunlight" },
            { BuddyIconType.SecretWalkingDead, "zombie" }, { BuddyIconType.SecretStanley, "stanley" },
            { BuddyIconType.SecretDodgeball, "dodgeball" }, { BuddyIconType.SecretElegy, "elegy" },
            { BuddyIconType.SecretJobSim, "jobbot" }, { BuddyIconType.SecretMushroom11, "shroom" },
            { BuddyIconType.SecretGrimecraft, "grimecraft" }, { BuddyIconType.SecretRadiohead, "radiohead" },
            { BuddyIconType.SecretNIN, "nineinch" }, { BuddyIconType.SecretDFA1979, "1979" },
            { BuddyIconType.SecretProdigy, "prodigy" }, { BuddyIconType.SecretDaftPunk, "daftpunk" },
            { BuddyIconType.SecretInterpol, "interpol" }, { BuddyIconType.SecretStrokes, "strokes" },
            { BuddyIconType.SecretModestMouse, "modestmouse" }, { BuddyIconType.SecretSnowPatrol, "snowpatrol" },
            { BuddyIconType.SecretArcadeFire, "arcadefire" }, { BuddyIconType.SecretSigurRos, "sigurros" },
            { BuddyIconType.SecretFNAF, "freddy" }, { BuddyIconType.SecretElderScrolls, "morrowind" },
            { BuddyIconType.SecretUndertale, "undertale" }, { BuddyIconType.SecretHotlineMiami, "hotline" },
            { BuddyIconType.SecretCrash, "bandicoot" }, { BuddyIconType.SecretKingdomHearts, "kingdom" },
            { BuddyIconType.SecretKindaFunny, "kindafunny" }, { BuddyIconType.SecretJackSepticEye, "jackseptic" },
            { BuddyIconType.SecretDoge, "doge" }, { BuddyIconType.SecretKreygasm, "kreygasm" },
            { BuddyIconType.SecretPokemon, "pokemon" }, { BuddyIconType.SecretDeathCab, "deathcab" },
            { LaterIcons.SecretRust, "rust" }, { LaterIcons.SecretTF2, "fortress" },
            { LaterIcons.SecretPortal, "portal" }, { LaterIcons.SecretGTA, "vicecity" },
            { LaterIcons.SecretDodger, "dodger" }, { LaterIcons.SecretSSundee, "ssundee" },
            { LaterIcons.SecretPewDiePie, "pewdiepie" }, { LaterIcons.SecretSqueezie, "squeezie" },
            { LaterIcons.SecretClippy, "clippy" }, { LaterIcons.SecretNyanCat, "nyancat" },
            { LaterIcons.SecretJohnCena, "johncena" }, { LaterIcons.SecretASevenfold, "sevenfold" },
        };

        // Secret icons that earn a Steam achievement when you chat with them in chapter 1.
        private static readonly HashSet<BuddyIconType> Achievement = new HashSet<BuddyIconType>
        {
            BuddyIconType.SecretElegy, BuddyIconType.SecretHalflife, BuddyIconType.SecretStanley,
            BuddyIconType.SecretZelda, BuddyIconType.SecretFallout, BuddyIconType.SecretUndertale,
            BuddyIconType.SecretDoge, BuddyIconType.SecretKappa, BuddyIconType.SecretIsaac,
            BuddyIconType.SecretDota, BuddyIconType.SecretSigurRos, LaterIcons.SecretNyanCat,
            LaterIcons.SecretPortal, LaterIcons.SecretClippy, LaterIcons.SecretJohnCena,
        };

        public static string Keyword(BuddyIconType type)
        {
            return Keywords.TryGetValue(type, out string k) ? k : null;
        }

        // "Locked: Zelda. Sign in with a screen name containing zelda. Chapter 1 achievement."
        public static string Hint(BuddyIconType type)
        {
            string k = Keyword(type);
            if (k == null) return "";
            string spelled = string.Join(" ", System.Array.ConvertAll(k.ToCharArray(), c => c.ToString()));
            return Name(type) + ". Sign in with a screen name containing " + k + ", spelled " + spelled + "."
                + (Achievement.Contains(type) ? " Chapter 1 achievement." : "");
        }

        // Just the part before the colon, e.g. "Harry Potter".
        public static string Name(BuddyIconType type)
        {
            string d = Describe(type);
            int colon = d.IndexOf(':');
            return colon > 0 ? d.Substring(0, colon) : d;
        }

        public static string Describe(BuddyIconType type)
        {
            if (Names.TryGetValue(type, out string name)) return name;
            string n = type.ToString();
            if (n.StartsWith("Secret")) n = n.Substring(6);
            return Nav.Humanize(n);
        }
    }
    // Buddy icons added to the game after version 1.1 (the itch.io copy has 1.1). Named by
    // number so the mod builds against 1.1 and still knows them on the Steam copy, which
    // added them at the end of the list.
    internal static class LaterIcons
    {
        public const BuddyIconType SecretRust = (BuddyIconType)114;
        public const BuddyIconType SecretTF2 = (BuddyIconType)115;
        public const BuddyIconType SecretPortal = (BuddyIconType)116;
        public const BuddyIconType SecretGTA = (BuddyIconType)117;
        public const BuddyIconType SecretDodger = (BuddyIconType)118;
        public const BuddyIconType SecretSSundee = (BuddyIconType)119;
        public const BuddyIconType SecretPewDiePie = (BuddyIconType)120;
        public const BuddyIconType SecretSqueezie = (BuddyIconType)121;
        public const BuddyIconType SecretClippy = (BuddyIconType)122;
        public const BuddyIconType SecretNyanCat = (BuddyIconType)123;
        public const BuddyIconType SecretJohnCena = (BuddyIconType)124;
        public const BuddyIconType SecretASevenfold = (BuddyIconType)125;
    }
}
