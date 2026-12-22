using System;
using System.IO;
using ReGame.Core;
using static ReGame.Core.Rules;

namespace ReGame.Tests
{
    internal static partial class RuleCases
    {
        private static void CourseGeometry()
        {
            Eq(Enum.GetValues(typeof(SkyRoute)).Length,FlightCourse.Count);
            for (int i = 0; i < FlightCourse.Count; i++)
            {
                var c = FlightCourse.For((SkyRoute)i);
                float depth = 0;
                foreach (Hoop h in c.Hoops)
                {
                    Assert(h.Depth > depth && h.Radius > h.Inner && h.Inner > 0);
                    depth = h.Depth;
                    c.Center(depth,out float x,out float y);
                    Eq(h.X,x);
                    Eq(h.Y,y);
                    Eq(Crossing.Center,h.Judge(x,y));
                    Eq(Crossing.Through,h.Judge(x+.86f*h.Radius,y));
                    Eq(Crossing.Missed,h.Judge(x,y+h.Radius+.01f));
                }
                Eq(c.Distance,depth);
                Assert(c.GoldTime < c.SilverTime && c.BronzeHits < c.SilverHits && c.SilverHits < c.GoldHits);
            }
        }

        private static void FlightClock()
        {
            Flight Playback(int rate)
            {
                var run = new Flight(SkyRoute.Sunrise);
                for (int i = 0; i < 120*rate && !run.Finished; i++)
                {
                    int segment = i/rate;
                    var input = new Rudder(segment%5-2,segment%3-1,segment%4 == 2);
                    run.Advance(input,1d/rate);
                }
                Assert(run.Finished);
                return run;
            }
            Flight baseline = Playback(60);
            foreach (var rate in new[] { 24, 30, 120, 144 })
            {
                var f = Playback(rate);
                Eq(baseline.Time,f.Time);
                Eq(baseline.Total,f.Total);
                Eq(baseline.Charge,f.Charge);
                Eq(baseline.Hits,f.Hits);
                Eq(baseline.X,f.X);
                Eq(baseline.Y,f.Y);
            }
        }

        private static void FlightBoundaries()
        {
            var f = new Flight(SkyRoute.Gorge);
            f.Advance(default,double.NaN);
            f.Advance(default,-3);
            f.Advance(default,double.PositiveInfinity);
            Eq(0,f.Time);
            f.Advance(new Rudder(float.NaN,float.NaN,false),30);
            Eq(25,f.Time);
            Eq(0f,f.X);
            Eq(0f,f.Y);
            for (int i = 0; i < 600 && !f.Finished; i++)
            {
                f.Advance(new Rudder(2,-3,true),.25);
                f.Course.Center(f.Depth,out float x,out float y);
                Assert(Math.Abs(x-f.X) <= FlightCourse.HalfWidth+.01f && Math.Abs(y-f.Y) <= FlightCourse.HalfHeight+.01f);
                Assert(f.Charge >= 0 && f.Charge <= Flight.FullCharge);
            }
            Assert(f.Finished);
            Eq(f.Course.Distance,f.Depth);
            Eq(f.Course.Length,f.Misses+f.Hits);
            Eq(0f,f.Charge);
            int final = f.Total;
            f.Advance(default,.25);
            Eq(final,f.Total);
        }

        // Steering from the current hoop only. The controller can issue the same digital axes as a player.
        private static Flight Fly(SkyRoute route, bool steer, bool boost, int delay = 0)
        {
            var f = new Flight(route);
            static int Axis(float delta) => Math.Abs(delta) < .67f ? 0 : Math.Sign(delta);
            for (int i = 0; i < 120*60 && !f.Finished; i++)
            {
                Hoop g = f.Course.Hoops[f.Passed];
                bool control = steer && f.Passed >= delay;
                int horizontal = control ? Axis(g.X-f.X-f.Side*.17f) : 0;
                int vertical = control ? Axis(g.Y-f.Y-f.Climb*.18f) : 0;
                float scale = horizontal*vertical == 0 ? 1 : 1/(float)Math.Sqrt(2);
                f.Advance(new Rudder(horizontal*scale,vertical*scale,boost),1d/60);
            }
            Assert(f.Finished);
            return f;
        }

        private static void PilotGrades()
        {
            foreach (SkyRoute route in Enum.GetValues(typeof(SkyRoute)))
            {
                var c = FlightCourse.For(route);
                Eq(Medal.None,c.Award(c.BronzeHits-1,c.GoldTime));
                Eq(Medal.Bronze,c.Award(c.BronzeHits,c.SilverTime+3500));
                Eq(Medal.Silver,c.Award(c.GoldHits,c.GoldTime+1));
                Eq(Medal.Gold,c.Award(c.GoldHits,c.GoldTime));
                Eq(Medal.None,Fly(route,false,false).Award);
                Eq(Medal.None,Fly(route,false,true).Award);
                var expert = Fly(route,true,true);
                Assert(expert.Award == Medal.Gold,$"{route} got {expert.Hits}/{c.Length} in {expert.Total}");
                Assert(expert.Centers > c.SilverHits);
                Assert(expert.Longest > 10);
                var plain = Fly(route,true,false);
                Assert(plain.Time > expert.Time && plain.Misses == 0);
                Assert(plain.Award == Medal.Silver,
                    $"{route}: no misses at cruise should qualify for silver ({plain.Time} vs {c.SilverTime})");
            }
        }

