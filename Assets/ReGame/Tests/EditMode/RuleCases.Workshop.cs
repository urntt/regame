using ReGame.Core;
using static ReGame.Core.Rules;

namespace ReGame.Tests
{
    internal static partial class RuleCases
    {
        private static Adventure Workshop()
        {
            var game = Rich();
            Build(game,Piece.Bench,-2,0);
            Build(game,Piece.Chest,-3,0);
            return game;
        }

        private static void TonicBatch()
        {
            var a = Rich();
            Eq(0,a.BrewLimit());
            Eq(Result.NeedBench,a.Craft(Recipe.Tonic,3));
            Build(a,Piece.Bench);
            int revision = a.Revision;
            int available = a.BrewLimit();
            Eq(55,available);
            Eq(Result.NeedItems,a.Craft(Recipe.Tonic,available+1));
            Eq(110,a.Bag(Item.Berry));
            Eq(Result.Ok,a.Craft(Recipe.Tonic,available));
            Eq(revision+1,a.Revision);
            Eq(0,a.Bag(Item.Berry));
            Eq(165,a.Bag(Item.Tonic));
            Eq(110,a.Collected(Item.Tonic));
            Eq(0,a.BrewLimit());
            Assert(!a.Done(Goal.Forge));
            Eq(165,new Adventure(a.Snapshot(Start)).Bag(Item.Tonic));
        }

        private static void BatchLimits()
        {
            var data = Workshop().Snapshot(Start);
            data.Bag[(int)Item.Tonic] = Stack-2;
            var a = new Adventure(data);
            Eq(2,a.BrewLimit());
            Eq(Result.TooFull,a.Craft(Recipe.Tonic,3));
            foreach (int n in new[] { int.MinValue, -1, 0, Stack/2+1, int.MaxValue })
            {
                Eq(Result.Invalid,a.Craft(Recipe.Tonic,n));
                Assert(!new PlanTarget(Recipe.Tonic,n).Eligible(a));
            }
            Eq(Result.Invalid,a.Craft(Recipe.IronBlade,2));
            Eq(Result.Invalid,a.Craft((Recipe)999));
            Eq(Result.Invalid,a.Transfer((Item)(-1),1,true));
            Eq(Result.Invalid,a.Trade((Item)900,1,false));
            Eq(0,a.Revision);
            Eq(110,a.Bag(Item.Berry));
            Eq(Result.Ok,a.Craft(Recipe.Tonic,2));
            Eq(0,a.BrewLimit());
            Eq(Stack,a.Bag(Item.Tonic));
            Eq(106,a.Bag(Item.Berry));
            Eq(Result.TooFull,a.Craft(Recipe.Tonic));
            Eq(1,a.Revision);
        }

        private static void TonicPlan()
        {
            var a = Workshop();
            var target = new PlanTarget(Recipe.Tonic,5);
            Assert(!target.Equals(new PlanTarget(Recipe.Tonic)));
            Eq(Result.Ok,a.Transfer(Item.Berry,107,true));
            var supply = target.Next(a);
            Assert(supply.Step.Equals(target));
            Eq(10,supply.RequiredFor(Item.Berry));
            Eq(10,supply.Required.Count);
            Eq(SupplyNeed.Storage,supply.Need);
            var list = a.Packing(target,false);
            Eq(7,list.Count(Item.Berry));
            Eq(7,list.Total);
            Eq(Result.Ok,a.Pack(list));
            Eq(100,a.InChest(Item.Berry));
            Eq(SupplyNeed.None,target.Next(a).Need);
            Eq(Result.Ok,a.Craft(Recipe.Tonic,target.Quantity));
            Eq(0,a.Bag(Item.Berry));
            Eq(115,a.Bag(Item.Tonic));
        }

