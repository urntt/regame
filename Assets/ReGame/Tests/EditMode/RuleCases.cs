using System;
using System.Collections.Generic;
using System.IO;
using ReGame.Core;
using static ReGame.Core.Rules;

namespace ReGame.Tests
{
    internal static partial class RuleCases
    {
        private const long Start = 1800000000;
        public static readonly Action[] All =
        {
            NewIsland, IndependentSnapshots, StockAndDiscovery, OneTimeReward, RecipeOrder, DefeatAndRelics,
            TradeBounds, Economy, PlacementFailures, SupportAndRefund, ChestOwnership, FullInventory,
            ProductionTime, HelperUpgrade, InvalidArchives, Journey, DamageRules, StrikeTiming,
            RecoveryAndDeath, Patterns, FirstHomeSupplies, ForgeSupplies, ProductionSupplies,
            ChimesOutOfOrder, CompanionPersistence, InvalidWindChimes,
            Terrace, Repaint, Garden, BulkCollection, RelayCapacity, FurnishingCosts,
            DodgeDuringVolley, RiposteConsumption, RiposteExpiry,
            EclipsePatterns, EclipseAccess, VaultRecords, VaultCapacity, InvalidTimes, RingHealing,
            CabinRotations, CabinFootprint, CabinResume, CabinMaterials,
            RepairSequence, RestoreHelpers, FreightPrices, OrderRotation, FreightBounds, BeaconSupplies,
            UnlockSignals, InvalidBeacon, CourseGeometry, FlightClock, FlightBoundaries, PilotGrades,
            FlightRecords, PilotColors, FlightRecovery, InvalidFlights,
            TonicBatch, BatchLimits, TonicPlan, PackCabin, PackPrerequisites, PackCapacity, StalePacking,
            ReadOnlyFitting, InvalidLoadouts, EquipTogether, GearMatchesPreview,
            PrismPaths, AllHintsTerminate, MirrorPermissions, LanternSequence, InvalidClockwork,
            EmptyPassport, PermanentStamps, PassportThresholds, FullGallery,
            TideGates, TidePlates, TideRooms, TideBoon, TideCapacity, TideRecords, InvalidTides,
            LanceSwitch, TideTelegraphs, TideTiming, LeviathanMoves
        };

        private static void Assert(bool condition, string message = "Unexpected state")
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        private static void Eq<T>(T expected, T actual)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
                throw new InvalidOperationException($"Expected {expected}, got {actual}");
        }

        private static Adventure Rich()
        {
            var p = new Adventure(Start).Snapshot(Start);
            foreach (Item item in Items) p.Bag[(int)item] = p.Collected[(int)item] = 110;
            p.Coins = 350;
            return new Adventure(p);
        }

        private static Structure Build(Adventure a, Piece kind, int x = 1, int z = 1, int face = 0)
        {
            Eq(Result.Ok, a.Place(new Structure(kind, x, z, face), Start, out var building));
            return building;
        }

        private static void NewIsland()
        {
            var a = new Adventure(Start);
            Eq(Goal.Gather, a.CurrentGoal);
            Eq(100, a.MaxHealth);
            Eq(5, a.Bag(Item.Berry));
            Eq(0, a.Collected(Item.Berry));
            Assert(a.Snapshot(Start).IsValid());
            Eq(Result.NeedItems, a.Preview(new Structure(Piece.Bench, 2, 0)));
            int hp = a.MaxHealth;
            Eq(Result.FullHealth, a.Eat(Item.Berry, ref hp));
            hp = 10;
            Eq(Result.Ok, a.Eat(Item.Berry, ref hp));
            Eq(10 + BerryHeal, hp);
            Eq(4, a.Bag(Item.Berry));
        }

        private static void IndependentSnapshots()
        {
            var a = Rich();
            var snapshot = a.Snapshot(Start);
            var b = new Adventure(snapshot);
            snapshot.Bag[0] = 0;
            snapshot.Buildings.Add(default);
            Eq(110, b.Bag(Item.Wood));
            Eq(110, a.Bag(Item.Wood));
            Eq(0, b.Buildings.Count);
        }

        private static void CabinRotations()
        {
            for (int face = 0; face < 4; face++)
            {
                var a = Rich();
                var plan = new CabinPlan(2,0,face);
                var target = new PlanTarget(plan);
                var first = a.Survey(plan);
                Assert(ReferenceEquals(first,a.Survey(plan)));
                Eq(Result.Ok,first.Layout);
                Eq(0,first.Installed);
                Eq(0,a.Revision);
                for (int i = 0; i < CabinPlan.Steps; i++)
                {
                    var survey = a.Survey(plan);
                    Eq(i,survey.NextIndex);
                    Eq(i,survey.Installed);
                    Assert(target.Eligible(a));
                    Eq(Result.Ok,a.Place(plan.Step(i,Finish.Lagoon),Start,out var part));
                    Eq(Finish.Lagoon,part.Style);
                    Assert(a.Survey(plan).Includes(i));
                }
                Assert(a.Survey(plan).Complete && !target.Eligible(a));
                Eq(0,a.Survey(plan).Materials.Count);
                Assert(a.Done(Goal.Roof) && a.Snapshot(Start).IsValid());
                Eq(16,110-a.Bag(Item.Wood));
                Eq(4,110-a.Bag(Item.Stone));
                Eq(face,a.Buildings[1].Face);
                Eq(face,a.Buildings[2].Face);
                Eq(Result.Occupied,a.Preview(plan.Step(0)));
            }
        }

        private static void CabinFootprint()
        {
            var a = Rich();
            Eq(Result.Invalid,a.Survey(new CabinPlan(2,1,4)).Layout);
            Eq(Result.OffGrid,a.Survey(new CabinPlan(1,0,3)).Layout);
            Eq(Result.OffGrid,a.Survey(new CabinPlan(-RadiusX,0,3)).Layout);
            var p = new CabinPlan(2,0,2);
            Build(a,Piece.Chest,2,-1);
            Eq(Result.Occupied,a.Survey(p).Layout);
            Assert(!new PlanTarget(p).Eligible(a));
            Eq(Result.Ok,a.Survey(new CabinPlan(2,0,1)).Layout);
            Build(a,Piece.Floor,2,0);
            Build(a,Piece.Wall,2,0,1);
            Eq(Result.Occupied,a.Survey(new CabinPlan(2,0,1)).Layout);
            Eq(Result.Ok,a.Survey(new CabinPlan(2,0,0)).Layout);
            Eq(3,a.Buildings.Count);
        }

        private static void CabinResume()
        {
            var a = Rich();
            var p = new CabinPlan(2,1,3);
            Build(a,Piece.Floor,2,1,0);
            var door = Build(a,Piece.Door,2,1,3);
            Build(a,Piece.Roof,2,1,0);
            Build(a,Piece.Bed,2,1);
            Eq(Result.Ok,a.Toggle(door.Id));
            var b = new Adventure(a.Snapshot(Start));
            var survey = b.Survey(p);
            Eq(3,survey.Installed);
            Eq(2,survey.NextIndex);
            Eq(8,survey.Materials[0].Count);
            Eq(1,survey.Materials[1].Count);
            Eq(Result.Occupied,b.Survey(new CabinPlan(2,1,2)).Layout);
            while (!b.Survey(p).Complete)
            {
                Eq(Result.Ok,b.Place(p.Step(b.Survey(p).NextIndex,Finish.Orchard),Start,out _));
            }
            Eq(8,b.Buildings.Count);
            Assert(b.Lookup(door.Id).Value.Open);
            Eq(Finish.Hearth,b.Lookup(door.Id).Value.Style);
            Eq(Result.Ok,b.Remove(b.Buildings[4].Id));
            Eq(2,b.Survey(p).NextIndex);
        }

