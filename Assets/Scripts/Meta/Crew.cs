using System.Collections.Generic;
using UnityEngine;

namespace NightShift
{
    /// <summary>The garage crew: who they are, what they bring on shift, what they say, and their pixel portraits.</summary>
    public class Crew
    {
        public string id, name, role, perk; public int rep; public Look look; public string bg; public string extra;
        public string[] hello, radio, pit, wreck, win;

        public static readonly Crew[] All =
        {
            new() { id = "moss", name = "MOSS", role = "MECHANIC", rep = 0, bg = "3a6a4a", extra = "beard",
                perk = "Patches +1 hull at every pit stop.",
                look = Look.Of("d8a880", "4a8a5a", "3a4a3a", "c8c8d0", false, true, "2a3a2a", 1.05f),
                hello = new[] { "Cab's fuelled. Brakes are... mostly brakes.", "Bring her back in one piece. Or two. I can weld two.", "Night shift pays in scrap and stories, kid. Get both.", "Heard the Spire's lit up again. Corp's nervous. Good." },
                radio = new[] { "That noise is normal. Probably.", "Drift harder, the tyres are cheap.", "Drones on you. Lose 'em in the alleys." },
                pit = new[] { "Hold still, I'm hammering.", "Who taught you to park? A wall?", "There. Good as new-ish." },
                wreck = new[] { "Tow truck's on the way. Again.", "We'll rebuild. We always do." },
                win = new[] { "Dawn over the Spire. Never thought I'd see it from the ground floor." } },
            new() { id = "kiki", name = "KIKI", role = "HACKER", rep = 20, bg = "8a3a7a", extra = "goggles",
                perk = "Drones lose your trail 25% faster.",
                look = Look.Of("f2d0b0", "c84cff", "2a2a3a", "ff6ab0", true, false, "000000", .95f),
                hello = new[] { "I put a little worm in the drone net. Little. Worm.", "Corp firewalls are just walls with feelings.", "If the cab starts talking, that's me. Hi." },
                radio = new[] { "Spoofing your plates... spoofed!", "Drone net is SO mad right now.", "Ooh, a heat spike. Spicy." },
                pit = new[] { "I overclocked your radio. You're welcome.", "Stickers count as armour. Science." },
                wreck = new[] { "Rebooting... rebooting... nope." },
                win = new[] { "The Warden's offline! I'm framing its error log." } },
            new() { id = "vell", name = "VELL", role = "DISPATCH", rep = 45, bg = "4a3a8a", extra = "headset",
                perk = "Every job pays 10% more.",
                look = Look.Of("b07850", "6a4aa8", "2a2a3a", "1a1418", false, false, "000000", 1.05f),
                hello = new[] { "Board's full tonight. Pick the good ones.", "Clients tip for style. I've seen the numbers.", "Easy on the curbs. They're municipal." },
                radio = new[] { "New fare on the board.", "Client says, and I quote: faster.", "Tip's climbing. Keep it pretty." },
                pit = new[] { "Quota's tight. You'll make it.", "I booked you a quieter street. Mostly." },
                wreck = new[] { "I'll log it as an early finish." },
                win = new[] { "Shift complete. Best night on the books." } },
            new() { id = "nana", name = "NANA", role = "NOODLE CART", rep = 70, bg = "8a5a3a", extra = "bun",
                perk = "Starts every night with a free street mod.",
                look = Look.Of("e8c0a0", "e86a3a", "4a2a4a", "e8e8f0", false, false, "000000", .9f),
                hello = new[] { "Eat first. Then crash into things.", "Broth's been going since Tuesday. Last Tuesday.", "You drive like my late husband. He was wonderful." },
                radio = new[] { "Saving you a bowl, sweetie.", "Slow down near my cart!" },
                pit = new[] { "Here, extra egg. For courage.", "Don't let the corp boys scare you." },
                wreck = new[] { "Come home. There's soup." },
                win = new[] { "Breakfast is on me. All of it." } },
            new() { id = "soo", name = "SOO", role = "STREET RACER", rep = 100, bg = "2a6a8a", extra = "jacket",
                perk = "Unlocks the MOTH. Every district starts with nitro full.",
                look = Look.Of("f2d0b0", "3ad6c8", "1a1a22", "1a1418", false, false, "000000", 1),
                hello = new[] { "You call that a drift? Cute.", "Race you to the Spire. Loser buys noodles.", "Keep up, cabbie." },
                radio = new[] { "Not bad. For a taxi.", "Hit the ramp, coward!" },
                pit = new[] { "Tune it like you mean it." },
                wreck = new[] { "Ha. Get back up." },
                win = new[] { "...Okay. That was actually sick." } },
        };
        public static Crew Get(string id) { foreach (var c in All) if (c.id == id) return c; return null; }
        public static Crew OnShift => Get(Save.D.crew) ?? All[0];

