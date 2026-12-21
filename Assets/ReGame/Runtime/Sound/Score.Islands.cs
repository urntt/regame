using static ReGame.Voice;

namespace ReGame
{
    internal sealed partial class Score
    {
        // Bass first, then the three sounding voices. Allow inversions and open fifths.
        private static readonly int[] D = { 38,54,57,62 };
        private static readonly int[] D9 = { 38,54,57,64 };
        private static readonly int[] DThird = { 42,50,57,62 };
        private static readonly int[] A = { 45,52,57,61 };
        private static readonly int[] A9 = { 45,52,59,61 };
        private static readonly int[] ASus = { 45,52,57,62 };
        private static readonly int[] Bm = { 47,54,59,62 };
        private static readonly int[] G = { 43,50,59,62 };
        private static readonly int[] G7 = { 43,54,59,62 };
        private static readonly int[] Em = { 40,52,55,59 };
        private static readonly int[] Em7 = { 40,55,59,62 };
        private static readonly int[] Fm = { 42,52,57,61 };
        private static readonly int[] F = { 42,54,58,61 };

        // Windrest — the sails. Lilting arpeggios in six, a quieter middle section and a return in two voices.
        private static readonly int[][] Hills = { D9,A,Bm,G,DThird,Em7,G,A,Bm,Fm,G,D,Em,DThird,ASus,D9 };
        private static readonly string[] Wind =
        {
            "a--fe-", "e--.ef", "d--f-a", "b---.a", "f-ad--", "g--ede", "b-a-g-", "e---..",
            "f-aD--", "C--a-e", "d--g-b", "a---fd", "e-gb--", "a-f-d-", "e--.fe", "d----."
        };
        private static readonly string[] Sails =
        {
            "f--a--", "C-E-C-", "D--ab-", "g---..", "a--D-C", "b-ag--", "dgb--a", "e----.",
            "D--f-a", "C-.a-e", "g--.fg", "a-D-a-", "b--ag-", "f--d-f", "a---.e", "f----."
        };
        private static readonly int[] Ripple = { 1,2,3,2,3,2 };
        private static readonly int[] Fall = { 1,3,2,1,3,2 };

        private void Breeze(int bar)
        {
            int n = bar%16, verse = bar/16;
            int[] h = Hills[n];
            Note(Bass,0,h[0],4.8f,.159f,-.07f);
            for (int i = 0; i < 6; i++)
            {
                if (i == 5 && n%4 == 3 || verse == 1 && (i == 2 || i == 4)) continue;
                int key = h[(bar%2 == 0 ? Ripple : Fall)[i]];
                Note(Lute,i,key+(i == 4 && n%3 == 0 ? 12 : 0),3.4f,i%3 == 0 ? .128f : .096f,-.37f);
            }
            Pad(h,verse == 1 ? .103f : .082f);
            if (verse == 0)
                Phrase(Wind[n],n < 4 ? Dulcimer : Flute,.176f,.16f);
            else if (verse == 1)
                Phrase(Sails[n],n < 8 ? Lute : Dulcimer,.204f,.31f);
            else
            {
                Phrase(Wind[n],Flute,.19f,.12f);
                if (n%4 != 0) Phrase(Sails[n],Lute,.111f,-.25f);
                Note(Shaker,3,46,1,.056f,.57f);
            }
            if (n%4 == 0 || n%4 == 3)
                Note(Dulcimer,3,h[3]+12,5,.102f,.47f);
        }

        // Emberport — dance for a traveling market. Alternating bass and two short strums in three.
        private static readonly int[][] Docks = { G,DThird,Em,A,D,Bm,Em,A9,G,DThird,G,A,Bm,G,ASus,D };
        private static readonly string[] Sun =
        {
            "b-g-dg", "a-f-da", "bg-e-g", "a---.a", "D-C-af", "b-a-fd", "eg-bag", "e----.",
            "b-Db-g", "a--fda", "bg-dgb", "C---.a", "b-f-ab", "d-g-bg", "a-fe--", "d---.."
        };
        private static readonly string[] Salt =
        {
            "d--gb-", "f-aD--", "e--.ge", "a-C-e-", "f-ada-", "b--a-f", "g-be-g", "a--.ec",
            "d-g-bg", "f--a-d", "g--d-b", "a--.Ca", "f-b-D-", "b--g-d", "e-f-a-", "f----."
        };

