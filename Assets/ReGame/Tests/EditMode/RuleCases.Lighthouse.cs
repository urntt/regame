using System;
using System.Collections.Generic;
using System.IO;
using ReGame.Core;
using static ReGame.Core.Rules;

namespace ReGame.Tests
{
    internal static partial class RuleCases
    {
        private static Adventure BeaconAt(BeaconStage stage)
        {
            var a = Rich();
            Eq(Result.Ok,a.Loot(Beast.Guard,out _,out _,out _));
            Eq(Result.Ok,Victory(a,false,8795));
            while (a.Beacon < stage) Eq(Result.Ok,a.Fulfill(a.NextRepair.Value));
            return a;
        }

        private static void RepairSequence()
        {
            var locked = Rich();
            Eq(Result.Locked,locked.Fulfill(locked.NextRepair.Value));
            Eq(Result.Invalid,locked.Fulfill(default));
            Eq(0,locked.Revision);
            var a = BeaconAt(BeaconStage.Ruins);
            int hearts = a.Bag(Item.Heart);
            for (var stage = BeaconStage.Ruins; stage < BeaconStage.Lit; stage++)
            {
                var order = a.NextRepair.Value;
                Eq(stage,order.Stage);
                int stamp = a.Revision;
                var before = a.Snapshot(Start);
                Eq(Result.Ok,a.Fulfill(order));
                Eq(Result.Invalid,a.Fulfill(order));
                Eq(stamp+1,a.Revision);
                Eq(before.Coins-order.Fee,a.Coins);
                foreach (var cost in order.Materials) Eq(before.Bag[(int)cost.Item]-cost.Count,a.Bag(cost.Item));
                Eq(before.Collected[(int)Item.Heart],a.Collected(Item.Heart));
                a = new Adventure(a.Snapshot(Start));
                Eq(stage+1,a.Beacon);
            }
            Assert(!a.NextRepair.HasValue);
            Eq(hearts-1,a.Bag(Item.Heart));
        }

        private static void RestoreHelpers()
        {
            var a = BeaconAt(BeaconStage.Ruins);
            for (int i = 0; i < HelperLimit; i++) Build(a,Piece.Driller,2,i);
            var proposal = new Structure(Piece.Gardener,-2,0);
            Eq(Result.Limit,a.Place(proposal,Start,out _));
            Eq(Result.Ok,a.Fulfill(a.NextRepair.Value));
            Eq(HelperLimit+1,a.HelperCapacity);
            Eq(Result.Ok,a.Place(proposal,Start,out _));
            Eq(Result.Limit,a.Preview(new Structure(Piece.Forester,-3,0)));
            var saved = a.Snapshot(Start);
            Assert(saved.IsValid());
            Eq(HelperLimit+1,new Adventure(saved).Buildings.Count);
            saved.Beacon = BeaconStage.Ruins;
            Assert(!saved.IsValid(),"a fifth helper requires the restored tower");
        }

        private static void FreightPrices()
        {
            foreach (var stage in new[] { BeaconStage.Dock, BeaconStage.Lit })
            foreach (var route in Lighthouse.Routes)
            {
                var p = BeaconAt(stage).Snapshot(Start);
                for (int i = 0; i < Lighthouse.Cycle(route); i++)
                {
                    p.Deliveries = i;
                    var a = new Adventure(p);
                    var order = a.Shipment(route);
                    var kinds = new HashSet<Item>();
                    int market = 0, resale = 0;
                    foreach (Cost cost in order.Materials)
                    {
                        Assert(cost.Count > 0 && kinds.Add(cost.Item));
                        Assert(Value(cost.Item,true) > 0);
                        market += Value(cost.Item,true)*cost.Count;
                        resale += Value(cost.Item,false)*cost.Count;
                    }
                    Assert(order.Payout > resale && order.Payout < market,"no positive round trip");
                    Eq(Result.Ok,a.Fulfill(order));
                    Eq(p.Coins+order.Payout,a.Coins);
                    foreach (var cost in order.Materials)
                    {
                        Eq(p.Bag[(int)cost.Item]-cost.Count,a.Bag(cost.Item));
                        Eq(p.Collected[(int)cost.Item],a.Collected(cost.Item));
                    }
                }
            }
        }

        private static void OrderRotation()
        {
            var a = BeaconAt(BeaconStage.Dock);
            var old = a.Shipment(FreightRoute.Harbor);
            var other = a.Shipment(FreightRoute.Camp);
            Eq(Result.Ok,a.Fulfill(old));
            Eq(Result.Invalid,a.Fulfill(old));
            Eq(Result.Invalid,a.Fulfill(other));
            Eq(1,a.Deliveries);
            Eq(0,a.TotalTrades);
            Assert(!a.Done(Goal.Trade));
            var revised = a.Shipment(FreightRoute.Harbor);
            Eq(Result.Ok,a.Fulfill(a.NextRepair.Value));
            Assert(!a.Current(revised));
            var lit = a.Shipment(FreightRoute.Harbor);
            Assert(lit.Payout > revised.Payout);
            Eq(Result.Ok,a.Fulfill(lit));
            Eq(2,a.Deliveries);
        }

