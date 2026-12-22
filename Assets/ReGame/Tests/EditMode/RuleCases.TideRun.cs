using System;
using System.IO;
using ReGame.Core;
using static ReGame.Core.Rules;

namespace ReGame.Tests
{
    internal static partial class RuleCases
    {
        private static void UseLegacyShape(Profile p, int version)
        {
            p.Schema = version;
            Array.Resize(ref p.Defeated,4);
            p.TideTimes = null;
        }

        private static Adventure StartForge()
        {
            var a = FirstWin();
            a.Visit(Region.Tideforge);
            Eq(Result.Ok,a.BeginTide());
            return a;
        }

        private static Result Slay(Adventure a, int slot) =>
            a.TideLoot(a.Tide,a.Tide.Room,slot,out _,out _,out _);

        private static void ClearChamber(Adventure a, bool right, float time = 1)
        {
            var run = a.Tide;
            var room = run.Option(right);
            Eq(Result.Ok,run.Choose(room));
            run.Tick(time,0,0,true);
            for (int i = 0; i < TideRun.Roster(room).Count; i++)
            {
                Eq(Result.Ok,Slay(a,i));
                Eq(Result.Invalid,Slay(a,i));
            }
            if (TideRun.HasSeals(room))
                for (int i = 0; i < TideRun.Seals; i++)
                    Assert(run.Tick(TideRun.ChargeSeconds,TideRun.PlateX(i),TideRun.PlateZ(i),true));
            Eq(room == TideRoom.Nest ? TideStage.Won : TideStage.Choose,run.Stage);
        }

        private static void TideGates()
        {
            var locked = new Adventure(Start);
            locked.Visit(Region.Tideforge);
            Eq(Result.Locked,locked.BeginTide());
            Eq(Result.Invalid,locked.Loot(Beast.Leviathan,out _,out _,out _));
            Eq(Result.Locked,FirstWin().BeginTide());
            var a = StartForge();
            var run = a.Tide;
            Eq(Result.Invalid,a.BeginTide());
            Eq(-1,run.Route);
            Eq(Result.Invalid,Slay(a,0));
            Eq(Result.Invalid,run.Choose(TideRoom.Reef));
            Eq(Result.Invalid,run.Choose(TideRoom.Nest));
            run.Tick(70,0,0,true);
            Eq(0,run.Time);
            Eq(Result.Ok,run.Choose(TideRoom.Kiln));
            Eq(Result.Invalid,run.Choose(TideRoom.Kiln));
            Eq(Result.Invalid,Slay(a,-1));
            Eq(Result.Invalid,a.TideLoot(run,TideRoom.Nest,0,out _,out _,out _));
            Eq(Result.Invalid,Slay(a,run.Remaining));
            run.Tick(1,0,0,true);
            a.Visit(Region.Home);
            Eq(TideStage.Abandoned,run.Stage);
            Eq(Result.Invalid,a.TideLoot(run,TideRoom.Kiln,0,out _,out _,out _));
            Assert(a.Tide == null && new Adventure(a.Snapshot(Start)).Tide == null);
            Eq(100,run.Time);
        }

        private static void TidePlates()
        {
            var a = StartForge();
            var run = a.Tide;
            Eq(Result.Ok,run.Choose(TideRoom.Sluice));
            float left = TideRun.PlateX(0), z = TideRun.PlateZ(0);
            float half = TideRun.ChargeSeconds/2;
            Assert(!run.Tick(100,left,z,false));
            Assert(!run.Tick(1,left+TideRun.SealRadius+.02f,z,true));
            Assert(!run.Tick(half,left,z,true) && run.SealCharge == .5f);
            Assert(!run.Tick(.1f,0,0,true) && run.SealCharge == 0);
            Assert(!run.Tick(half,left,z,true));
            Assert(!run.Tick(half,TideRun.PlateX(1),TideRun.PlateZ(1),true));
            Assert(!run.Tick(half,left,z,true));
            Assert(run.Tick(half,left,z,true));
            Assert(run.Charged(0) && !run.Charged(-1) && !run.Charged(1));
            for (int i = run.Remaining-1; i >= 0; i--) Eq(Result.Ok,Slay(a,i));
            Eq(TideStage.Fighting,run.Stage);
            Assert(!run.Tick(2,left,z,true));
            Assert(run.Tick(2,TideRun.PlateX(1),TideRun.PlateZ(1),true));
            Eq(TideStage.Choose,run.Stage);
            Eq(2,run.Activated);
            Assert(!run.Tick(2,left,z,true));
            Eq(Result.Invalid,run.Choose(TideRoom.Kiln));
            Eq(Result.Ok,run.Choose(TideRoom.Spindle));
            Eq(0,run.Activated);
            for (int i = 0; i < TideRun.Seals; i++)
                Assert(run.Tick(1,TideRun.PlateX(i),TideRun.PlateZ(i),true));
            Eq(TideStage.Fighting,run.Stage);
            for (int i = run.Remaining-1; i >= 0; i--) Eq(Result.Ok,Slay(a,i));
            Eq(TideStage.Choose,run.Stage);
        }

