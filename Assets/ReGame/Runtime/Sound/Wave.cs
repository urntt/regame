using System;

namespace ReGame
{
    /// <summary>Mono synthesis buffer. All offsets and envelopes are in seconds. No engine calls on worker threads.</summary>
    internal sealed class Wave
    {
        public const int Rate = 24000;
        private const int Cycle = 4096;
        private static readonly float[] Sine = Table();
        public readonly float[] Data;
        private uint random = 3105839103;

        public Wave(float duration) => Data = new float[(int)Math.Ceiling(duration*Rate)];

        private static float[] Table()
        {
            var sine = new float[Cycle];
            for (int i = 0; i < Cycle; i++) sine[i] = (float)Math.Sin(i*(2*Math.PI/Cycle));
            return sine;
        }

        public static float Pitch(int note) => 440*(float)Math.Pow(2,(note-69)/12.0);

        public void Tone(float at, float length, float hz, float gain, float decay = 4, float to = 0,
            float attack = .003f, float release = .042f, float vibrato = 0)
        {
            int start = (int)(at*Rate);
            int count = Math.Min(Data.Length-start,(int)(length*Rate));
            if (count <= 1) return;
            float up = 1/Math.Max(1,Rate*attack);
            float down = 1/Math.Max(1,Rate*release);
            float damping = (float)Math.Exp(-decay/count);
            float step = hz*Cycle/Rate;
            float sweep = (to > 0 ? (to-hz)*Cycle/Rate : 0)/count;
            float phase = 0;
            for (int i = 0; i < count; i++)
            {
                float envelope = Math.Min(1,Math.Min(i*up,(count-1-i)*down));
                Data[start+i] += gain*envelope*Sine[(int)phase];
                phase += step + (vibrato == 0 ? 0 : step*vibrato*Sine[(int)(i*(5.17f*Cycle/Rate)) & (Cycle-1)]);
                if (phase >= Cycle) phase -= Cycle;
                step += sweep;
                gain *= damping;
            }
        }

        // Two poles attenuate harsh treble. Subtract a slower low pass for a band of air or grit.
        public void Air(float at, float length, float low, float high, float gain, float decay = 4,
            float attack = .003f, float release = .04f)
        {
            int start = (int)(at*Rate);
            int count = Math.Min(Data.Length-start,(int)(length*Rate));
            if (count <= 1) return;
            float up = 1/Math.Max(1,Rate*attack);
            float down = 1/Math.Max(1,Rate*release);
            float top = 1-(float)Math.Exp(-2*Math.PI*high/Rate);
            float bass = 1-(float)Math.Exp(-2*Math.PI*low/Rate);
            float damping = (float)Math.Exp(-decay/count);
            float a = 0, b = 0, c = 0;
            for (int i = 0; i < count; i++)
            {
                random ^= random << 13;
                random ^= random >> 17;
                random ^= random << 5;
                a += top*((int)random*(1f/2147483648f)-a);
                b += top*(a-b);
                c += bass*(b-c);
                float envelope = Math.Min(1,Math.Min(i*up,(count-1-i)*down));
                Data[start+i] += gain*envelope*(b-c);
                gain *= damping;
            }
        }

        public void Chime(float at, int note, float gain, float length = .56f)
        {
            float hz = Pitch(note);
            Tone(at,length,hz,gain);
            Tone(at,length*.91f,hz*2.005f,gain*.32f,6);
            Tone(at,length*.65f,hz*3.03f,gain*.15f,7);
            Tone(at,length*.36f,hz*4.16f,gain*.064f,6);
            Air(at,.045f,1700,5450,gain*.17f);
        }

        public void Thud(float at, float depth, float gain)
        {
            Tone(at,.12f,depth*1.65f,gain*.53f,5,depth*.69f,.001f);
            Tone(at+.006f,.19f,depth,gain*.64f,4,depth*.55f);
            Air(at,.096f,120,1840,gain*1.32f,5,.001f);
        }

        public void Limit(float peak)
        {
            float high = 0;
            for (int i = 0; i < Data.Length; i++) high = Math.Max(high,Math.Abs(Data[i]));
            if (high <= peak) return;
            for (int i = 0; i < Data.Length; i++) Data[i] *= peak/high;
        }
    }
}
