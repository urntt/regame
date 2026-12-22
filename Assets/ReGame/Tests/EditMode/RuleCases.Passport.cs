using ReGame.Core;
using static ReGame.Core.Rules;

namespace ReGame.Tests
{
    internal static partial class RuleCases
    {
        private static void EmptyPassport()
        {
            var a = new Adventure(Start);
            Eq(0,a.Stamps);
            foreach (var stamp in Passport.All)
            {
                var p = a.Progress(stamp);
                Assert(p.Required > 0 && !p.Earned);
                Eq(0,p.Current);
            }
            Assert(!a.Progress((Stamp)(-1)).Earned);
            a.Visit(Region.Harbor);
            Eq(1,a.Progress(Stamp.Journey).Current);
            Eq((int)Goal.Beyond,a.Progress(Stamp.Journey).Required);
            int revision = a.Revision;
            Assert(a.Stamps == 0);
            Eq(revision,a.Revision);
        }

        private static void PermanentStamps()
        {
            var a = Rich();
            var bench = Build(a,Piece.Bench);
            Eq(1,a.Progress(Stamp.Hearth).Current);
            Eq(Result.Ok,a.Remove(bench.Id));
            Build(a,Piece.Floor);
            Build(a,Piece.Wall);
            var roof = Build(a,Piece.Roof);
            Eq(Result.Ok,a.Remove(roof.Id));
            var mill = Build(a,Piece.Driller,-1,1);
            Eq(1,a.Progress(Stamp.Helpers).Current);
            long now = Start+Interval(1);
            a.Produce(now);
            Eq(Result.Ok,a.Collect(mill.Id,now,out _));
            Eq(Result.Ok,a.Remove(mill.Id));
            foreach (var bell in WindChimes.All) Eq(Result.Ok,a.Ring(bell,WindChimes.Island(bell)));
            Assert(!a.Progress(Stamp.Chimes).Earned);
            Eq(Result.Ok,a.WelcomeRay());
            Eq(Result.Ok,a.ToggleRay());
            a = new Adventure(a.Snapshot(now));
            Assert(a.Progress(Stamp.Hearth).Earned && a.Progress(Stamp.Helpers).Earned);
            Assert(a.Progress(Stamp.Chimes).Earned && !a.RayFollowing);
            Eq(3,a.Stamps);
        }

        private static void PassportThresholds()
        {
            var p = Rich().Snapshot(Start);
            p.Xp[(int)Profession.Woodcutting] = p.Xp[(int)Profession.Mining] = SkillXp(Passport.SkillTarget);
            p.Xp[(int)Profession.Combat] = SkillXp(Passport.SkillTarget)-1;
            var a = new Adventure(p);
            Eq(2,a.Progress(Stamp.Skills).Current);
            Eq(Result.Ok,a.Loot(Beast.Moss,out _,out _,out _));
            Assert(a.Progress(Stamp.Skills).Earned);
            a.Visit(Region.Harbor);
            Eq(Result.Ok,a.Land(Fly(SkyRoute.Gorge,false,false)));
            Eq(0,a.Progress(Stamp.Courier).Current);
            for (int i = 0; i < 2; i++) Eq(Result.Ok,a.Land(Fly(SkyRoute.Sunrise,true,true)));
            Eq(1,a.Progress(Stamp.Courier).Current);
            Eq(Result.Ok,a.Land(Fly(SkyRoute.Gorge,true,true)));
            Assert(a.Progress(Stamp.Courier).Earned);
        }

        private static void FullGallery()
        {
            var a = BeaconAt(BeaconStage.Lit);
            for (int i = 0; i <= Lighthouse.RequiredDeliveries(Finish.Twilight); i++)
                Eq(Result.Ok,a.Fulfill(a.Shipment(FreightRoute.Observatory)));
            Eq(Result.Ok,Victory(a,true,8279));
            Assert(a.Progress(Stamp.Eclipse).Earned && !a.Progress(Stamp.Treasures).Earned);
            Eq(Result.Ok,Victory(a,false,6820));
            a.Visit(Region.Wilds);
            a.Visit(Region.Harbor);
            foreach (var site in new[] { ClockSite.Tower,ClockSite.Camp,ClockSite.Quarry }) RepairClock(a,site);
            Assert(!a.Progress(Stamp.Festival).Earned);
            Eq(Result.Ok,a.SetLanterns(Region.Harbor,true));
            Eq(Result.Ok,a.SetLanterns(Region.Harbor,false));
            foreach (var bell in WindChimes.All) Eq(Result.Ok,a.Ring(bell,WindChimes.Island(bell)));
            Eq(Result.Ok,a.WelcomeRay());
            for (int i = 0; i < FlightCourse.Count; i++) Eq(Result.Ok,a.Land(Fly((SkyRoute)i,true,true)));
            var p = a.Snapshot(Start);
            p.Goals = (1 << (int)Goal.Beyond)-1;
            p.HighestBlade = p.HighestCoat = MaxTier;
            foreach (var job in new[] { Profession.Woodcutting,Profession.Mining,Profession.Combat })
                p.Xp[(int)job] = SkillXp(MaxSkill);
            var b = new Adventure(p);
            Eq(0,b.Coat);
            Eq(0,b.Blade);
            foreach (var stamp in Passport.All)
            {
                var progress = b.Progress(stamp);
                Eq(progress.Required,progress.Current);
                Assert(progress.Earned,stamp.ToString());
            }
            Eq(Passport.All.Count,b.Stamps);
            Eq(0,b.Revision);
        }
    }
}