        static readonly Dictionary<string, Texture2D> portraits = new();
        public Texture2D Portrait => portraits.TryGetValue(id, out var t) ? t : portraits[id] = Face(look, bg, extra, Rng.Hash(id.Length, id[0]));

        /// <summary>A 24×24 pixel bust: shoulders, face, eyes, hair, and a signature accessory.</summary>
        public static Texture2D Face(Look l, string bg, string extra, int seed)
        {
            const int S = 24; var px = new Color32[S * S]; var r = new Rng(seed);
            Color32 c32(Color c) => (Color32)C.ToS(c);
            Color32 B = (Color32)C.ToS(C.Hex(bg)), B2 = (Color32)C.ToS(C.Mul(C.Hex(bg), .75f));
            for (int y = 0; y < S; y++) for (int x = 0; x < S; x++) px[y * S + x] = ((x + y) % 4 == 0 && y > 12) ? B2 : B;
            void P(int x, int y, Color32 c) { if (x >= 0 && y >= 0 && x < S && y < S) px[y * S + x] = c; }
            void F(int x, int y, int w, int h, Color32 c) { for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) P(x + i, y + j, c); }
            var skin = c32(l.skin); var skinD = c32(C.Mul(l.skin, .78f)); var hair = c32(l.hair); var hairL = c32(C.Mul(l.hair, 1.35f)); var top = c32(l.top); var topD = c32(C.Mul(l.top, .7f));
            var ink = new Color32(20, 14, 28, 255);
            // shoulders
            F(3, 0, 18, 5, top); F(2, 0, 1, 3, top); F(21, 0, 1, 3, top); F(9, 3, 6, 2, topD);
            if (extra == "jacket") { F(11, 0, 2, 5, new Color32(240, 240, 255, 255)); F(3, 4, 18, 1, new Color32(255, 255, 255, 255)); }
            // neck and face
            F(10, 4, 4, 3, skinD);
            F(7, 7, 10, 11, skin); F(8, 6, 8, 1, skin); F(8, 18, 8, 1, skin);
            F(7, 7, 1, 2, skinD); F(16, 7, 1, 2, skinD);   // jaw shade
            F(6, 11, 1, 3, skin); F(17, 11, 1, 3, skin);   // ears
            // eyes, brows, mouth
            F(9, 12, 2, 2, ink); F(13, 12, 2, 2, ink); P(9, 13, new Color32(255, 255, 255, 255)); P(13, 13, new Color32(255, 255, 255, 255));
            F(9, 15, 2, 1, hair); F(13, 15, 2, 1, hair);
            F(10, 9, 4, 1, new Color32(160, 70, 80, 255));
            P(11, 10, skinD); P(12, 10, skinD);   // nose
            // hair
            F(6, 17, 12, 3, hair); F(7, 20, 10, 1, hair); F(6, 14, 1, 4, hair); F(17, 14, 1, 4, hair); F(8, 18, 4, 1, hairL);
            if (l.longHair) { F(5, 6, 2, 11, hair); F(17, 6, 2, 11, hair); }
            switch (extra)
            {
                case "beard": F(7, 6, 10, 4, hair); F(8, 5, 8, 1, hair); F(10, 9, 4, 1, new Color32(120, 60, 60, 255)); F(6, 18, 12, 3, c32(l.hat)); F(5, 18, 14, 1, c32(l.hat)); break;
                case "goggles": F(7, 15, 10, 3, new Color32(60, 50, 70, 255)); F(8, 15, 3, 2, new Color32(120, 255, 240, 255)); F(13, 15, 3, 2, new Color32(120, 255, 240, 255)); break;
                case "headset": F(5, 11, 2, 5, ink); F(5, 16, 14, 1, ink); F(17, 11, 2, 5, ink); F(7, 9, 3, 1, ink); P(10, 9, new Color32(255, 80, 160, 255)); break;
                case "bun": F(9, 20, 6, 3, hair); F(10, 23, 4, 1, hair); F(8, 13, 3, 1, new Color32(90, 60, 50, 255)); F(13, 13, 3, 1, new Color32(90, 60, 50, 255)); break;
            }
            // 1-px ink outline around the head silhouette
            var copy = (Color32[])px.Clone();
            for (int y = 1; y < S - 1; y++) for (int x = 1; x < S - 1; x++)
            {
                bool isBg = copy[y * S + x].Equals(B) || copy[y * S + x].Equals(B2);
                if (!isBg) continue;
                bool nearFig = false;
                for (int k = 0; k < 4; k++) { int nx = x + (k == 0 ? 1 : k == 1 ? -1 : 0), ny = y + (k == 2 ? 1 : k == 3 ? -1 : 0); var c = copy[ny * S + nx]; if (!(c.Equals(B) || c.Equals(B2))) nearFig = true; }
                if (nearFig && y > 4) px[y * S + x] = ink;
            }
            var t = new Texture2D(S, S, TextureFormat.RGBA32, false, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            t.SetPixels32(px); t.Apply(); return t;
        }
    }