        private static void CabinMaterials()
        {
            var a = new Adventure(Start);
            var p = new CabinPlan(-3,2,1);
            var target = new PlanTarget(p);
            Assert(!target.Equals(new PlanTarget(Piece.Roof)) && !target.Equals(new PlanTarget(new CabinPlan(-3,2,0))));
            Eq(16,target.Next(a).Required.Count);
            Eq(Result.NeedItems,a.Place(p.Step(0),Start,out _));
            Eq(0,a.Buildings.Count);
            a.Gather(Item.Wood);
            a.Gather(Item.Stone);
            Eq(Result.Ok,a.Place(p.Step(0),Start,out _));
            Eq(13,target.Next(a).Required.Count);
            Eq(Item.Wood,target.Next(a).Required.Item);
            for (int i = 0; i < 5; i++) a.Gather(Item.Wood);
            Eq(SupplyNeed.None,target.Next(a).Need);
            Eq(1,a.Buildings.Count);
            Assert(target.Next(a).Step.Equals(target));
            Eq(Result.Ok,a.Remove(a.Buildings[0].Id));
            Eq(0,a.Survey(p).Installed);
        }

        private static void FirstHomeSupplies()
        {
            var a = new Adventure(Start);
            Assert(PlanTarget.Suggest(a) == null);
            for (int i = 0; i < 2; i++) { a.Gather(Item.Wood); a.Gather(Item.Stone); }
            Eq(Piece.Bench,PlanTarget.Suggest(a).Value.Part.Value);
            Build(a,Piece.Bench,-1,0);
            var roof = PlanTarget.Suggest(a).Value;
            Eq(Piece.Roof,roof.Part.Value);
            int before = a.Revision;
            var hint = roof.Next(a);
            Eq(Piece.Floor,hint.Step.Part.Value);
            Eq(SupplyNeed.Material,hint.Need);
            Eq(Item.Wood,hint.Required.Item);
            Eq(2,hint.Required.Count-a.Bag(Item.Wood));
            Eq(before,a.Revision);
            a.Gather(Item.Wood);
            Build(a,Piece.Floor);
            Eq(Piece.Wall,roof.Next(a).Step.Part.Value);
            Build(a,Piece.Door);
            Eq(Piece.Roof,roof.Next(a).Step.Part.Value);
            Eq(SupplyNeed.None,roof.Next(a).Need);
            Build(a,Piece.Roof);
            Eq(Goal.Harbor,a.CurrentGoal);
        }

        private static void ForgeSupplies()
        {
            var a = new Adventure(Start);
            var target = new PlanTarget(Recipe.DawnBlade);
            Eq(Piece.Bench,target.Next(a).Step.Part.Value);
            a.Gather(Item.Wood);
            a.Gather(Item.Stone);
            Build(a,Piece.Bench);
            Eq(Result.Ok,a.Trade(Item.Iron,1,true));
            var hint = target.Next(a);
            Eq(SupplyNeed.Discovery,hint.Need);
            Eq(Recipe.IronBlade,hint.Step.Craft.Value);
            Eq(Item.Iron,hint.Required.Item);
            Eq(0,a.Collected(Item.Iron));
            var rich = Rich();
            Build(rich,Piece.Bench);
            Eq(Result.Ok,rich.Craft(Recipe.IronBlade));
            Eq(Recipe.WindBlade,target.Next(rich).Step.Craft.Value);
            Eq(Result.Ok,rich.Craft(Recipe.WindBlade));
            Eq(Recipe.DawnBlade,target.Next(rich).Step.Craft.Value);
            Eq(Result.Ok,rich.Craft(Recipe.DawnBlade));
            Assert(!target.Eligible(rich));
        }

        private static void ProductionSupplies()
        {
            var a = Rich();
            Build(a,Piece.Chest,-1,0);
            var helper = Build(a,Piece.Forester);
            var target = new PlanTarget(helper.Id);
            Eq(Result.Ok,a.Transfer(Item.Wood,a.Bag(Item.Wood),true));
            Eq(SupplyNeed.Storage,target.Next(a).Need);
            Eq(Result.Ok,a.Transfer(Item.Wood,a.InChest(Item.Wood),false));
            Eq(Result.Ok,a.Trade(Item.Wood,a.Bag(Item.Wood),false));
            Eq(SupplyNeed.Material,target.Next(a).Need);
            a.Produce(Start+321);
            Eq(SupplyNeed.Output,target.Next(a).Need);
            Eq(helper.Id,target.Next(a).SourceId);
            Eq(Result.Ok,a.Collect(helper.Id,Start+321,out _));
            Eq(SupplyNeed.None,target.Next(a).Need);
            var p = a.Snapshot(Start+321);
            p.Coins = 0;
            var broke = target.Next(new Adventure(p));
            Eq(SupplyNeed.Coins,broke.Need);
            Eq(UpgradeFee(1),broke.Fee);
            Eq(Result.Ok,a.Remove(helper.Id));
            Assert(!target.Eligible(a));
        }

        private static void StockAndDiscovery()
        {
            var a = new Adventure(Start);
            Eq(Result.Ok, a.Trade(Item.Wood, 1, true));
            Eq(0, a.Collected(Item.Wood));
            Eq(Result.Ok, a.Gather(Item.Wood));
            int total = a.Collected(Item.Wood);
            Eq(Result.Ok, a.Trade(Item.Wood, 2, false));
            Eq(total, a.Collected(Item.Wood));
            Eq(Result.Locked, a.Preview(new Structure(Piece.Forester, 1, 1)));
            for (int i = 0; i < 100; i++) a.Gather(Item.Wood);
            Eq(MaxSkill, a.Skill(Profession.Woodcutting));
            Assert(a.Yield(Item.Wood) > total);
        }

        private static void OneTimeReward()
        {
            var a = new Adventure(Start);
            int before = a.Coins;
            for (int i = 0; i < 12; i++) { a.Gather(Item.Wood); a.Gather(Item.Stone); }
            Eq(before + GoalCoins(Goal.Gather), a.Coins);
            Eq(Goal.Bench, a.CurrentGoal);
            int left = Build(a, Piece.Bench).Id;
            Eq(Result.Ok, a.Remove(left));
            Build(a, Piece.Bench);
            Eq(before + GoalCoins(Goal.Gather) + GoalCoins(Goal.Bench), a.Coins);
            a.Visit(Region.Harbor);
            a.Visit(Region.Harbor);
            Assert(a.Done(Goal.Harbor));
            Eq(Goal.Roof, a.CurrentGoal);
        }