        private static void FreightBounds()
        {
            var p = BeaconAt(BeaconStage.Dock).Snapshot(Start);
            p.Coins = MaxCoins;
            var a = new Adventure(p);
            Eq(Result.TooFull,a.Fulfill(a.Shipment(FreightRoute.Harbor)));
            Eq(0,a.Revision);
            Eq(0,a.Deliveries);
            p.Coins = 0;
            a = new Adventure(p);
            Eq(Result.NeedsCoins,a.Fulfill(a.NextRepair.Value));
            Eq(p.Bag[(int)Item.Heart],a.Bag(Item.Heart));
            p.Deliveries = int.MaxValue;
            a = new Adventure(p);
            Eq(Result.TooFull,a.Fulfill(a.Shipment(FreightRoute.Camp)));
            Eq(0,a.Revision);
        }

        private static void BeaconSupplies()
        {
            var a = FirstWin();
            var target = new PlanTarget(a.NextRepair.Value);
            var supply = target.Next(a);
            Eq(SupplyNeed.Material,supply.Need);
            Eq(Item.Wood,supply.Required.Item);
            Eq(Result.NeedItems,a.Fulfill(a.NextRepair.Value));
            Eq(0,a.Bag(Item.Wood));
            a = BeaconAt(BeaconStage.Dock);
            var cargo = a.Shipment(FreightRoute.Harbor);
            target = new PlanTarget(cargo);
            Eq(SupplyNeed.None,target.Next(a).Need);
            Build(a,Piece.Chest);
            Eq(Result.Ok,a.Transfer(Item.Wood,a.Bag(Item.Wood),true));
            Eq(SupplyNeed.Storage,target.Next(a).Need);
            int count = a.Bag(Item.Berry);
            Eq(Result.NeedItems,a.Fulfill(cargo));
            Eq(count,a.Bag(Item.Berry));
            Eq(Result.Ok,a.Fulfill(a.Shipment(FreightRoute.Camp)));
            Assert(!target.Eligible(a));
        }

        private static void UnlockSignals()
        {
            var a = BeaconAt(BeaconStage.Lit);
            Eq(Result.Invalid,a.SetSignal((Finish)256));
            Eq(Result.Locked,a.SetSignal(Finish.Lagoon));
            foreach (Finish signal in Finishes)
            {
                while (a.Deliveries < Lighthouse.RequiredDeliveries(signal))
                {
                    Eq(Result.Locked,a.SetSignal(signal));
                    Eq(Result.Ok,a.Fulfill(a.Shipment(FreightRoute.Harbor)));
                }
                Eq(Result.Ok,a.SetSignal(signal));
                a = new Adventure(a.Snapshot(Start));
                Eq(signal,a.Signal);
                Eq(Result.Ok,a.SetSignal(signal));
                Eq(0,a.Revision);
            }
        }

        private static void InvalidBeacon()
        {
            var p = Rich().Snapshot(Start);
            p.Beacon = BeaconStage.Tower;
            Assert(!p.IsValid());
            p = BeaconAt(BeaconStage.Tower).Snapshot(Start);
            p.Deliveries = 1;
            Assert(!p.IsValid());
            p.Beacon = (BeaconStage)19;
            Assert(!p.IsValid());
            p.Beacon = BeaconStage.Lit;
            p.Signal = Finish.Twilight;
            Assert(!p.IsValid());
            p.Deliveries = -1;
            p.Signal = Finish.Hearth;
            Assert(!p.IsValid());
        }

        public static void MigrateLighthouse(Func<Profile,string> encode, Func<string,Profile> decode)
        {
            string root = Path.Combine(Path.GetTempPath(),"Windrest-beacon-"+Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(root);
                var old = BeaconAt(BeaconStage.Lit).Snapshot(Start);
                UseLegacyShape(old,4);
                old.Signal = Finish.Lagoon;
                old.Deliveries = 8;
                string before = encode(old);
                string file = Path.Combine(root,"island.json");
                File.WriteAllText(file,before);
                var store = new IslandStore(root,encode,decode);
                Eq(LoadState.Ready,store.Load(out var migrated));
                Eq(BeaconStage.Ruins,migrated.Beacon);
                Eq(Finish.Hearth,migrated.Signal);
                Eq(0,migrated.Deliveries);
                Eq(old.BestVault,migrated.BestVault);
                var a = new Adventure(migrated);
                Eq(Result.Ok,a.Fulfill(a.NextRepair.Value));
                store.Save(a.Snapshot(Start+60));
                Eq(LoadState.Ready,store.Load(out var current));
                Eq(BeaconStage.Tower,current.Beacon);
                string[] copies = Directory.GetFiles(root,"*.v4-*");
                Eq(1,copies.Length);
                Eq(before,File.ReadAllText(copies[0]));
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root,true);
            }
        }
    }
}
