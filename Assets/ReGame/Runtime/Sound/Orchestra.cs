using System;

namespace ReGame
{
    internal enum Voice { Lute, Bass, Flute, Strings, Dulcimer, Reed, Drum, Rim, Shaker }

    /// <summary>Render a short set of instruments once and resample them at each requested pitch.</summary>
    internal sealed class Orchestra
    {
        internal readonly struct Sample
        {
            public readonly int Key;
            public readonly float[] Pcm;
            public Sample(int key, Wave source) { Key = key; Pcm = source.Data; }
        }

        private readonly Sample[] samples = Make();
        public Sample this[Voice voice] => samples[(int)voice];

        private static Sample[] Make()
        {
            var bank = new Sample[Enum.GetValues(typeof(Voice)).Length];
            var w = new Wave(3);
            float hz = Wave.Pitch(62);
            w.Tone(0,2.95f,hz,.54f,5.6f);
            w.Tone(.0014f,2.89f,hz*.998f,.208f,5.4f);
            w.Tone(0,2.42f,hz*2.001f,.26f,6);
            w.Tone(0,1.8f,hz*3.002f,.129f,7);
            w.Tone(0,1.73f,hz*4.01f,.108f,8);
            w.Tone(0,.68f,hz*5.029f,.049f,8);
            w.Tone(0,.82f,hz*7.031f,.038f,9);
            w.Air(0,.073f,750,3761,.202f,6);
            bank[(int)Voice.Lute] = new Sample(62,w);

            w = new Wave(3.4f);
            hz = Wave.Pitch(43);
            w.Tone(0,3.31f,hz,.63f,4,0,.014f);
            w.Tone(.006f,2.6f,hz*2,.278f,5,0,.019f);
            w.Tone(.002f,2.1f,hz*2.996f,.091f,5);
            w.Tone(0,.055f,hz*1.32f,.14f,5,hz);
            w.Air(0,.168f,234,1124,.24f,5);
            bank[(int)Voice.Bass] = new Sample(43,w);

            w = new Wave(5);
            hz = Wave.Pitch(71);
            w.Air(0,4.97f,1570,4130,.047f,.83f,.064f,.35f);
            w.Air(.012f,.3f,1168,4166,.118f,5,.029f);
            w.Tone(.003f,4.98f,hz,.53f,.85f,0,.071f,.31f,.0034f);
            w.Tone(.011f,4.96f,hz*2,.089f,1.14f,0,.106f,.32f,.0034f);
            w.Tone(.016f,4.95f,hz*3,.052f,1.86f,0,.133f,.32f,.0034f);
            w.Tone(.006f,4.92f,hz*4,.026f,1.76f,0,.107f,.32f,.0034f);
            bank[(int)Voice.Flute] = new Sample(71,w);

            w = new Wave(7);
            hz = Wave.Pitch(59);
            for (int player = -1; player <= 1; player++)
            {
                float tuning = hz*(1+player*.0039f);
                float onset = (player+1)*.017f;
                for (int h = 1; h <= 7; h++)
                    w.Tone(onset,6.95f,tuning*h,.145f/(h*h*.21f+.79f),.7f,0,
                        .32f+onset,.76f,.0026f+player*.0009f);
            }
            bank[(int)Voice.Strings] = new Sample(59,w);

            w = new Wave(3.1f);
            w.Chime(0,74,.444f,3.05f);
            w.Tone(0,1.2f,Wave.Pitch(74)*.5f,.174f);
            bank[(int)Voice.Dulcimer] = new Sample(74,w);

            w = new Wave(4.7f);
            hz = Wave.Pitch(66);
            w.Tone(0,4.68f,hz,.472f,1.48f,0,.058f,.27f,.0022f);
            w.Tone(.004f,4.62f,hz*2,.091f,1.53f,0,.088f,.27f,.0022f);
            w.Tone(.003f,4.64f,hz*3,.134f,1.68f,0,.063f,.27f,.0022f);
            w.Tone(.004f,4.57f,hz*5,.059f,1.92f,0,.051f,.27f,.0022f);
            w.Tone(0,4.62f,hz*7,.028f,2.2f,0,.049f,.27f,.0022f);
            w.Air(0,.41f,1312,3863,.084f,6,.022f);
            bank[(int)Voice.Reed] = new Sample(66,w);

            w = new Wave(.87f);
            w.Tone(0,.64f,90,.57f,6,48);
            w.Tone(0,.21f,163,.33f,5,50);
            w.Air(0,.32f,110,2130,.42f,6);
            bank[(int)Voice.Drum] = new Sample(48,w);

            w = new Wave(.43f);
            w.Tone(0,.164f,337,.202f,7,165);
            w.Air(.002f,.268f,538,4571,.67f,6);
            w.Air(.021f,.261f,392,2954,.36f,6);
            bank[(int)Voice.Rim] = new Sample(48,w);

            w = new Wave(.27f);
            w.Air(0,.268f,3914,8618,.76f,4,.017f);
            bank[(int)Voice.Shaker] = new Sample(48,w);
            return bank;
        }
    }
}