        private static void RecipeOrder()
        {
            var a = Rich();
            Eq(Result.NeedBench, a.Craft(Recipe.IronBlade));
            Build(a, Piece.Bench);
            Eq(Result.Locked, a.Craft(Recipe.WindBlade));
            int before = a.Bag(Item.Iron);
            Eq(Result.Ok, a.Craft(Recipe.IronBlade));
            Eq(Result.AlreadyOwned, a.Craft(Recipe.IronBlade));
            Eq(before - 5, a.Bag(Item.Iron));
            Eq(1, a.Blade);
            Eq(Result.Ok, a.Craft(Recipe.WindBlade));
            Eq(Result.Ok, a.Craft(Recipe.DawnBlade));
            Eq(Result.Ok, a.Equip(Gear.Blade, 0));
            Eq(0, a.Blade);
            Eq(3, a.Owned(Gear.Blade));
            Eq(Result.Locked, a.Equip(Gear.Coat, 2));
            Eq(Result.Ok, a.Craft(Recipe.IronCoat));
            Assert(a.MaxHealth > 100 && a.Defense > 0);
        }

        private static void DefeatAndRelics()
        {
            var a = new Adventure(Start);
            Assert(!a.VaultOpen);
            Eq(Result.Locked, a.Wear(Relic.Turtle));
            Eq(Result.Ok, a.Loot(Beast.Guard, out _, out _, out _));
            Assert(a.VaultOpen);
            for (int i = 0; i < 4; i++) Eq(Result.Ok, a.Loot(Beast.Warden, out _, out _, out _,new VaultFinish(false,4500)));
            Eq(Relic.Falcon, a.Equipped);
            int hp = a.MaxHealth;
            Eq(Result.Ok, a.Wear(Relic.Turtle));
            Eq(hp + 40, a.MaxHealth);
            Eq(4, a.Bag(Item.Heart));
            Assert(a.Has(Relic.Sparrow));
        }

        private static void TradeBounds()
        {
            var a = new Adventure(Start);
            Eq(Result.Invalid, a.Trade(Item.Wood, -1, true));
            Eq(Result.Invalid, a.Trade(Item.Amber, int.MaxValue, true));
            Eq(Result.Locked, a.Trade(Item.Heart, 1, true));
            Eq(Result.NeedsCoins, a.Trade(Item.Iron, 9, true));
            Eq(Result.NeedItems, a.Trade(Item.Iron, 1, false));
            Eq(20, a.Coins);
            Eq(0, a.Revision);
        }

        private static void Economy()
        {
            foreach (var item in Items)
                Assert(Value(item, true) == 0 || Value(item, true) > Value(item, false));
            Assert(Value(Item.Berry, true) * 2 > Value(Item.Tonic, false));
            for (int i = 1; i <= MaxSkill; i++) Eq(i, Level(SkillXp(i)));
            foreach (var recipe in Recipes)
            {
                var used = new HashSet<Item>();
                foreach (var c in Plan(recipe).Cost) Assert(used.Add(c.Item) && c.Count > 0);
            }
        }

        private static void PlacementFailures()
        {
            var a = Rich();
            Eq(Result.OffGrid, a.Preview(new Structure(Piece.Floor, 0, 2)));
            Eq(Result.NeedsFloor, a.Preview(new Structure(Piece.Wall, -2, 0)));
            Build(a, Piece.Floor);
            Eq(Result.NeedsWall, a.Preview(new Structure(Piece.Roof, 1, 1)));
            Build(a, Piece.Wall);
            Build(a, Piece.Floor, 1, 2);
            Eq(Result.Occupied, a.Preview(new Structure(Piece.Door, 1, 2, 2)));
            Eq(Result.Occupied, a.Preview(new Structure(Piece.Stairs, 1, 1)));
            Build(a, Piece.Stairs, 1, 1, 1);
            Eq(Result.Occupied, a.Preview(new Structure(Piece.Bench, 2, 1)));
            Eq(Result.OffGrid, a.Preview(new Structure(Piece.Stairs, 1, 1, 3)));
        }

        private static void SupportAndRefund()
        {
            var a = Rich();
            var floor = Build(a, Piece.Floor);
            var wall = Build(a, Piece.Wall);
            var roof = Build(a, Piece.Roof);
            Eq(Result.Supporting, a.Remove(floor.Id));
            Eq(Result.Supporting, a.Remove(wall.Id));
            var door = Build(a, Piece.Door, 1, 1, 2);
            Eq(Result.Ok, a.Remove(wall.Id));
            Eq(Result.Ok, a.Toggle(door.Id));
            var restored = new Adventure(a.Snapshot(Start));
            Assert(restored.Lookup(door.Id).Value.Open);
            Eq(Result.Ok, restored.Remove(roof.Id));
            Eq(Result.Ok, restored.Remove(door.Id));
            Eq(Result.Ok, restored.Remove(floor.Id));
            Eq(110, restored.Bag(Item.Wood));
            Eq(110, restored.Collected(Item.Wood));
        }

        private static void ChestOwnership()
        {
            var a = Rich();
            var chest = Build(a, Piece.Chest);
            Eq(Result.Ok, a.Transfer(Item.Iron, 20, true));
            Eq(Result.NotEmpty, a.Remove(chest.Id));
            var second = Build(a, Piece.Chest, 2);
            Eq(Result.Ok, a.Remove(chest.Id));
            Eq(Result.Ok, a.Transfer(Item.Iron, 20, false));
            Eq(Result.Ok, a.Remove(second.Id));
            Eq(110, a.Bag(Item.Iron));
            Eq(110, a.Collected(Item.Iron));
        }

        private static void FullInventory()
        {
            var a = Rich();
            var bench = Build(a, Piece.Bench);
            var p = a.Snapshot(Start);
            p.Bag[(int)Item.Wood] = p.Bag[(int)Item.Tonic] = p.Bag[(int)Item.Amber] = Stack;
            var b = new Adventure(p);
            Eq(Result.TooFull, b.Gather(Item.Wood));
            Eq(Result.TooFull, b.Craft(Recipe.Tonic));
            Eq(Result.TooFull, b.Remove(bench.Id));
            Eq(Result.TooFull, b.Loot(Beast.Guard, out _, out _, out _));
            Eq(p.Coins, b.Coins);
            Eq(0, b.Revision);
            Assert(!b.VaultOpen);
        }

        private static void ProductionTime()
        {
            var a = Rich();
            var s = Build(a, Piece.Driller);
            int t = Interval(1);
            Eq(0, a.Produce(Start - 80));
            Eq(0, a.Produce(Start + t - 1));
            Eq(1, a.Produce(Start + t));
            Eq(1, a.Produce(Start + t * 2 + 5));
            var b = new Adventure(a.Snapshot(Start + 2 * t + 5));
            Eq(0, b.Produce(Start + 2 * t + 5));
            Eq(1, b.Produce(Start + 3 * t));
            long now = Start + 6L * MaxOfflineSeconds;
            Eq(Capacity(1) - 3, b.Produce(now));
            Eq(0, b.Produce(now + 300));
            Eq(Result.Ok, b.Collect(s.Id, now + 300, out int got));
            Eq(Capacity(1), got);
            Eq(0, b.Produce(now + 300));
            Eq(Result.NothingReady, b.Collect(s.Id, now + 300, out _));
            Eq(1, b.Produce(now + 300 + t));
            Eq(Result.NotEmpty, b.Remove(s.Id));
        }

