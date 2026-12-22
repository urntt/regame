using System;
using System.Collections.Generic;
using static ReGame.Core.Rules;

namespace ReGame.Core
{
    /// <summary>One optional, session-local target. Production upgrades follow an instance, not its location.</summary>
    public readonly struct PlanTarget : IEquatable<PlanTarget>
    {
        public readonly Piece? Part;
        public readonly Recipe? Craft;
        public readonly CabinPlan? House;
        public readonly BeaconOrder? Order;
        public readonly int HelperId;

        public PlanTarget(Piece part) : this() => Part = part;
        public PlanTarget(Recipe craft) : this() => Craft = craft;
        public PlanTarget(CabinPlan plan) : this() => House = plan;
        public PlanTarget(BeaconOrder order) : this() => Order = order;
        public PlanTarget(int helperId) : this() => HelperId = helperId;
        public bool Equals(PlanTarget other) => Part == other.Part && Craft == other.Craft && HelperId == other.HelperId &&
            Nullable.Equals(House,other.House) && Nullable.Equals(Order,other.Order);

        /// <summary>Recommend a small next investment. This never restricts which goal can be completed.</summary>
        public static PlanTarget? Suggest(Adventure game)
        {
            switch (game.CurrentGoal)
            {
                case Goal.Bench: return new PlanTarget(Piece.Bench);
                case Goal.Roof: return new PlanTarget(Piece.Roof);
                case Goal.Helper:
                case Goal.Collect when !game.Exists(Piece.Driller) && !game.Exists(Piece.Forester)
                    && !game.Exists(Piece.Gardener):
                    var drill = new PlanTarget(Piece.Driller);
                    var wood = new PlanTarget(Piece.Forester);
                    if (drill.Next(game).Need == SupplyNeed.None) return drill;
                    return wood.Next(game).Need == SupplyNeed.None ? wood : drill;
                case Goal.Forge:
                    return new PlanTarget(game.CanCraft(Recipe.IronBlade) != Result.Ok &&
                        game.CanCraft(Recipe.IronCoat) == Result.Ok ? Recipe.IronCoat : Recipe.IronBlade);
                default: return null;
            }
        }

        public bool Eligible(Adventure game)
        {
            if (Order.HasValue) return game.Current(Order.Value) && game.Defeated(Beast.Warden) > 0;
            if (House.HasValue)
            {
                var progress = game.Survey(House.Value);
                return progress.Layout == Result.Ok && !progress.Complete;
            }
            if (Part.HasValue) return (uint)Part.Value < Pieces.Count;
            if (Craft.HasValue)
            {
                if ((uint)Craft.Value >= Recipes.Count) return false;
                var plan = Plan(Craft.Value);
                return Craft == Recipe.Tonic || game.Owned(plan.Slot) < plan.Tier;
            }
            var s = game.Lookup(HelperId);
            return s.HasValue && Helper(s.Value.Kind) && s.Value.Rank < MaxHelperLevel;
        }

        /// <summary>Resolve the next prerequisite and the first missing resource without changing the save.</summary>
        public SupplyPlan Next(Adventure game)
        {
            if (!Eligible(game)) return default;
            if (Order is BeaconOrder order) return SupplyPlan.Check(game,this,default,order.Materials,order.Fee);
            if (House.HasValue) return SupplyPlan.Check(game,this,default,game.Survey(House.Value).Materials,0);
            if (Craft.HasValue)
            {
                if (!game.Exists(Piece.Bench)) return new PlanTarget(Piece.Bench).Next(game);
                Recipe step = Craft.Value;
                Blueprint desired = Plan(step);
                if (desired.Tier > game.Owned(desired.Slot)+1)
                {
                    for (int i = 0; i < Recipes.Count; i++)
                    {
                        Blueprint earlier = Plan(Recipes[i]);
                        if (earlier.Slot == desired.Slot && earlier.Tier == game.Owned(desired.Slot)+1)
                        { step = Recipes[i]; break; }
                    }
                }
                var plan = Plan(step);
                return SupplyPlan.Check(game,new PlanTarget(step),plan.Discovery,plan.Cost,plan.Coins);
            }
            if (Part.HasValue)
            {
                Piece piece = Part.Value;
                bool firstRoof = piece == Piece.Roof && !game.Exists(Piece.Roof);
                bool floor = firstRoof && !game.Exists(Piece.Floor);
                bool wall = firstRoof && !game.Exists(Piece.Wall) && !game.Exists(Piece.Door);
                Piece next = floor ? Piece.Floor : wall ? Piece.Wall : piece;
                return SupplyPlan.Check(game,new PlanTarget(next),Unlock(piece),BuildCost(piece),0,floor,wall);
            }
            int rank = game.Lookup(HelperId).Value.Rank;
            return SupplyPlan.Check(game,this,default,Upgrade(rank),UpgradeFee(rank));
        }
    }

    public enum SupplyNeed { None, Discovery, Material, Storage, Output, Coins }

    /// <summary>The amount needed is the total for the next step. Include supports for a first roof.</summary>
    public readonly struct SupplyPlan
    {
        public readonly PlanTarget Step;
        public readonly SupplyNeed Need;
        public readonly Cost Required;
        public readonly int SourceId;
        public readonly int Fee;

        private SupplyPlan(PlanTarget step, SupplyNeed need, Cost required = default, int sourceId = 0, int fee = 0)
        {
            Step = step;
            Need = need;
            Required = required;
            SourceId = sourceId;
            Fee = fee;
        }

        private static int Amount(IReadOnlyList<Cost> bill, Item item)
        {
            for (int i = 0; i < bill.Count; i++)
                if (bill[i].Item == item) return bill[i].Count;
            return 0;
        }

        internal static SupplyPlan Check(Adventure game, PlanTarget step, Cost unlock, IReadOnlyList<Cost> cost,
            int coins, bool addFloor = false, bool addWall = false)
        {
            if (!game.Discovered(unlock)) return new SupplyPlan(step,SupplyNeed.Discovery,unlock);
            for (int i = 0; i < Items.Count; i++)
            {
                var item = Items[i];
                int total = Amount(cost,item);
                if (addFloor) total += Amount(BuildCost(Piece.Floor),item);
                if (addWall) total += Amount(BuildCost(Piece.Wall),item);
                if (game.Bag(item) >= total) continue;
                var required = new Cost(item,total);
                if (game.InChest(item) > 0) return new SupplyPlan(step,SupplyNeed.Storage,required);
                for (int j = 0; j < game.Buildings.Count; j++)
                {
                    Structure s = game.Buildings[j];
                    if (Helper(s.Kind) && Product(s.Kind) == item && s.Stored > 0)
                        return new SupplyPlan(step,SupplyNeed.Output,required,s.Id);
                }
                return new SupplyPlan(step,SupplyNeed.Material,required);
            }
            if (game.Coins < coins) return new SupplyPlan(step,SupplyNeed.Coins,fee:coins);
            return new SupplyPlan(step,SupplyNeed.None);
        }
    }
}
