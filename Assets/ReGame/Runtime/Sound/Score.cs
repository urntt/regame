using System;
using System.Threading;
using ReGame.Core;
using static ReGame.Voice;

namespace ReGame
{
    /// <summary>One stereo region loop. Rendering uses private memory and may be cancelled between bars.</summary>
    internal sealed partial class Score
    {
        private static readonly Lazy<Orchestra> Instruments = new Lazy<Orchestra>(() => new Orchestra());
        private readonly Orchestra bank = Instruments.Value;
        private readonly int steps, bars;
        private readonly float unit;
        private readonly float[] samples;
        private int offset;
        private readonly Random human = new Random(9123);

        private Score(float bpm, int steps, int bars)
        {
            this.steps = steps;
            this.bars = bars;
            unit = 30/bpm;
            samples = new float[2*(int)Math.Round(Wave.Rate*unit*steps*bars)];
        }

        public static float[] Render(Region zone, CancellationToken stop)
        {
            var sheet = zone switch
            {
                Region.Home => new Score(98,6,48),
                Region.Wilds => new Score(94,8,32),
                Region.Tideforge => new Score(141,9,32),
                Region.Harbor => new Score(119,6,48),
                _ => new Score(133,8,32)
            };
            for (int i = 0; i < sheet.bars; i++)
            {
                stop.ThrowIfCancellationRequested();
                sheet.offset = i*sheet.steps;
                switch (zone)
                {
                    case Region.Home: sheet.Breeze(i); break;
                    case Region.Harbor: sheet.Waltz(i); break;
                    case Region.Wilds: sheet.Fireflies(i); break;
                    case Region.Tideforge: sheet.Cataract(i); break;
                    case Region.Vault: sheet.Meteor(i); break;
                }
            }
            stop.ThrowIfCancellationRequested();
            sheet.Hall();
            return sheet.samples;
        }

        private void Note(Voice voice, float step, int note, float length, float gain, float pan = 0)
        {
            if (gain <= 0) return;
            var source = bank[voice];
            float[] pcm = source.Pcm;
            float rate = (float)Math.Pow(2,(note-source.Key)/12.0);
            float seconds = unit*(offset+step)+(float)human.NextDouble()*.012f;
            int start = (int)(seconds*Wave.Rate);
            int count = Math.Min((int)(length*unit*Wave.Rate),(int)((pcm.Length-2)/rate));
            int release = Math.Min(count/2,voice == Strings ? Wave.Rate/3 : Wave.Rate/11);
            float level = gain*(.92f+.16f*(float)human.NextDouble());
            float left = level*(float)Math.Sqrt(1-pan);
            float right = level*(float)Math.Sqrt(1+pan);
            int dest = 2*start;
            for (int i = 0; i < count; i++)
            {
                if (dest >= samples.Length) dest -= samples.Length;
                float p = i*rate;
                int j = (int)p;
                float value = pcm[j]+(pcm[j+1]-pcm[j])*(p-j);
                if (i >= count-release) value *= (count-i-1)/(float)release;
                samples[dest++] += value*left;
                samples[dest++] += value*right;
            }
        }

        // Letters are eighth-note onsets in the key of D. Upper case is the next octave.
        // A dash ties the preceding note and a dot rests for an eighth.
        private void Phrase(string line, Voice lead, float level, float pan = 0, int transpose = 0)
        {
            if (line.Length != steps) throw new ArgumentException("Wrong number of beats in: " + line);
            for (int i = 0; i < steps; i++)
            {
                if (line[i] == '.') continue;
                int pitch = char.ToLowerInvariant(line[i]) switch
                {
                    'c' => 61, 'd' => 62, 'e' => 64, 'f' => 66, 'g' => 67, 'a' => 69, 'b' => 71,
                    _ => throw new ArgumentException("Unknown note in: " + line)
                };
                if (char.IsUpper(line[i])) pitch += 12;
                int end = i+1;
                while (end < steps && line[end] == '-') end++;
                float duration = end-i+.18f;
                Note(lead,i,pitch+transpose,duration,level*(i == 0 ? 1 : .87f),pan);
                if (lead == Flute || lead == Reed)
                    Note(Lute,i+.06f,pitch-12+transpose,duration+.7f,level*.24f,-pan-.18f);
                i = end-1;
            }
        }

        private void Pad(int[] chord, float gain)
        {
            Note(Strings,0,chord[1],steps+1,gain,-.54f);
            Note(Strings,.08f,chord[2],steps+1,gain,.51f);
            Note(Strings,.2f,chord[3],steps+.95f,gain*.74f,.16f);
        }

        // A few diffuse, filtered early reflections and a quieter tempo-locked tail.
        // Wrap the delay lines across the seam so there is no silent gap at loop boundaries.
        private void Hall()
        {
            void Echo(float seconds, float amount, bool cross)
            {
                int delay = 2*(int)(seconds*Wave.Rate);
                int read = samples.Length-delay;
                float l = 0, r = 0;
                for (int j = 0; j < samples.Length; j += 2)
                {
                    l += .42f*(samples[read+(cross ? 1 : 0)]-l);
                    r += .42f*(samples[read+(cross ? 0 : 1)]-r);
                    samples[j] += amount*l;
                    samples[j+1] += amount*r;
                    read += 2;
                    if (read >= samples.Length) read = 0;
                }
            }

            Echo(.0473f,.148f,true);
            Echo(.0819f,.137f,false);
            Echo(.121f,.125f,true);
            Echo(unit*1.49f,.184f,true);
            double sum = 0;
            float peak = 0;
            foreach (float value in samples)
            {
                peak = Math.Max(peak,Math.Abs(value));
                sum += value*value;
            }
            if (peak < .01f) throw new InvalidOperationException("Empty score.");
            float scale = Math.Min(.55f/peak,.083f/(float)Math.Sqrt(sum/samples.Length));
            for (int i = 0; i < samples.Length; i++) samples[i] *= scale;

            // Smooth the wrap of the feedback filters without trimming a beat.
            for (int i = 0; i < 192; i += 2)
            {
                float f = 1-i/192f;
                samples[i] += (samples[samples.Length-2]-samples[i])*f;
                samples[i+1] += (samples[samples.Length-1]-samples[i+1])*f;
            }
        }
    }
}