        private static void HelperUpgrade()
        {
            var a = Rich();
            var helper = Build(a, Piece.Forester);
            int coins = a.Coins;
            Eq(Result.Ok, a.UpgradeHelper(helper.Id, Start));
            Eq(Result.Ok, a.UpgradeHelper(helper.Id, Start));
            Eq(Result.Limit, a.UpgradeHelper(helper.Id, Start));
            Eq(1, a.Produce(Start + Interval(3)));
            Eq(Result.Ok, a.Collect(helper.Id, Start + Interval(3), out _));
            Eq(Result.Ok, a.Remove(helper.Id));
            Eq(110, a.Bag(Item.Iron));
            Eq(111, a.Bag(Item.Wood));
            Eq(coins + GoalCoins(Goal.Collect) + GoalCoins(Goal.Gather) + GoalCoins(Goal.Ore), a.Coins);
        }

        private static void InvalidArchives()
        {
            var a = Rich();
            Build(a, Piece.Bench);
            var p = a.Snapshot(Start);
            Assert(p.IsValid());
            p.Buildings.Add(p.Buildings[0]);
            Assert(!p.IsValid());
            p = a.Snapshot(Start);
            p.Bag[2] = -1;
            Assert(!p.IsValid());
            p = a.Snapshot(Start);
            p.Xp = null;
            Assert(!p.IsValid());
        }

        private static void DamageRules()
        {
            Eq(100, Combat.Mitigate(100,0));
            Eq(55, Combat.Mitigate(100,45));
            Eq(1, Combat.Mitigate(1,45));
            Eq(0, Combat.Mitigate(-5,0));
            Eq(100, Combat.Damage(100,false,1,false));
            Eq(165, Combat.Damage(100,true,1,false));
            Assert(Combat.Damage(23,false,3,false) > Combat.Damage(23,false,1,false));
            var a = Rich();
            Build(a, Piece.Bench);
            var life = new Life(a);
            int cloth = life.Hit(45,false);
            life.Tick(.8f,false);
            a.Craft(Recipe.IronCoat);
            Assert(life.Hit(45,false) < cloth);
            life.Restore();
            a.Equip(Gear.Coat,0);
            life.ClampHealth();
            Eq(a.MaxHealth,life.Health);
        }

        private static void StrikeTiming()
        {
            var a = Rich();
            var life = new Life(a);
            Eq(Result.Ok,life.Swing(false,0,out var strike));
            Assert(strike.Critical);
            Eq(1,strike.Stage);
            Eq(Result.Cooldown,life.Swing(true,99,out _));
            Eq((float)MaxMana,life.Mana);
            for (int i = 2; i <= 3; i++)
            {
                life.Tick(.36f,false);
                Eq(Result.Ok,life.Swing(false,99,out strike));
                Eq(i,strike.Stage);
                Assert(!strike.Critical);
            }
            life.Tick(1.1f,false);
            Eq(0,life.Combo);
            int casts = 0;
            while (life.Mana >= BurstCost && casts < 12)
            {
                float before = life.Mana;
                Eq(Result.Ok,life.Swing(true,75,out strike));
                Assert(strike.Burst);
                Eq(before-BurstCost,life.Mana);
                Eq(Result.Cooldown,life.Swing(true,1,out _));
                life.Tick(Combat.SurgeCooldown+.01f,false);
                casts++;
            }
            Assert(casts >= 3 && casts < 12);
            Eq(Result.LowMana,life.Swing(true,1,out _));
            Eq(0f,life.SkillDelay);
        }

        private static void DodgeDuringVolley()
        {
            var life = new Life(Rich());
            Eq(0,life.Hit(0,true,out bool noAttack));
            Assert(!noAttack);
            Eq(0f,life.Riposte);
            Eq(0,life.Hit(30,true,out bool first));
            Assert(first);
            Eq(Combat.RiposteWindow,life.Riposte);
            life.Tick(.1f,false);
            float remaining = life.Riposte;
            Eq(0,life.Hit(30,true,out bool second));
            Assert(!second);
            Eq(remaining,life.Riposte);
            Eq(100,life.Health);
            life.Tick(Combat.DodgeCooldown,false);
            life.Hit(18,true,out bool again);
            Assert(again);
            Eq(Combat.RiposteWindow,life.Riposte);
        }

        private static void RiposteConsumption()
        {
            var a = Rich();
            var life = new Life(a);
            life.Hit(25,true);
            Eq(Result.Ok,life.Swing(false,99,out var missed,false));
            Assert(!missed.Riposte && life.Riposte > 0);
            Eq(Result.Cooldown,life.Swing(false,99,out _,true));
            Assert(life.Riposte > 0);
            life.Tick(.4f,false);
            Eq(Result.Ok,life.Swing(true,0,out var burst,true));
            Assert(!burst.Riposte && life.Riposte > 0);
            Eq(Combat.Damage(a.Attack,true,0,true),burst.Damage);
            life.Tick(.56f,false);
            Eq(Result.Ok,life.Swing(false,0,out var counter,true));
            Assert(counter.Critical && counter.Riposte);
            Eq(32,counter.Damage);
            Eq(0f,life.Riposte);
            life.Tick(.4f,false);
            Eq(Result.Ok,life.Swing(false,99,out var next,true));
            Assert(!next.Riposte);
            Eq(Combat.Damage(a.Attack,false,2,false),next.Damage);
        }

        private static void RiposteExpiry()
        {
            var a = Rich();
            var life = new Life(a);
            life.Hit(25,true);
            life.Tick(Combat.RiposteWindow,false);
            life.Swing(false,99,out var strike,true);
            Assert(!strike.Riposte);
            Eq(a.Attack,strike.Damage);
            life.Hit(25,true);
            life.Restore();
            Eq(0f,life.Riposte);
            life.Hit(25,true);
            life.ClearRiposte();
            Eq(0f,life.Riposte);
            Eq(0,a.Revision);
        }

        private static void RecoveryAndDeath()
        {
            var a = Rich();
            var life = new Life(a);
            Eq(0,life.Hit(25,true));
            Eq(25,life.Hit(25,false));
            Eq(0,life.Hit(40,false));
            life.Tick(.67f,false);
            Eq(75,life.Health);
            Eq(Result.Ok,life.Eat(Item.Berry));
            Assert(life.ManaRate > Combat.ManaPerSecond);
            Eq(Result.Cooldown,life.Eat(Item.Tonic));
            Eq(110,a.Bag(Item.Tonic));
            life.Tick(.43f,true);
            Eq(100,life.Health);
            int before = a.Revision;
            Eq(100,life.Hit(1000,false));
            life.Tick(25,true);
            Assert(!life.Alive);
            Eq(Result.Invalid,life.Swing(false,1,out _));
            life.Restore();
            Eq(a.MaxHealth,life.Health);
            Eq(before,a.Revision);
            Eq(109,a.Bag(Item.Berry));
        }

