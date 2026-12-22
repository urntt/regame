using System;
using System.Collections.Generic;

namespace ReGame.Core
{
    // Persisted in this order. A bit denotes a quarter turn from the starting orientation.
    public enum ClockSite { Tower, Camp, Quarry }
    public enum HarborLight { Waiting, Lanterns, Sunset }
    public enum BeamStop { Edge, Wall, MissingStars, Complete }

    public readonly struct BeamTrace
    {
        public readonly BeamStop Stop;
        public readonly int X, Y, Stars, Hint;
        private readonly ulong lit;
        public bool Complete => Stop == BeamStop.Complete;
        public bool Lit(int cell) => (uint)cell < 64 && (lit & 1UL << cell) != 0;

        internal BeamTrace(BeamStop stop, int x, int y, int stars, ulong lit, int hint)
        {
            Stop = stop;
            X = x;
            Y = y;
            Stars = stars;
            this.lit = lit;
            Hint = stop == BeamStop.Complete ? -1 : hint;
        }
    }

    /// <summary>Stable row-major clockwork layouts. Slashes describe a complete path before scrambling.</summary>
    public sealed class PrismBoard
    {
        private static readonly PrismBoard[] Boards =
        {
            new PrismBoard(Region.Harbor,3,3,0b1011,
                "..#..",
                "./*\\.",
                ".*...",
                "./#\\.",
                "..#.."),
            new PrismBoard(Region.Wilds,2,1,0b11100101,
                "./.*\\.",
                ".*#../",
                "..../.",
                "..#..*",
                "..././",
                ".\\*/.#"),
            new PrismBoard(Region.Wilds,5,4,0b11011001100100,
                "/..*.\\.",
                "././..\\",
                "*./*\\..",
                "\\.*/...",
                ".#..\\./",
                "...../.",
                ".#\\.*./")
        };
        public static int Count => Boards.Length;
        public static PrismBoard For(ClockSite site) => Boards[(int)site];

        private readonly string cells;
        private readonly int[] switches;
        private readonly int scramble;
        public readonly Region Region;
        public readonly int Size, SourceRow, TargetRow, Stars, Mirrors;
        public int Length => cells.Length;

        private PrismBoard(Region region, int sourceRow, int targetRow, int scramble, params string[] rows)
        {
            Region = region;
            Size = rows.Length;
            cells = string.Concat(rows);
            SourceRow = sourceRow;
            TargetRow = targetRow;
            this.scramble = scramble;
            switches = new int[Length];
            for (int i = 0; i < Length; i++)
            {
                if (cells[i] == '*') Stars++;
                if (cells[i] == '/' || cells[i] == '\\') switches[i] = 1 << Mirrors++;
            }
        }

        public bool Valid(int turns) => (uint)turns < (1u << Mirrors);
        public bool Mirror(int cell) => (uint)cell < Length && switches[cell] != 0;
        public char Tile(int cell, int turns) => ((turns ^ scramble) & switches[cell]) == 0 ?
            cells[cell] : cells[cell] == '/' ? '\\' : '/';

        /// <summary>Also usable on a temporary practice copy. Invalid cells do not alter the board.</summary>
        public int Turn(int turns, int cell) => Mirror(cell) ? turns ^ switches[cell] : turns;

        /// <summary>Collect visited cells in travel order if requested. The final wall or border lies at (X,Y).</summary>
        public BeamTrace Trace(int turns, List<int> path = null)
        {
            path?.Clear();
            int x = 0, y = SourceRow, dx = 1, dy = 0, stars = 0, hint = -1;
            ulong lit = 0;
            // Reflection is reversible. An incoming edge ray cannot enter a closed loop, even on a double crossing.
            while ((uint)x < Size && (uint)y < Size)
            {
                int i = y*Size+x;
                char tile = Tile(i,turns);
                if (tile == '#') return new BeamTrace(BeamStop.Wall,x,y,stars,lit,hint);
                path?.Add(i);
                if (tile == '*' && (lit & 1UL << i) == 0) stars++;
                lit |= 1UL << i;
                // The first difference along the beam extends its correct prefix on every hint.
                if (hint < 0 && ((turns ^ scramble) & switches[i]) != 0) hint = i;
                if (tile == '/') (dx,dy) = (-dy,-dx);
                else if (tile == '\\') (dx,dy) = (dy,dx);
                x += dx;
                y += dy;
            }
            BeamStop stop = x != Size || y != TargetRow ? BeamStop.Edge :
                stars == Stars ? BeamStop.Complete : BeamStop.MissingStars;
            return new BeamTrace(stop,x,y,stars,lit,hint);
        }

        internal static bool Valid(int[] dials, HarborLight light, int visited)
        {
            if (dials == null || dials.Length != Count || (uint)light > (uint)HarborLight.Sunset) return false;
            for (int i = 0; i < Count; i++)
            {
                var board = Boards[i];
                if (!board.Valid(dials[i]) || (dials[i] != 0 && (visited & 1 << (int)board.Region) == 0) ||
                    (light != HarborLight.Waiting && !board.Trace(dials[i]).Complete)) return false;
            }
            return true;
        }
    }

    public sealed partial class Adventure
    {
        public int Turns(ClockSite site) => data.Dials[(int)site];
        public bool Repaired(ClockSite site) => PrismBoard.For(site).Trace(Turns(site)).Complete;
        public HarborLight Harbor => data.Harbor;
        public int RepairedClocks
        {
            get
            {
                int count = 0;
                for (int i = 0; i < PrismBoard.Count; i++) if (Repaired((ClockSite)i)) count++;
                return count;
            }
        }

        public Result RotateMirror(ClockSite site, Region region, int cell) => SetMirror(site,region,cell,false);
        public Result ResetMirrors(ClockSite site, Region region) => SetMirror(site,region,0,true);

        private Result SetMirror(ClockSite site, Region region, int cell, bool reset)
        {
            if ((uint)site >= PrismBoard.Count) return Result.Invalid;
            var board = PrismBoard.For(site);
            if (!reset && !board.Mirror(cell)) return Result.Invalid;
            if (region != board.Region || !Visited(region)) return Result.Locked;
            if (Repaired(site)) return Result.AlreadyOwned;
            int old = Turns(site);
            int next = reset ? 0 : board.Turn(old,cell);
            if (old != next)
            {
                data.Dials[(int)site] = next;
                Revision++;
            }
            return Result.Ok;
        }

        /// <summary>The first bell opens the festival. The clockmaker can then recall either sky.</summary>
        public Result SetLanterns(Region region, bool night)
        {
            if (region != Region.Harbor || RepairedClocks != PrismBoard.Count ||
                (!night && Harbor == HarborLight.Waiting)) return Result.Locked;
            var next = night ? HarborLight.Lanterns : HarborLight.Sunset;
            if (Harbor != next)
            {
                data.Harbor = next;
                Revision++;
            }
            return Result.Ok;
        }
    }
}
