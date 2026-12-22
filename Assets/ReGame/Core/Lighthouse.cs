using System;
using System.Collections.Generic;

namespace ReGame.Core
{
    public enum BeaconStage { Ruins, Tower, Dock, Lit }
    public enum FreightRoute { Harbor, Camp, Observatory }

    /// <summary>The work the traveler actually saw. Including the round rejects stale cargo confirmations.</summary>
    public readonly struct BeaconOrder : IEquatable<BeaconOrder>
    {
        public readonly BeaconStage Stage;
        public readonly FreightRoute? Route;
        public readonly int Round;
        public readonly IReadOnlyList<Cost> Materials;
        public readonly int Fee, Payout;

        internal BeaconOrder(BeaconStage stage, IReadOnlyList<Cost> bill, int fee)
        {
            Stage = stage;
            Route = null;
            Round = 0;
            Materials = bill;
            Fee = fee;
            Payout = 0;
        }

        internal BeaconOrder(BeaconStage stage, FreightRoute route, int round, IReadOnlyList<Cost> bill)
        {
            Stage = stage;
            Route = route;
            Round = round;
            Materials = bill;
            Fee = 0;
            int basis = 0;
            for (int i = 0; i < bill.Count; i++)
                basis += Rules.Value(bill[i].Item,false)*bill[i].Count;
            Payout = basis * Lighthouse.PricePercent(stage) / 100;
        }

        public bool Equals(BeaconOrder other) => Stage == other.Stage && Route == other.Route && Round == other.Round &&
            ReferenceEquals(Materials,other.Materials) && Fee == other.Fee && Payout == other.Payout;
    }

    /// <summary>Only progress is saved. Reconstruct each quote from the active stage and delivery count.</summary>
    public static class Lighthouse
    {
        public static readonly IReadOnlyList<FreightRoute> Routes =
            Array.AsReadOnly((FreightRoute[])Enum.GetValues(typeof(FreightRoute)));

        private static Cost Wood(int n) => new Cost(Item.Wood,n);
        private static Cost Stone(int n) => new Cost(Item.Stone,n);
        private static Cost Berry(int n) => new Cost(Item.Berry,n);
        private static Cost Iron(int n) => new Cost(Item.Iron,n);
        private static Cost Amber(int n) => new Cost(Item.Amber,n);
        private static Cost Crystal(int n) => new Cost(Item.Crystal,n);
        private static IReadOnlyList<Cost> Bill(params Cost[] bill) => Array.AsReadOnly(bill);

        private static readonly BeaconOrder[] Repairs =
        {
            new BeaconOrder(BeaconStage.Ruins,Bill(Wood(24),Stone(18)),45),
            new BeaconOrder(BeaconStage.Tower,Bill(Wood(18),Iron(16),Amber(7)),85),
            new BeaconOrder(BeaconStage.Dock,Bill(Crystal(10),Amber(6),new Cost(Item.Heart,1)),120)
        };

        // One route can be filled entirely from helpers. The other two reward active exploration.
        private static readonly IReadOnlyList<Cost>[][] Cargo =
        {
            new[] { Bill(Wood(14),Berry(8)), Bill(Iron(7),Berry(10)), Bill(Wood(16),Iron(6)), Bill(Wood(8),Berry(16)) },
            new[] { Bill(Stone(16),Iron(8)), Bill(Stone(12),Wood(18)), Bill(Stone(10),Amber(6)) },
            new[] { Bill(Crystal(5),Amber(5)), Bill(Crystal(4),Iron(9)), Bill(Amber(7),Berry(9)), Bill(Crystal(6),Wood(12)),
                Bill(Amber(5),Iron(8)) }
        };

        private static readonly int[] Unlocks = { 0, 1, 3, 6 };

        public static int HelperCapacity(BeaconStage stage) => Rules.HelperLimit + (stage >= BeaconStage.Tower ? 1 : 0);
        public static int PricePercent(BeaconStage stage) => stage == BeaconStage.Lit ? 170 : 140;
        public static int RequiredDeliveries(Finish color) => Unlocks[(int)color];
        public static int Cycle(FreightRoute route) => Cargo[(int)route].Length;

        internal static BeaconOrder? Repair(BeaconStage stage) =>
            (uint)stage < Repairs.Length ? Repairs[(int)stage] : null;

        internal static BeaconOrder Shipment(BeaconStage stage, FreightRoute route, int round)
        {
            if ((uint)route >= Routes.Count) throw new ArgumentOutOfRangeException(nameof(route));
            return new BeaconOrder(stage,route,round,Cargo[(int)route][round%Cycle(route)]);
        }

        internal static bool Valid(BeaconStage stage, int deliveries, Finish signal, bool won)
        {
            if ((uint)stage > (uint)BeaconStage.Lit || (stage != BeaconStage.Ruins && !won) ||
                deliveries < 0 || (stage < BeaconStage.Dock && deliveries > 0) ||
                (uint)signal >= Unlocks.Length || (stage != BeaconStage.Lit && signal != Finish.Hearth)) return false;
            return deliveries >= RequiredDeliveries(signal);
        }
    }

    public sealed partial class Adventure
    {
        public BeaconStage Beacon => data.Beacon;
        public int Deliveries => data.Deliveries;
        public Finish Signal => data.Signal;
        public int HelperCapacity => Lighthouse.HelperCapacity(Beacon);
        public BeaconOrder? NextRepair => Lighthouse.Repair(Beacon);

        public BeaconOrder Shipment(FreightRoute route) => Lighthouse.Shipment(Beacon,route,Deliveries);

        public bool Current(BeaconOrder order)
        {
            if (order.Route.HasValue)
                return Beacon >= BeaconStage.Dock && Shipment(order.Route.Value).Equals(order);
            return NextRepair is BeaconOrder candidate && candidate.Equals(order);
        }

        /// <summary>Repairs and cargo consume bag items only. A full wallet or a stale quote rejects the entire load.</summary>
        public Result CanFulfill(BeaconOrder order)
        {
            if (!Current(order)) return Result.Invalid;
            if (Defeated(Beast.Warden) == 0) return Result.Locked;
            if (Coins > Rules.MaxCoins-order.Payout || order.Route.HasValue && Deliveries == int.MaxValue)
                return Result.TooFull;
            return CanAfford(order.Materials,order.Fee);
        }

        public Result Fulfill(BeaconOrder order)
        {
            var check = CanFulfill(order);
            if (check != Result.Ok) return check;
            Pay(order.Materials,order.Fee);
            if (order.Route.HasValue)
            {
                data.Coins += order.Payout;
                data.Deliveries++;
            }
            else data.Beacon++;
            Revision++;
            return Result.Ok;
        }

        public Result SetSignal(Finish color)
        {
            if ((uint)color >= Rules.Finishes.Count) return Result.Invalid;
            if (Beacon != BeaconStage.Lit || Deliveries < Lighthouse.RequiredDeliveries(color)) return Result.Locked;
            if (color != data.Signal)
            {
                data.Signal = color;
                Revision++;
            }
            return Result.Ok;
        }
    }
}
