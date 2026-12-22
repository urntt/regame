using System;
using System.Collections.Generic;
using System.IO;
using ReGame.Core;

namespace ReGame.Tests
{
    internal static partial class RuleCases
    {
        private static void PrismPaths()
        {
            Eq(Enum.GetValues(typeof(ClockSite)).Length,PrismBoard.Count);
            int[] solutions = { 11,229,13924 };
            int[] lengths = { 9,23,46 };
            int[] unique = { 1,1,2 };
            var path = new List<int>();
            var stars = new HashSet<int>();
            for (int i = 0; i < PrismBoard.Count; i++)
            {
                var board = PrismBoard.For((ClockSite)i);
                Eq(board.Size*board.Size,board.Length);
                Assert(board.Trace(solutions[i],path).Complete);
                Eq(lengths[i],path.Count);
                int solved = 0;
                for (int turns = 0; turns < 1 << board.Mirrors; turns++)
                {
                    var trace = board.Trace(turns,path);
                    Eq(board.SourceRow*board.Size,path[0]);
                    Assert(path.Count <= 2*board.Length);
                    stars.Clear();
                    int prev = -1;
                    foreach (int cell in path)
                    {
                        Assert(trace.Lit(cell));
                        if (prev >= 0)
                            Eq(1,Math.Abs(prev%board.Size-cell%board.Size)+Math.Abs(prev/board.Size-cell/board.Size));
                        if (board.Tile(cell,turns) == '*') stars.Add(cell);
                        Assert(board.Tile(cell,turns) != '#');
                        prev = cell;
                    }
                    Eq(stars.Count,trace.Stars);
                    Eq(stars.Count == board.Stars && trace.X == board.Size && trace.Y == board.TargetRow,trace.Complete);
                    if (trace.Complete) solved++;
                    if (trace.Stop == BeamStop.Wall) Eq('#',board.Tile(trace.Y*board.Size+trace.X,turns));
                }
                Eq(unique[i],solved);
            }
            Eq(BeamStop.MissingStars,PrismBoard.For(ClockSite.Quarry).Trace(0).Stop);
        }

        private static void AllHintsTerminate()
        {
            for (int i = 0; i < PrismBoard.Count; i++)
            {
                var board = PrismBoard.For((ClockSite)i);
                for (int start = 0; start < 1 << board.Mirrors; start++)
                {
                    int bits = start, left = board.Mirrors;
                    var beam = board.Trace(bits);
                    while (!beam.Complete)
                    {
                        Assert(left-- > 0 && board.Mirror(beam.Hint) && beam.Lit(beam.Hint));
                        int next = board.Turn(bits,beam.Hint);
                        Eq(bits,board.Turn(next,beam.Hint));
                        bits = next;
                        beam = board.Trace(bits);
                    }
                    Eq(-1,beam.Hint);
                }
            }
        }

        private static void MirrorPermissions()
        {
            var a = new Adventure(Start);
            var board = PrismBoard.For(ClockSite.Camp);
            int cell = board.Trace(0).Hint;
            Eq(Result.Locked,a.RotateMirror(ClockSite.Camp,Region.Wilds,cell));
            a.Visit(Region.Wilds);
            int revision = a.Revision;
            Eq(Result.Locked,a.RotateMirror(ClockSite.Camp,Region.Harbor,cell));
            Eq(Result.Invalid,a.RotateMirror((ClockSite)(-1),Region.Wilds,cell));
            foreach (int invalid in new[] { -1,0,board.Length,int.MaxValue })
            {
                Eq(Result.Invalid,a.RotateMirror(ClockSite.Camp,Region.Wilds,invalid));
                Eq(0,board.Turn(0,invalid));
            }
            Eq(Result.Ok,a.ResetMirrors(ClockSite.Camp,Region.Wilds));
            Eq(revision,a.Revision);
            Eq(Result.Ok,a.RotateMirror(ClockSite.Camp,Region.Wilds,cell));
            var p = a.Snapshot(Start);
            var b = new Adventure(p);
            p.Dials[1] = 0;
            Eq(board.Turn(0,cell),b.Turns(ClockSite.Camp));
            Eq(Result.Locked,a.ResetMirrors(ClockSite.Camp,Region.Home));
            Eq(Result.Ok,a.ResetMirrors(ClockSite.Camp,Region.Wilds));
            Eq(revision+2,a.Revision);
            Eq(0,a.Turns(ClockSite.Camp));
            Assert(b.Turns(ClockSite.Camp) != 0);
        }