    /// <summary>Passengers: names, opening lines and goodbyes. Short, warm, a little strange.</summary>
    public static class Fares
    {
        static readonly string[] First = { "Rin", "Tomo", "Aiko", "Juno", "Bex", "Ozzy", "Mei", "Haru", "Dee", "Pip", "Sato", "Lux", "Nori", "Vivi", "Kai", "Mags", "Taro", "Ume", "Zed", "Coco" };
        static readonly string[] Who = { "SALARYMAN", "IDOL", "NIGHT NURSE", "DJ", "STREET CHEF", "RUNAWAY ROBOT", "ARTIST", "BOUNCER", "TOURIST", "ASTRONOMER", "CAT LADY", "CORP DEFECTOR", "STUDENT", "GHOST HUNTER", "FLORIST" };
        static readonly string[] Hi =
        {
            "The Spire, eventually. Somewhere else first.", "Drive like the meter's chasing you.", "I'm late for my own surprise party.",
            "Don't ask what's in the bag. It's soup.", "Is it true you cabbies can fly? A little?", "My shift ended six hours ago. Take me home.",
            "I left my umbrella in 2049. Long story.", "Can we take the scenic route? The crashy one?", "Every neon sign in this city is lying to me.",
            "The drones know my face. Help.", "I need to see the sea before morning.", "Quick, before the noodle stand closes!",
            "My robot dog ran off. He likes the docks.", "Tonight I quit my job. Drive dramatically.", "Wake me when we're there. Or when we're airborne.",
        };
        static readonly string[] Bye =
        {
            "Five stars. Six if you'd hit that ramp twice.", "I felt every one of those drifts. In my soul.", "Keep the change. Keep the lanterns too.",
            "That was terrifying. Same time tomorrow?", "You drive like a poem nobody asked for. I loved it.", "I'm telling everyone about you.",
            "Safe streets, cabbie.", "The soup survived! Barely!", "My hair has never looked this aerodynamic.", "Ten out of ten. Would scream again.",
        };
        static readonly string[] Rough = { "I'd like to speak to your manager.", "I'm walking next time. Through traffic.", "Please never drive again. Here's your fare." };
        public static string Name(Rng r) => r.Pick(First) + " the " + r.Pick(Who).ToLowerInvariant();
        public static string Hello(Rng r) => r.Pick(Hi);
        public static string Goodbye(Rng r, bool good) => good ? r.Pick(Bye) : r.Pick(Rough);
    }
}