        private static void Patterns()
        {
            var used = new HashSet<Pattern>();
            foreach (Beast beast in Enum.GetValues(typeof(Beast)))
            {
                var s = Combat.Stats(beast);
                Assert(s.Health > 0 && s.Speed > 0 && s.Reach > s.Radius && s.Alert > s.Reach);
                for (int i = 0; i < 24; i++)
                {
                    Pattern p = Combat.Next(beast,i,i%12 >= 6,i >= 12);
                    used.Add(p);
                    var warning = Combat.Attack(p);
                    Assert(warning.Delay > .5f && warning.Rest > 0 && warning.Radius > 0 && warning.Power > 0);
                }
            }
            Eq(Enum.GetValues(typeof(Pattern)).Length,used.Count);
        }

        private static void EclipsePatterns()
        {
            for (int i = 0; i < 24; i++)
            {
                var type = Combat.Next(Beast.Warden,i,i >= 12);
                Assert(type != Pattern.Corona && type != Pattern.Sunburst);
            }
            var ring = Combat.Attack(Pattern.Corona);
            Assert(!ring.Covers(ring.Inner-.01f,0) && ring.Covers(ring.Inner,0));
            Assert(ring.Covers(ring.Radius,-137) && !ring.Covers(ring.Radius+.01f,137));
            var rays = Combat.Attack(Pattern.Sunburst);
            for (int i = -rays.Sectors; i < rays.Sectors; i++)
            {
                float center = i*360f/rays.Sectors;
                Assert(rays.Covers(4,center) && rays.Covers(4,center+rays.HalfAngle));
                Assert(!rays.Covers(4,center-rays.HalfAngle-.01f) && !rays.Covers(4,center+rays.HalfAngle+.01f));
                Assert(!rays.Covers(rays.Radius+.01f,center));
            }
        }

        private static Result Victory(Adventure a, bool eclipse, int time) =>
            a.Loot(Beast.Warden,out _,out _,out _,new VaultFinish(eclipse,time));

        private static Adventure FirstWin()
        {
            var a = new Adventure(Start);
            Eq(Result.Ok,a.Loot(Beast.Guard,out _,out _,out _));
            Eq(Result.Ok,Victory(a,false,6088));
            return a;
        }

        private static void EclipseAccess()
        {
            var a = new Adventure(Start);
            Eq(Result.Locked,Victory(a,false,3000));
            Eq(Result.Locked,Victory(a,true,3000));
            Eq(Result.Ok,a.Loot(Beast.Guard,out _,out _,out _));
            int before = a.Revision;
            Eq(Result.Invalid,a.Loot(Beast.Warden,out _,out _,out _));
            Eq(Result.Invalid,a.Loot(Beast.Guard,out _,out _,out _,new VaultFinish(true,500)));
            Eq(Result.Invalid,a.Loot((Beast)(-1),out _,out _,out _));
            Eq(Result.Locked,Victory(a,true,4522));
            Eq(Result.Locked,a.Wear(Relic.Eclipse));
            Eq(before,a.Revision);
            Assert(!a.EclipseOpen && !a.Has(Relic.Eclipse) && !a.Has((Relic)32));
        }

        private static void VaultRecords()
        {
            var a = FirstWin();
            Assert(a.EclipseOpen && !a.Has(Relic.Eclipse));
            int before = a.Revision;
            Eq(Result.Ok,Victory(a,true,8819));
            Eq(before+1,a.Revision);
            Eq(3,a.Bag(Item.Heart));
            Eq(3,a.Collected(Item.Heart));
            Assert(a.Has(Relic.Eclipse) && a.Has(Relic.Turtle));
            Eq(Relic.Falcon,a.Equipped);
            Eq(Result.Ok,Victory(a,true,9140));
            Eq(8819,a.BestTime(true));
            Eq(Result.Ok,Victory(a,false,5049));
            Eq(Result.Ok,Victory(a,true,7000));
            Eq(Result.Ok,a.Wear(Relic.Eclipse));
            var b = new Adventure(a.Snapshot(Start+192));
            Eq(7000,b.BestTime(true));
            Eq(5049,b.BestTime(false));
            Eq(2,b.Clears(false));
            Eq(3,b.Clears(true));
            Eq(8,b.Bag(Item.Heart));
            Eq(Relic.Eclipse,b.Equipped);
            Assert(b.Has(Relic.Sparrow));
        }

        private static void VaultCapacity()
        {
            var p = FirstWin().Snapshot(Start+15);
            p.Bag[(int)Item.Heart] = Stack-1;
            var a = new Adventure(p);
            Eq(Result.TooFull,Victory(a,true,7400));
            Eq(0,a.Revision);
            Eq(1,a.Defeated(Beast.Warden));
            Eq(0,a.BestTime(true));
            Assert(!a.Has(Relic.Eclipse) && !a.Has(Relic.Turtle));
            Eq(Result.Ok,Victory(a,false,4456));
            Eq(Stack,a.Bag(Item.Heart));
            Eq(Result.TooFull,Victory(a,false,2100));
            Eq(4456,a.BestTime(false));
        }

        private static void InvalidTimes()
        {
            Eq(0,VaultFinish.Measure(double.NaN));
            Eq(0,VaultFinish.Measure(double.PositiveInfinity));
            Eq(0,VaultFinish.Measure(-1));
            Eq(1,VaultFinish.Measure(.001));
            Eq(6013,VaultFinish.Measure(60.129));
            Eq(int.MaxValue,VaultFinish.Measure(double.MaxValue));
            var a = FirstWin();
            Eq(Result.Invalid,Victory(a,true,0));
            Eq(Result.Invalid,Victory(a,true,-1));
            var p = a.Snapshot(Start+5);
            p.Equipped = Relic.Eclipse;
            Assert(!p.IsValid());
            p.Equipped = Relic.None;
            p.BestEclipse = 3000;
            Assert(!p.IsValid());
            p.Eclipses = 1;
            Assert(!p.IsValid());
            p.Defeated[(int)Beast.Warden] = 2;
            Assert(p.IsValid());
            p.BestVault = -2;
            Assert(!p.IsValid());
        }

        private static void RingHealing()
        {
            var a = FirstWin();
            Victory(a,true,7000);
            Eq(Result.Ok,a.Wear(Relic.Eclipse));
            var life = new Life(a);
            life.Hit(27,false);
            int low = life.Health;
            life.Hit(25,true);
            life.Hit(26,true);
            Eq(Result.Ok,life.Swing(false,42,out _));
            Eq(low,life.Health);
            life.Tick(.4f,false);
            Eq(Result.Ok,life.Swing(false,42,out _,true));
            Eq(low+Combat.EclipseHeal,life.Health);
            life.Tick(.4f,false);
            Eq(Result.Ok,life.Swing(false,42,out _,true));
            Eq(low+Combat.EclipseHeal,life.Health);
            life.Tick(.6f,false);
            life.Hit(25,true);
            Eq(Result.Ok,life.Swing(false,42,out _,true));
            Eq(a.MaxHealth,life.Health);
        }