        private static void RepairClock(Adventure a, ClockSite site)
        {
            var board = PrismBoard.For(site);
            for (int i = 0; i < board.Mirrors && !a.Repaired(site); i++)
                Eq(Result.Ok,a.RotateMirror(site,board.Region,board.Trace(a.Turns(site)).Hint));
            Assert(a.Repaired(site));
        }

        private static void LanternSequence()
        {
            var a = new Adventure(Start);
            a.Visit(Region.Wilds);
            a.Visit(Region.Harbor);
            int coins = a.Coins;
            foreach (var site in new[] { ClockSite.Quarry,ClockSite.Tower,ClockSite.Camp })
            {
                Eq(Result.Locked,a.SetLanterns(Region.Harbor,true));
                int count = a.RepairedClocks;
                RepairClock(a,site);
                Eq(count+1,a.RepairedClocks);
                var board = PrismBoard.For(site);
                Eq(Result.AlreadyOwned,a.RotateMirror(site,board.Region,board.Trace(0).Hint));
                Eq(Result.AlreadyOwned,a.ResetMirrors(site,board.Region));
                a = new Adventure(a.Snapshot(Start));
            }
            Eq(Result.Locked,a.SetLanterns(Region.Home,true));
            Eq(Result.Locked,a.SetLanterns(Region.Harbor,false));
            Eq(Result.Ok,a.SetLanterns(Region.Harbor,true));
            int revision = a.Revision;
            Eq(Result.Ok,a.SetLanterns(Region.Harbor,true));
            Eq(revision,a.Revision);
            var b = new Adventure(a.Snapshot(Start));
            Eq(HarborLight.Lanterns,b.Harbor);
            Eq(Result.Ok,b.SetLanterns(Region.Harbor,false));
            Eq(HarborLight.Sunset,b.Harbor);
            Eq(PrismBoard.Count,b.RepairedClocks);
            Eq(coins,b.Coins);
        }

        private static void InvalidClockwork()
        {
            var p = new Adventure(Start).Snapshot(Start);
            p.Dials[0] = 1;
            Assert(!p.IsValid());
            p.Visited |= 1 << (int)Region.Harbor;
            Assert(p.IsValid());
            p.Harbor = HarborLight.Lanterns;
            Assert(!p.IsValid());
            p.Harbor = (HarborLight)(-1);
            Assert(!p.IsValid());
            p.Harbor = HarborLight.Waiting;
            p.Dials[0] = 1 << PrismBoard.For(ClockSite.Tower).Mirrors;
            Assert(!p.IsValid());
            p.Dials[0] = -1;
            Assert(!p.IsValid());
            p.Dials = new int[1];
            Assert(!p.IsValid());
            p.Dials = null;
            Assert(!p.IsValid());
        }

        public static void MigrateClocks(Func<Profile,string> encode, Func<string,Profile> decode)
        {
            string root = Path.Combine(Path.GetTempPath(),"Windrest-clocks-"+Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(root);
                var first = new Adventure(Start);
                first.Visit(Region.Harbor);
                first.Visit(Region.Wilds);
                first.Land(Fly(SkyRoute.Sunrise,true,true));
                var p = first.Snapshot(Start);
                UseLegacyShape(p,6);
                p.Dials = null;
                p.Harbor = HarborLight.Lanterns;
                string old = encode(p);
                File.WriteAllText(Path.Combine(root,"island.json"),old);
                var store = new IslandStore(root,encode,decode);
                Eq(LoadState.Ready,store.Load(out var migrated));
                var a = new Adventure(migrated);
                Eq(HarborLight.Waiting,a.Harbor);
                Eq(0,a.RepairedClocks);
                Eq(1,a.Progress(Stamp.Courier).Current);
                Eq(0,a.Progress(Stamp.Festival).Current);
                RepairClock(a,ClockSite.Quarry);
                int hint = PrismBoard.For(ClockSite.Tower).Trace(0).Hint;
                Eq(Result.Ok,a.RotateMirror(ClockSite.Tower,Region.Harbor,hint));
                store.Save(a.Snapshot(Start+60));
                Eq(LoadState.Ready,store.Load(out var saved));
                var b = new Adventure(saved);
                Eq(Medal.Gold,b.Record(SkyRoute.Sunrise).Medal);
                Eq(1,b.RepairedClocks);
                Eq(a.Turns(ClockSite.Tower),b.Turns(ClockSite.Tower));
                string[] copies = Directory.GetFiles(root,"*.v6-*");
                Eq(1,copies.Length);
                Eq(old,File.ReadAllText(copies[0]));
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root,true);
            }
        }
    }
}