        private static void TideRooms()
        {
            var a = StartForge();
            for (int i = 0; i < TideRun.Routes; i++)
            {
                if (i > 0) Eq(Result.Ok,a.BeginTide());
                ClearChamber(a,i >= 2);
                Assert(a.Tide.Has(i >= 2 ? TideRoom.Kiln : TideRoom.Sluice));
                Assert(!a.Tide.Has(TideRoom.Nest));
                ClearChamber(a,i%2 == 1);
                Eq(i,a.Tide.Route);
                int before = a.Bag(Item.Heart), old = a.Coins;
                ClearChamber(a,true);
                Eq(TideRun.Hearts+before,a.Bag(Item.Heart));
                Eq(TideRun.Coins+old,a.Coins);
                Eq(Result.Invalid,Slay(a,0));
                Eq(TideStage.Won,a.Tide.Stage);
                Assert(!a.Tide.Has(TideRoom.Reef) && !a.Tide.Has(TideRoom.Spindle));
                Eq(a.Tide.Time,a.TideBest(i));
                Eq(1,a.Defeated(Beast.Warden));
                Eq(i+1,a.Defeated(Beast.Leviathan));
                var b = new Adventure(a.Snapshot(Start));
                Assert(b.DragonUnlocked && b.Tide == null);
                for (int j = 0; j < TideRun.Routes; j++) Eq(j <= i,b.TideBest(j) > 0);
            }
        }

        private static void TideBoon()
        {
            var a = StartForge();
            ClearChamber(a,false);
            ClearChamber(a,false);
            var life = new Life(a);
            int damage = life.Hit(39,false);
            Eq(BurstCost-TideRun.ReefDiscount,life.ManaCost);
            Eq(TideRun.ReefCooldown,life.SkillCooldown);
            for (int i = 0; i < 3; i++)
            {
                Eq(Result.Ok,life.Swing(false,99,out _,true));
                life.Tick(.58f,false);
            }
            Eq(a.MaxHealth-damage+TideRun.Healing,life.Health);
            for (int i = 0; i < 3; i++)
            {
                Eq(Result.Ok,life.Swing(false,99,out _,false));
                life.Tick(.58f,false);
            }
            Eq(a.MaxHealth-damage+TideRun.Healing,life.Health);
            a.EndTide();
            Eq(BurstCost,life.ManaCost);
            Eq(Combat.SurgeCooldown,life.SkillCooldown);
            Eq(Result.Ok,a.BeginTide());
            ClearChamber(a,true);
            ClearChamber(a,true);
            life.Restore();
            Eq(Combat.Mitigate(Combat.Mitigate(50,TideRun.Ward),a.Defense),life.Hit(50,false));
            int expected = Combat.Damage(a.Attack,false,1,false);
            Eq(Result.Ok,life.Swing(false,99,out var strike,true));
            Eq(expected+expected*TideRun.Temper/100,strike.Damage);
            a.Visit(Region.Home);
            life.Restore();
            Eq(Result.Ok,life.Swing(false,99,out strike,true));
            Eq(expected,strike.Damage);
        }