        private static void FlightRecords()
        {
            var a = new Adventure(Start);
            var fast = Fly(SkyRoute.Sunrise,true,true);
            Eq(Result.Locked,a.Land(fast));
            a.Visit(Region.Harbor);
            Eq(Result.Invalid,a.Land(new Flight(SkyRoute.Sunrise)));
            Eq(Result.Ok,a.Land(fast));
            Eq(Result.Invalid,a.Land(fast));
            int rev = a.Revision;
            Eq(Result.Ok,a.Land(Fly(SkyRoute.Sunrise,true,false)));
            Eq(Result.Ok,a.Land(Fly(SkyRoute.Gorge,false,false)));
            Eq(rev,a.Revision);
            Eq(fast.Total,a.Record(SkyRoute.Sunrise).Best);
            Eq(3,a.PilotRank);
            Eq(Medal.None,a.Record(SkyRoute.Gorge).Medal);
            var snapshot = a.Snapshot(Start+1);
            var restored = new Adventure(snapshot);
            snapshot.Flights[0] = default;
            Eq(Medal.Gold,restored.Record(SkyRoute.Sunrise).Medal);
            Eq(Medal.Gold,a.Record(SkyRoute.Sunrise).Medal);
        }

        private static void PilotColors()
        {
            var a = BeaconAt(BeaconStage.Lit);
            a.Visit(Region.Harbor);
            Eq(Result.Invalid,a.ChooseSail((Finish)41));
            Eq(Result.Locked,a.ChooseSail(Finish.Lagoon));
            Eq(Result.Ok,a.Land(Fly(SkyRoute.Sunrise,true,true)));
            Eq(Result.Ok,a.ChooseSail(Finish.Orchard));
            Eq(Result.Locked,a.ChooseSail(Finish.Twilight));
            Eq(Result.Ok,a.Land(Fly(SkyRoute.Gorge,true,true)));
            Eq(6,a.PilotRank);
            foreach (Finish finish in Finishes) Eq(Result.Ok,a.ChooseSail(finish));
            Eq(Finish.Hearth,a.Signal);
            var b = new Adventure(a.Snapshot(Start));
            Eq(Finish.Twilight,b.Sail);
            Eq(a.Record(SkyRoute.Gorge).Best,b.Record(SkyRoute.Gorge).Best);
            Eq(BeaconStage.Lit,b.Beacon);
        }

        private static void FlightRecovery()
        {
            var run = Fly(SkyRoute.Gorge,true,true,9);
            Eq(run.Time+run.Misses*FlightCourse.MissCost,run.Total);
            Assert(run.Misses >= 4 && run.Chain >= 5 && run.Award >= Medal.Bronze);
            var a = new Adventure(Start);
            a.Visit(Region.Harbor);
            Eq(Result.Ok,a.Land(run));
            Eq(Result.Ok,a.Land(Fly(SkyRoute.Gorge,true,true)));
            Assert(a.Record(SkyRoute.Gorge).Best < run.Total);
            Eq(Medal.Gold,a.Record(SkyRoute.Gorge).Medal);
        }

        private static void InvalidFlights()
        {
            var p = FirstWin().Snapshot(Start);
            p.Sail = Finish.Orchard;
            Assert(!p.IsValid());
            p.Sail = Finish.Hearth;
            var route = FlightCourse.For(SkyRoute.Sunrise);
            p.Flights[0] = new FlightRecord { Medal = Medal.Gold, Best = route.GoldTime, MostHits = route.Length };
            Assert(!p.IsValid());
            p.Visited |= 1<<(int)Region.Harbor;
            Assert(p.IsValid());
            p.Flights[0].MostHits = route.BronzeHits;
            Assert(!p.IsValid());
            p.Flights[0].Best = -1;
            Assert(!p.IsValid());
            p.Flights = null;
            Assert(!p.IsValid());
        }

        public static void MigrateFlights(Func<Profile,string> encode, Func<string,Profile> decode)
        {
            string root = Path.Combine(Path.GetTempPath(),"Windrest-flights-"+Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(root);
                var p = BeaconAt(BeaconStage.Lit).Snapshot(Start);
                UseLegacyShape(p,5);
                p.Flights = null;
                p.Sail = Finish.Twilight;
                p.Deliveries = 6;
                p.Signal = Finish.Twilight;
                string old = encode(p);
                File.WriteAllText(Path.Combine(root,"island.json"),old);
                var store = new IslandStore(root,encode,decode);
                Eq(LoadState.Ready,store.Load(out var migrated));
                var a = new Adventure(migrated);
                Eq(BeaconStage.Lit,a.Beacon);
                Eq(Finish.Twilight,a.Signal);
                Eq(Finish.Hearth,a.Sail);
                Eq(0,a.PilotRank);
                a.Visit(Region.Harbor);
                Eq(Result.Ok,a.Land(Fly(SkyRoute.Sunrise,true,true)));
                store.Save(a.Snapshot(Start+60));
                Eq(LoadState.Ready,store.Load(out var saved));
                Eq(Medal.Gold,saved.Flights[0].Medal);
                string[] copies = Directory.GetFiles(root,"*.v5-*");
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