        private static void Journey()
        {
            var a = new Adventure(Start);
            for (int i = 0; i < 5; i++) { a.Gather(Item.Wood); a.Gather(Item.Stone); }
            Build(a, Piece.Floor);
            Build(a, Piece.Wall);
            Build(a, Piece.Roof);
            Build(a, Piece.Door, 1, 1, 2);
            Build(a, Piece.Bench);
            a.Visit(Region.Harbor);
            a.Visit(Region.Wilds);
            for (int i = 0; i < 4; i++) a.Gather(Item.Iron);
            a.Loot(Beast.Moss, out _, out _, out _);
            var s = Build(a, Piece.Driller, -1, 1);
            Eq(Result.Ok, a.Craft(Recipe.IronBlade));
            a.Loot(Beast.Guard, out _, out _, out _);
            a.Visit(Region.Vault);
            a.Loot(Beast.Warden, out _, out _, out _,new VaultFinish(false,4500));
            a.Produce(Start + Interval(1));
            a.Collect(s.Id, Start + Interval(1), out _);
            a.Trade(Item.Iron, 1, false);
            var b = new Adventure(a.Snapshot(Start + 900));
            Eq(Goal.Beyond, b.CurrentGoal);
            Assert(b.Progress(Stamp.Journey).Earned);
            Eq(1, b.Bag(Item.Heart));
            Eq(6, b.Buildings.Count);
        }

        private static void FurnishingCosts()
        {
            var a = new Adventure(Start);
            Eq(Result.Locked,a.Preview(new Structure(Piece.Relay,-1,0)));
            Eq(Result.Locked,a.Preview(new Structure(Piece.Gardener,-1,0)));
            foreach (var kind in Pieces)
            {
                Assert(BuildCost(kind).Count is >= 1 and <= 3);
                var used = new HashSet<Item>();
                foreach (var cost in BuildCost(kind)) Assert(used.Add(cost.Item) && cost.Count > 0);
                var island = Rich();
                int initial = island.Bag(Item.Heart);
                if (!Facility(kind) && kind != Piece.Floor) Build(island,Piece.Floor);
                if (kind == Piece.Roof) Build(island,Piece.Wall);
                var b = Build(island,kind);
                Assert(island.Snapshot(Start).IsValid());
                if (kind == Piece.Relay) Eq(initial-1,island.Bag(Item.Heart));
                Eq(Result.Ok,island.Remove(b.Id));
                Eq(initial,island.Bag(Item.Heart));
            }
        }

        private static void Terrace()
        {
            var island = Rich();
            Eq(Result.NeedsFloor,island.Preview(new Structure(Piece.Railing,1,1)));
            Build(island,Piece.Floor);
            var rail = Build(island,Piece.Railing);
            Eq(Result.Occupied,island.Preview(new Structure(Piece.Door,1,1)));
            Eq(Result.Occupied,island.Preview(new Structure(Piece.Stairs,1,1)));
            Eq(Result.NeedsWall,island.Preview(new Structure(Piece.Roof,1,1)));
            var wall = Build(island,Piece.Wall,1,1,2);
            Build(island,Piece.Roof);
            Eq(Result.Supporting,island.Remove(wall.Id));
            Eq(Result.Ok,island.Remove(rail.Id));
            Build(island,Piece.Stairs);
            Eq(Result.Occupied,island.Preview(new Structure(Piece.Railing,1,1)));
            Build(island,Piece.Floor,2,1);
            Build(island,Piece.Railing,2,1,3);
            Eq(Result.Occupied,island.Preview(new Structure(Piece.Railing,1,1,1)));
            Assert(island.Snapshot(Start).IsValid());
        }

        private static void Repaint()
        {
            var a = Rich();
            var dock = Build(a,Piece.Gardener);
            Eq(Result.Ok,a.UpgradeHelper(dock.Id,Start+3));
            Eq(2,a.Produce(Start+3+2*Interval(2)));
            var before = a.Lookup(dock.Id).Value;
            int revision = a.Revision;
            Eq(Result.Invalid,a.Paint(dock.Id,(Finish)100));
            Eq(Result.Invalid,a.Paint(100,Finish.Lagoon));
            Eq(Result.Ok,a.Paint(dock.Id,Finish.Hearth));
            Eq(revision,a.Revision);
            Eq(Result.Ok,a.Paint(dock.Id,Finish.Lagoon));
            Eq(revision+1,a.Revision);
            var copy = a.Snapshot(Start+100);
            var restored = new Adventure(copy).Lookup(dock.Id).Value;
            before.Style = Finish.Lagoon;
            Eq(before,restored);
            before.Style = (Finish)(-1);
            copy.Buildings[0] = before;
            Assert(!copy.IsValid());
            Eq(Result.Invalid,a.Preview(before));
        }

        private static void Garden()
        {
            var a = Rich();
            var bed = Build(a,Piece.Bed);
            Eq(Result.Invalid,a.Collect(bed.Id,Start,out _));
            Eq(Result.Occupied,a.Preview(new Structure(Piece.Lantern,1,1)));
            var garden = Build(a,Piece.Gardener,-1,2);
            Build(a,Piece.Driller,-1,0);
            Build(a,Piece.Gardener,-1,1);
            Build(a,Piece.Forester,-1,3);
            Eq(Result.Limit,a.Preview(new Structure(Piece.Gardener,-1,4)));
            Assert(a.Done(Goal.Helper));
            int initial = a.Bag(Item.Berry);
            int progress = a.Collected(Item.Berry);
            Eq(4,a.Produce(Start+Interval(1)));
            Eq(Result.NotEmpty,a.Remove(garden.Id));
            Eq(Result.Ok,a.Collect(garden.Id,Start+Interval(1),out int got));
            Eq(1,got);
            Eq(initial+got,a.Bag(Item.Berry));
            Eq(progress+got,a.Collected(Item.Berry));
            Eq(Result.Ok,a.Remove(garden.Id));
        }

        private static void BulkCollection()
        {
            var a = Rich();
            var relay = Build(a,Piece.Relay);
            Eq(Result.NeedHelper,a.CanCollectAll(relay.Id,out _));
            var garden = Build(a,Piece.Gardener,2,1);
            Build(a,Piece.Driller,3,1);
            Build(a,Piece.Forester,4,1);
            Eq(Result.Invalid,a.CollectAll(garden.Id,Start));
            Eq(Result.NothingReady,a.CollectAll(relay.Id,Start));
            long now = Start+MaxOfflineSeconds;
            int expected = 3*Capacity(1);
            Eq(expected,a.Produce(now));
            Eq(Result.Ok,a.CanCollectAll(relay.Id,out int available));
            Eq(expected,available);
            int revision = a.Revision;
            Eq(Result.Ok,a.CollectAll(relay.Id,now+10));
            Eq(revision+1,a.Revision);
            Eq(expected,a.Harvested);
            Assert(a.Done(Goal.Collect));
            foreach (Item item in new[] { Item.Wood, Item.Iron, Item.Berry }) Eq(110+Capacity(1),a.Collected(item));
            Eq(Result.NothingReady,a.CollectAll(relay.Id,now+10));
            Eq(0,a.Produce(now+Interval(1)));
            var restored = new Adventure(a.Snapshot(now+Interval(1)));
            Eq(3,restored.Produce(now+10+Interval(1)));
            Eq(Result.Ok,restored.Remove(relay.Id));
            Eq(Result.Invalid,restored.CollectAll(relay.Id,now+100));
        }