        private static void TideCapacity()
        {
            var p = FirstWin().Snapshot(Start);
            p.Bag[(int)Item.Heart] = Stack-TideRun.Hearts+1;
            var a = new Adventure(p);
            a.Visit(Region.Tideforge);
            Eq(Result.Ok,a.BeginTide());
            ClearChamber(a,true);
            ClearChamber(a,false);
            Eq(Result.Ok,a.Tide.Choose(TideRoom.Nest));
            Eq(Result.Invalid,Slay(a,0));
            a.Tide.Tick(1,0,0,true);
            int coins = a.Coins, rev = a.Revision;
            Eq(Result.TooFull,Slay(a,0));
            Eq(rev,a.Revision);
            Eq(coins,a.Coins);
            Assert(!a.DragonUnlocked && a.Tide.Available(0) && a.TideBest(2) == 0);
            Eq(Result.Ok,a.Trade(Item.Heart,1,false));
            Eq(Result.Ok,Slay(a,0));
            Eq(Stack,a.Bag(Item.Heart));
            Assert(a.DragonUnlocked);
        }

        private static void TideRecords()
        {
            var a = StartForge();
            foreach (int seconds in new[] { 69,129,42 })
            {
                if (a.Tide.Stage == TideStage.Won) Eq(Result.Ok,a.BeginTide());
                ClearChamber(a,true,seconds);
                a.Tide.Tick(100,0,0,false);
                ClearChamber(a,false,seconds);
                ClearChamber(a,false,seconds);
                Eq(seconds*300,a.Tide.Time);
                Eq(Math.Min(69,seconds)*300,a.TideBest(2));
            }
            var saved = a.Snapshot(Start);
            saved.TideTimes[2] = 2;
            Eq(12600,a.TideBest(2));
            Eq(0,a.TideBest(-1));
        }

        private static void InvalidTides()
        {
            var a = FirstWin();
            foreach (var invalid in new[] { null,new int[5],new[] { 0,-3,0,0 },new[] { 0,0,1,0 } })
            {
                var p = a.Snapshot(Start);
                p.TideTimes = invalid;
                Assert(!p.IsValid());
            }
            var tampered = a.Snapshot(Start);
            tampered.Technique = Technique.DragonBreath;
            Assert(!tampered.IsValid());
            tampered.Defeated[(int)Beast.Leviathan] = 1;
            Assert(!tampered.IsValid());
            tampered.TideTimes[0] = 1643;
            Assert(!tampered.IsValid());
            tampered.Visited |= 1 << (int)Region.Tideforge;
            Assert(tampered.IsValid());
            tampered.TideTimes[2] = 3142;
            Assert(!tampered.IsValid());
        }

        public static void MigrateTide(Func<Profile,string> encode, Func<string,Profile> decode)
        {
            string root = Path.Combine(Path.GetTempPath(),"Windrest-forge-"+Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(root);
                var first = BeaconAt(BeaconStage.Lit);
                first.Visit(Region.Harbor);
                first.Visit(Region.Wilds);
                foreach (var site in new[] { ClockSite.Tower,ClockSite.Camp,ClockSite.Quarry }) RepairClock(first,site);
                Eq(Result.Ok,first.SetLanterns(Region.Harbor,true));
                var p = first.Snapshot(Start);
                UseLegacyShape(p,7);
                p.Technique = Technique.DragonBreath;
                string old = encode(p);
                string path = Path.Combine(root,"island.json");
                File.WriteAllText(path,old);
                var store = new IslandStore(root,encode,decode);
                Eq(LoadState.Ready,store.Load(out var migrated));
                Eq(old,File.ReadAllText(path));
                var a = new Adventure(migrated);
                Assert(a.VaultCleared && !a.DragonUnlocked && a.Harbor == HarborLight.Lanterns);
                Eq(Technique.Windburst,a.Technique);
                Eq(BeaconStage.Lit,a.Beacon);
                Eq(first.Stamps,a.Stamps);
                a.Visit(Region.Tideforge);
                Eq(Result.Ok,a.BeginTide());
                for (int i = 0; i < 3; i++) ClearChamber(a,true);
                Eq(Result.Ok,a.SelectTechnique(Technique.DragonBreath));
                store.Save(a.Snapshot(Start+60));
                Eq(LoadState.Ready,store.Load(out var saved));
                var b = new Adventure(saved);
                Eq(Technique.DragonBreath,b.Technique);
                Eq(a.TideBest(3),b.TideBest(3));
                Eq(1,b.Defeated(Beast.Leviathan));
                Eq(1,b.Defeated(Beast.Warden));
                string[] copies = Directory.GetFiles(root,"*.v7-*");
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