        private static void PackCabin()
        {
            var a = Workshop();
            int revision = a.Revision;
            var target = new PlanTarget(new CabinPlan(2,0,2));
            var order = a.Packing(target,true);
            Eq(a.Bag(Item.Wood)-16,order.Count(Item.Wood));
            Eq(a.Bag(Item.Stone)-4,order.Count(Item.Stone));
            Eq(0,order.Count(Item.Berry));
            Eq(0,order.Count(Item.Tonic));
            Eq(revision,a.Revision);
            int money = a.Coins;
            Eq(Result.Ok,a.Pack(order));
            Eq(revision+1,a.Revision);
            Eq(Result.NothingReady,a.Pack(order));
            Eq(revision+1,a.Revision);
            Eq(money,a.Coins);
            Eq(16,a.Bag(Item.Wood));
            Eq(4,a.Bag(Item.Stone));
            Eq(0,a.Bag(Item.Iron));
            Eq(110,a.Bag(Item.Tonic));
            Eq(110,a.Bag(Item.Berry));
            Eq(110,a.Collected(Item.Wood));
            Eq(0,a.TotalTrades);
            Eq(SupplyNeed.None,target.Next(a).Need);
            var loaded = new Adventure(a.Snapshot(Start));
            Eq(110,loaded.InChest(Item.Heart));
            for (int i = 0; i < CabinPlan.Steps; i++)
                Eq(Result.Ok,loaded.Place(target.House.Value.Step(i),Start,out _));
            Eq(0,loaded.Bag(Item.Wood));
            Eq(0,loaded.Bag(Item.Stone));
            Eq(Result.Locked,loaded.Packing(target,false).Status);
        }

        private static void PackPrerequisites()
        {
            var a = Workshop();
            var next = new PlanTarget(Recipe.DawnBlade);
            Eq(Result.Ok,a.Pack(a.Packing(null,true)));
            Eq(Result.Locked,a.Packing(null,false).Status);
            var pull = a.Packing(next,false);
            Eq(9,pull.Total);
            Eq(0,pull.Count(Item.Heart));
            Eq(5,pull.Count(Item.Iron));
            Eq(Result.Ok,a.Pack(pull));
            Eq(Result.Ok,a.Craft(Recipe.IronBlade));
            Eq(Recipe.WindBlade,next.Next(a).Step.Craft.Value);
            Eq(4,a.Packing(next,false).Count(Item.Crystal));
            var house = new PlanTarget(Piece.Roof);
            var roof = a.Packing(house,false);
            Eq(8,roof.Count(Item.Wood));
            Eq(2,roof.Count(Item.Stone));
            Eq(Result.Ok,a.Pack(roof));
            Build(a,Piece.Floor,2,0);
            Build(a,Piece.Wall,2,0);
            Build(a,Piece.Roof,2,0);
            Eq(0,a.Bag(Item.Wood));
            Eq(0,a.Bag(Item.Stone));
        }

        private static void PackCapacity()
        {
            var data = Workshop().Snapshot(Start);
            data.Storage[(int)Item.Iron] = Stack-2;
            data.Storage[(int)Item.Stone] = Stack;
            var a = new Adventure(data);
            var order = a.Packing(null,true);
            Eq(2,order.Count(Item.Iron));
            Eq(0,order.Count(Item.Stone));
            int stone = a.Bag(Item.Stone);
            Eq(Result.Ok,a.Pack(order));
            Eq(108,a.Bag(Item.Iron));
            Eq(Stack,a.InChest(Item.Iron));
            Eq(stone,a.Bag(Item.Stone));
            Eq(Result.NothingReady,a.Packing(null,true).Status);
            data = a.Snapshot(Start);
            data.Storage[(int)Item.Wood] = 1;
            var partial = new Adventure(data);
            var bench = new PlanTarget(Piece.Bench);
            var needed = partial.Packing(bench,false);
            Eq(1,needed.Total);
            Eq(Result.Ok,partial.Pack(needed));
            Eq(SupplyNeed.Material,bench.Next(partial).Need);
        }

        private static void StalePacking()
        {
            var a = Rich();
            Eq(Result.Locked,a.Packing(null,true).Status);
            Eq(Result.Invalid,a.Pack(null));
            Build(a,Piece.Chest);
            var spare = a.Packing(null,true);
            Eq(Result.Ok,a.Transfer(Item.Iron,3,true));
            int stamp = a.Revision;
            Eq(Result.Invalid,a.Pack(spare));
            Eq(stamp,a.Revision);
            Eq(0,a.InChest(Item.Wood));
            Eq(3,a.InChest(Item.Iron));
            var b = BeaconAt(BeaconStage.Lit);
            Build(b,Piece.Chest);
            var cargo = b.Shipment(FreightRoute.Harbor);
            var plan = b.Packing(new PlanTarget(cargo),true);
            Eq(Result.Ok,b.Fulfill(cargo));
            Eq(Result.Locked,b.Pack(plan));
            Eq(0,b.InChest(Item.Iron));
        }
    }
}