        private static void RelayCapacity()
        {
            var rich = Rich();
            var relay = Build(rich,Piece.Relay);
            Build(rich,Piece.Gardener,2,0);
            Build(rich,Piece.Forester,2,1);
            Build(rich,Piece.Forester,2,2);
            rich.Produce(Start+Interval(1));
            var data = rich.Snapshot(Start+100);
            data.Bag[(int)Item.Wood] = Stack-1;
            var a = new Adventure(data);
            Eq(Result.TooFull,a.CollectAll(relay.Id,Start+100));
            Eq(0,a.Revision);
            Eq(0,a.Harvested);
            Eq(data.Bag[(int)Item.Berry],a.Bag(Item.Berry));
            foreach (var b in data.Buildings) Eq(b,a.Lookup(b.Id).Value);
            Eq(Result.Ok,a.Trade(Item.Wood,1,false));
            Eq(Result.Ok,a.CollectAll(relay.Id,Start+100));
            Eq(Stack,a.Bag(Item.Wood));
            Eq(data.Bag[(int)Item.Berry]+1,a.Bag(Item.Berry));
        }

        private static void ChimesOutOfOrder()
        {
            var a = new Adventure(Start);
            Eq(Result.Locked,a.WelcomeRay());
            Eq(Result.Locked,a.ToggleRay());
            Eq(Result.Invalid,a.Ring((Chime)32,Region.Home));
            Eq(Result.Invalid,a.Ring(Chime.Mill,Region.Harbor));
            Eq(0,a.Revision);
            for (int i = WindChimes.All.Count-1; i >= 0; i--)
            {
                Chime bell = WindChimes.All[i];
                Eq(Result.Ok,a.Ring(bell,WindChimes.Island(bell)));
                Assert(a.HasChime(bell));
                Eq(Result.AlreadyOwned,a.Ring(bell,WindChimes.Island(bell)));
                Eq(WindChimes.All.Count-i,a.ChimeCount);
                Eq(a.ChimeCount,a.Revision);
                if (i > 0) Eq(Result.Locked,a.WelcomeRay());
            }
            Assert(a.SongComplete && !a.HasRay);
            Eq(Goal.Gather,a.CurrentGoal);
            Eq(20,a.Coins);
        }

        private static void CompanionPersistence()
        {
            var a = new Adventure(Start);
            foreach (Chime c in WindChimes.All) a.Ring(c,WindChimes.Island(c));
            var b = new Adventure(a.Snapshot(Start+10));
            Eq(Result.Ok,b.WelcomeRay());
            Assert(b.RayFollowing);
            Eq(Result.AlreadyOwned,b.WelcomeRay());
            Eq(Result.Ok,b.ToggleRay());
            var cpy = new Adventure(b.Snapshot(Start+30));
            Assert(cpy.HasRay && !cpy.RayFollowing);
            Eq(Result.Ok,cpy.ToggleRay());
            Assert(cpy.RayFollowing && !b.RayFollowing && !a.HasRay);
            Eq(a.Attack,cpy.Attack);
            Eq(a.MaxHealth,cpy.MaxHealth);
        }

        private static void InvalidWindChimes()
        {
            var p = Rich().Snapshot(Start);
            p.Chimes = -1;
            Assert(!p.IsValid());
            p.Chimes = 1 << WindChimes.All.Count;
            Assert(!p.IsValid());
            p.Chimes = 1;
            p.RayJoined = true;
            Assert(!p.IsValid());
            p.RayJoined = false;
            p.RayResting = true;
            Assert(!p.IsValid());
        }

