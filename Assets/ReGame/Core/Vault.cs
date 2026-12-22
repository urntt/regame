using System;

namespace ReGame.Core
{
    /// <summary>Active play time from the altar threshold through the finishing blow, in hundredths of a second.</summary>
    public readonly struct VaultFinish
    {
        public readonly bool Eclipse;
        public readonly int Time;
        public int Hearts => Eclipse ? 2 : 1;

        public VaultFinish(bool eclipse, int time)
        {
            Eclipse = eclipse;
            Time = time;
        }

        public static int Measure(double seconds) => seconds > 0 && !double.IsInfinity(seconds)
            ? (int)Math.Min(int.MaxValue, Math.Max(1, Math.Round(seconds*100))) : 0;
    }

    public sealed partial class Adventure
    {
        public bool VaultCleared => VaultOpen && Defeated(Beast.Warden) > 0;
        public bool EclipseOpen => VaultCleared;
        public int Clears(bool eclipse) => eclipse ? data.Eclipses : Defeated(Beast.Warden)-data.Eclipses;
        public int BestTime(bool eclipse) => eclipse ? data.BestEclipse : data.BestVault;

        private void RecordWin(VaultFinish finish)
        {
            int best = BestTime(finish.Eclipse);
            if (finish.Eclipse) data.Eclipses++;
            if (best > 0 && finish.Time >= best) return;
            if (finish.Eclipse) data.BestEclipse = finish.Time;
            else data.BestVault = finish.Time;
        }
    }
}