        private void Waltz(int bar)
        {
            int n = bar%16, verse = bar/16;
            int[] h = Docks[n];
            Note(Bass,0,h[0],3.2f,.23f);
            if (n%2 == 0) Note(Bass,4,h[0]+7,1.96f,.144f);
            for (int i = 1; i <= 3; i++)
            {
                Note(Lute,2+.042f*i,h[i],1.6f,.113f,-.45f);
                Note(Lute,4+.031f*i,h[i],1.53f,.089f,.39f);
            }
            if (verse != 1)
            {
                Phrase(Sun[n],n%8 < 4 ? Reed : Flute,.194f,.12f);
                if (verse == 2) Phrase(Salt[n],Dulcimer,.095f,-.42f);
                Note(Shaker,4,52,1,.089f,.51f);
                Note(Rim,2,51,1.2f,.091f,.27f);
                Note(Drum,0,52,2,.131f);
            }
            else
            {
                Phrase(Salt[n],Lute,.198f,.25f);
                Note(Dulcimer,1,h[3]+12,3.77f,.105f,-.18f);
                Note(Dulcimer,4,h[2]+12,2.86f,.084f,-.18f);
            }
            if (n >= 8 || verse == 1) Pad(h,.063f);
        }

        // Chiming Wilds — B minor with long breaths between the stone and crystal responses.
        private static readonly int[][] Pines = { Bm,G7,Em,Fm,Bm,G,ASus,Fm,Em,G,Bm,A9,Em7,DThird,G,F };
        private static readonly string[] Glow =
        {
            "f---.de-", "b--ag---", "e----.g-", "a--.fe--", "d--.fb--", "g-----..", "a--b-D-a", "f----...",
            "g---.eg-", "b----ag-", "f-b-D--b", "C----...", "b-ag---e", "f--a-d--", "g---.def", "f-------"
        };

        private void Fireflies(int bar)
        {
            int[] h = Pines[bar%16];
            Note(Bass,0,h[0],6.7f,.194f);
            Pad(h,.109f);
            if (bar >= 16 || bar%8 < 5)
                Phrase(Glow[bar%16],bar < 8 ? Lute : Flute,.158f,-.14f);
            for (int i = 0; i < 3; i++)
            {
                Note(Lute,i*3,h[i+1],4.2f,.121f,.33f);
                if ((bar+i)%3 == 1) Note(Dulcimer,1+i*3,h[3-i]+12,4.8f,.124f,.52f);
            }
            Note(Drum,0,47,3,.164f);
            Note(Drum,5,52,2,.079f);
            Note(Rim,3,43,1,.076f,-.24f);
            if (bar < 16) return;
            Note(Rim,6,45,2,.091f);
            Note(Shaker,7,42,1,.078f,-.52f);
            Note(Lute,4,h[1]+12,2.8f,.09f,-.54f);
        }

        // Starfall Vault — an inversion of the island call over a driving eighth-note ostinato.
        private static readonly int[][] Stars = { Bm,Bm,G,A,Bm,G7,Em,F,Bm,A9,G,DThird,Em7,G,ASus,F };
        private static readonly string[] Halo =
        {
            "b--.f-b-", "D--Cab--", "g--.db--", "a-----..", "f--ab-D-", "b--ag---", "g-e-b-g-", "f-----..",
            "D--b-f-b", "C--a-e-a", "b---.g-d", "a-----..", "b-ag-e-g", "b-D-b-g-", "a--e-a--", "f-------"
        };
        private static readonly int[] Chase = { 1,2,1,3,1,2,3,2 };

        private void Meteor(int bar)
        {
            int[] h = Stars[bar%16];
            float strength = bar is >= 16 and < 20 ? .36f : 1;
            Note(Bass,0,h[0]-12,2.94f,.193f);
            Note(Bass,3,h[0],2.72f,.169f);
            Note(Bass,6,h[0],1.97f,.123f);
            Pad(h,.137f);
            for (int i = 0; i < 8; i++)
            {
                Note(Lute,i,h[Chase[i]],1.56f,i%3 == 0 ? .143f : .109f,i%2 == 0 ? .42f : -.42f);
                if (i%2 != 0) Note(Shaker,i,48,1,.083f*strength,.54f);
            }
            Note(Drum,0,48,3,.283f*strength);
            Note(Drum,3,50,2,.177f*strength);
            Note(Drum,6,44,2,.181f*strength);
            Note(Rim,4,44,1.5f,.195f*strength);
            if (bar%4 == 3) Note(Rim,7,47,1,.137f*strength);
            Phrase(Halo[bar%16],bar < 16 ? Reed : Flute,.186f,-.11f);
            if (bar >= 16 || bar%4 == 0)
                Note(Dulcimer,1,h[3]+12,5.8f,.157f,.36f);
        }
    }
}