        public static void Migration(Func<Profile,string> encode, Func<string,Profile> decode)
        {
            // The fixture deliberately omits every field introduced after schema 1.
            const string v1 = "{\"Schema\":1,\"Started\":1800000000,\"Saved\":1800000007," +
                "\"Bag\":[7,2,14,0,4,0,3,0],\"Storage\":[0,0,0,0,0,0,0,0],\"Collected\":[18,12,29,0,5,0,0,0]," +
                "\"Coins\":98,\"Relics\":1,\"Visited\":7,\"Goals\":91,\"NextId\":3,\"Xp\":[53,72,23]," +
                "\"Defeated\":[2,1,0,0],\"Blade\":1,\"HighestBlade\":1,\"Buildings\":[" +
                "{\"Id\":1,\"X\":-2,\"Z\":1,\"Kind\":5,\"Rank\":1,\"Since\":1800000000}," +
                "{\"Id\":2,\"X\":2,\"Z\":0,\"Kind\":8,\"Rank\":2,\"Since\":1800000005,\"Stored\":11}]}";
            string root = Path.Combine(Path.GetTempPath(),"Windrest-migration-"+Guid.NewGuid().ToString("N"));
            string dir = Path.Combine(root,"Island-1");
            string file = Path.Combine(dir,"island.json");
            try
            {
                Directory.CreateDirectory(dir);
                File.WriteAllText(file,v1);
                var store = new IslandStore(dir,encode,decode);
                Eq(LoadState.Ready,store.Load(out Profile migrated));
                Eq(v1,File.ReadAllText(file));
                Eq(1,Directory.GetFiles(dir).Length);
                Eq(Profile.Version,migrated.Schema);
                var island = new Adventure(migrated);
                Assert(!island.HasRay && island.ChimeCount == 0);
                Eq(98,island.Coins);
                Eq(14,island.Bag(Item.Iron));
                Eq(1,island.Blade);
                Eq(11,island.Lookup(2).Value.Stored);
                Eq(1800000005L,island.Lookup(2).Value.Since);
                Eq(1,island.Produce(Start+25));
                island.Ring(Chime.Mill,Region.Home);
                store.Save(island.Snapshot(Start+26));
                store.Save(island.Snapshot(Start+29));
                Eq(LoadState.Ready,store.Load(out Profile saved));
                Assert(new Adventure(saved).HasChime(Chime.Mill));
                string[] originals = Directory.GetFiles(dir,"*.v1-*");
                Eq(1,originals.Length);
                Eq(v1,File.ReadAllText(originals[0]));
                Eq(12,saved.Buildings[1].Stored);
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root,true);
            }
        }

        public static void MigrateCompanion(Func<Profile,string> encode, Func<string,Profile> decode)
        {
            string root = Path.Combine(Path.GetTempPath(),"Windrest-upgrade-"+Guid.NewGuid().ToString("N"));
            string dir = Path.Combine(root,"Island-1");
            string file = Path.Combine(dir,"island.json");
            try
            {
                Directory.CreateDirectory(dir);
                var a = Rich();
                foreach (var id in WindChimes.All) a.Ring(id,WindChimes.Island(id));
                a.WelcomeRay();
                a.ToggleRay();
                var dock = Build(a,Piece.Forester);
                var old = a.Snapshot(Start+25);
                UseLegacyShape(old,2);
                string v2 = encode(old);
                File.WriteAllText(file,v2);
                var store = new IslandStore(dir,encode,decode);
                Eq(LoadState.Ready,store.Load(out var migrated));
                Eq(v2,File.ReadAllText(file));
                var island = new Adventure(migrated);
                Assert(island.HasRay && island.SongComplete && !island.RayFollowing);
                Eq(Finish.Hearth,island.Lookup(dock.Id).Value.Style);
                island.Paint(dock.Id,Finish.Twilight);
                store.Save(island.Snapshot(Start+30));
                Eq(LoadState.Ready,store.Load(out var saved));
                Eq(Finish.Twilight,saved.Buildings[0].Style);
                string[] originals = Directory.GetFiles(dir,"*.v2-*");
                Eq(1,originals.Length);
                Eq(v2,File.ReadAllText(originals[0]));
                File.Delete(file+".bak");
                dock.Kind = Piece.Relay;
                old.Buildings[0] = dock;
                File.WriteAllText(file,encode(old));
                Eq(LoadState.Damaged,store.Load(out _));
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root,true);
            }
        }

        public static void MigrateUntimedWins(Func<Profile,string> encode, Func<string,Profile> decode)
        {
            string root = Path.Combine(Path.GetTempPath(),"Windrest-untimed-"+Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(root);
                var p = FirstWin().Snapshot(Start+3);
                UseLegacyShape(p,3);
                string before = encode(p);
                string file = Path.Combine(root,"island.json");
                File.WriteAllText(file,before);
                var store = new IslandStore(root,encode,decode);
                Eq(LoadState.Ready,store.Load(out var migrated));
                var a = new Adventure(migrated);
                Eq(0,a.BestTime(false));
                Eq(1,a.Clears(false));
                Eq(0,a.Clears(true));
                Assert(a.EclipseOpen && !a.Has(Relic.Eclipse));
                Eq(1,a.Progress(Stamp.Treasures).Current);
                Assert(!a.Progress(Stamp.Eclipse).Earned);
                Eq(Result.Ok,Victory(a,true,9109));
                Eq(Result.Ok,a.Wear(Relic.Eclipse));
                store.Save(a.Snapshot(Start+15));
                Eq(LoadState.Ready,store.Load(out var saved));
                Eq(9109,saved.BestEclipse);
                Eq(Relic.Eclipse,saved.Equipped);
                Eq(0,saved.BestVault);
                string[] copies = Directory.GetFiles(root,"*.v3-*");
                Eq(1,copies.Length);
                Eq(before,File.ReadAllText(copies[0]));
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root,true);
            }
        }

        public static void PreservePreviousSave(Func<Profile,string> encode, Func<string,Profile> decode)
        {
            string root = Path.Combine(Path.GetTempPath(),"Windrest-revision-"+Guid.NewGuid().ToString("N"));
            string dir = Path.Combine(root,"island-1");
            var store = new IslandStore(dir,encode,decode);
            string file = Path.Combine(dir,"island.json");
            try
            {
                Eq(LoadState.Empty,store.Load(out _));
                var a = new Adventure(Start);
                store.Save(a.Snapshot(Start));
                var before = File.ReadAllText(file);
                a.Gather(Item.Stone);
                var after = a.Snapshot(Start+2);
                store.Save(after);
                store.Save(after);
                Eq(before,File.ReadAllText(file+".bak"));
                var b = new IslandStore(dir,encode,decode);
                Eq(LoadState.Ready,b.Load(out _));
                a.Gather(Item.Stone);
                b.Save(a.Snapshot(Start+3));
                bool blocked = false;
                try { store.Save(after); }
                catch (IOException) { blocked = true; }
                Assert(blocked);
                Eq(LoadState.Ready,b.Load(out var actual));
                Eq(a.Bag(Item.Stone),actual.Bag[(int)Item.Stone]);

                // The first writer may have been interrupted between flushing and renaming.
                store = new IslandStore(Path.Combine(root,"island-2"),encode,decode);
                Eq(LoadState.Empty,store.Load(out _));
                string second = Path.Combine(root,"island-2","island.json");
                Directory.CreateDirectory(Path.GetDirectoryName(second));
                File.WriteAllText(second+".pending",before);
                blocked = false;
                try { store.Save(after); }
                catch (IOException) { blocked = true; }
                Assert(blocked);
                Eq(before,File.ReadAllText(second+".pending"));
                Assert(!File.Exists(second));
                Eq(LoadState.Recovered,store.Load(out var recover));
                File.WriteAllText(second+".pending",encode(after));
                blocked = false;
                try { store.Save(recover); }
                catch (IOException) { blocked = true; }
                Assert(blocked);
                Eq(encode(after),File.ReadAllText(second+".pending"));
                Assert(!File.Exists(second));
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root,true);
            }
        }

        public static void Storage(Func<Profile, string> encode, Func<string, Profile> decode)
        {
            string root = Path.Combine(Path.GetTempPath(), "Windrest-test-" + Guid.NewGuid().ToString("N"));
            string dir = Path.Combine(root, "island-1");
            var store = new IslandStore(dir, encode, decode);
            string file = Path.Combine(dir, "island.json");
            try
            {
                Eq(LoadState.Empty, store.Load(out _));
                var a = Rich();
                Build(a, Piece.Driller);
                a.Produce(Start + Interval(1));
                store.Save(a.Snapshot(Start + Interval(1)));
                a.Gather(Item.Stone);
                store.Save(a.Snapshot(Start + 90));
                Eq(LoadState.Ready, store.Load(out var p));
                Eq(a.Bag(Item.Stone), p.Bag[(int)Item.Stone]);
                Eq(1, p.Buildings[0].Stored);
                File.WriteAllText(file, "{");
                Eq(LoadState.Recovered, store.Load(out p));
                Eq(110 - 5, p.Bag[(int)Item.Stone]);
                store.Save(p);
                Assert(Directory.GetFiles(dir, "*.previous-*").Length == 1);
                p.Schema++;
                File.WriteAllText(file, encode(p));
                Eq(LoadState.Newer, store.Load(out _));
                bool blocked = false;
                try { store.Save(a.Snapshot(Start + 120)); }
                catch (InvalidOperationException) { blocked = true; }
                Assert(blocked);

                // An interrupted initial rename leaves the only valid copy in the pending file.
                store.Archive();
                Eq(LoadState.Empty, store.Load(out _));
                Directory.CreateDirectory(dir);
                File.WriteAllText(file + ".pending", encode(a.Snapshot(Start + 140)));
                Eq(LoadState.Recovered, store.Load(out var pending));
                store.Save(pending);
                File.WriteAllText(file, "{}");
                Eq(LoadState.Recovered, store.Load(out var backup));
                Eq(pending.Coins, backup.Coins);
                store.Save(backup);
                Eq(LoadState.Ready, store.Load(out _));

                // A second process that loaded an earlier revision may not clobber newer progress.
                var other = new IslandStore(dir, encode, decode);
                Eq(LoadState.Ready, other.Load(out var stale));
                a.Gather(Item.Iron);
                store.Save(a.Snapshot(Start + 145));
                blocked = false;
                try { other.Save(stale); }
                catch (IOException) { blocked = true; }
                Assert(blocked);
                Eq(LoadState.Ready, store.Load(out var updated));
                Eq(a.Bag(Item.Iron), updated.Bag[(int)Item.Iron]);
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root, true);
            }
        }
    }
}
