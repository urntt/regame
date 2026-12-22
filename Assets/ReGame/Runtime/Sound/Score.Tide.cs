using static ReGame.Voice;

namespace ReGame
{
    internal sealed partial class Score
    {
        // Tideforge — three beats of three against a 2+2+2+3 mechanical ostinato.
        private static readonly int[][] Locks = { Em,Bm,G,Fm,Em7,G,ASus,F,Bm,DThird,Em7,A,G,Fm,Em,F };
        private static readonly string[] Undertow =
        {
            "b---.g-e-", "f---.d-ef", "g--b-a-g-", "a--.fe-f-", "g--.b-D--", "b---.ga-b", "C--D-C-a-", "f----.f-a",
            "b--D-C-b-", "a--.f-d--", "g--b-ag-e", "a----.e-d", "b--g-b-D-", "C----.a-f", "e--fg-e-b", "f--------"
        };
        private static readonly int[] Pistons = { 1,3,2,1,3,2,1,2,3 };

        private void Cataract(int bar)
        {
            int n = bar%16;
            int[] h = Locks[n];
            bool lull = bar is >= 16 and < 20;
            float drum = lull ? .32f : 1;
            Pad(h,lull ? .13f : .088f);
            Note(Bass,0,h[0]-12,4.1f,.23f);
            Note(Bass,6,h[0],2.94f,.174f);
            Note(Drum,0,42,3.2f,.24f*drum);
            Note(Drum,6,50,2.82f,.2f*drum);
            Note(Rim,3,44,2.71f,.16f*drum,.23f);
            if (n%2 == 1) Note(Rim,8,51,1.54f,.104f*drum,.32f);
            for (int i = 0; i < 9; i++)
            {
                if (!lull || i%3 == 0)
                    Note(Lute,i,h[Pistons[i]],1.77f,i%2 == 0 ? .124f : .078f,i%2 == 0 ? -.42f : .42f);
                if (i%3 == 2) Note(Shaker,i,45,1.5f,.074f*drum,-.26f);
            }
            Phrase(Undertow[n],bar < 8 ? Dulcimer : bar < 16 ? Reed : Flute,.194f,-.14f);
            if (bar >= 16)
            {
                Note(Dulcimer,0,h[3]+12,5.47f,.132f,.38f);
                Note(Dulcimer,4,h[2]+12,4.38f,.094f,.35f);
            }
        }
    }
}
