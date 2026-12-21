using System;
using System.Collections.Generic;

namespace ReGame.Core
{
    // Stable bit positions in the island file. Append new entries without changing the old positions.
    public enum Chime { Mill, Grove, Bluff, Pier, Clock, Camp, Quarry, Ruins }

    /// <summary>Eight landmarks and a cosmetic companion, independent of the combat milestones.</summary>
    public static class WindChimes
    {
        public static readonly IReadOnlyList<Chime> All = Array.AsReadOnly((Chime[])Enum.GetValues(typeof(Chime)));
        internal static int FullSet => (1 << All.Count)-1;

        public static Region Island(Chime chime) => chime switch
        {
            Chime.Mill or Chime.Grove or Chime.Bluff => Region.Home,
            Chime.Pier or Chime.Clock => Region.Harbor,
            Chime.Camp or Chime.Quarry or Chime.Ruins => Region.Wilds,
            _ => throw new ArgumentOutOfRangeException(nameof(chime))
        };

        internal static bool Valid(int bits, bool joined, bool resting) =>
            (bits & ~FullSet) == 0 && (!joined || bits == FullSet) && (!resting || joined);
    }

    public sealed partial class Adventure
    {
        public bool HasChime(Chime chime) =>
            (uint)chime < WindChimes.All.Count && (data.Chimes & (1 << (int)chime)) != 0;

        public int ChimeCount
        {
            get
            {
                int count = 0;
                for (int i = data.Chimes; i != 0; i &= i-1) count++;
                return count;
            }
        }

        public bool SongComplete => data.Chimes == WindChimes.FullSet;
        public bool HasRay => data.RayJoined;
        public bool RayFollowing => HasRay && !data.RayResting;

        public Result Ring(Chime chime, Region region)
        {
            if ((uint)chime >= WindChimes.All.Count || WindChimes.Island(chime) != region) return Result.Invalid;
            if (HasChime(chime)) return Result.AlreadyOwned;
            data.Chimes |= 1 << (int)chime;
            Revision++;
            return Result.Ok;
        }

        public Result WelcomeRay()
        {
            if (!SongComplete) return Result.Locked;
            if (HasRay) return Result.AlreadyOwned;
            data.RayJoined = true;
            Revision++;
            return Result.Ok;
        }

        public Result ToggleRay()
        {
            if (!HasRay) return Result.Locked;
            data.RayResting = !data.RayResting;
            Revision++;
            return Result.Ok;
        }
    }
}
