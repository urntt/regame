using System;
using System.Collections.Generic;
using static ReGame.Core.Rules;

namespace ReGame.Core
{
    /// <summary>Serialized copy of a single island. Scenes never write directly to this object.</summary>
    [Serializable]
    public sealed class Profile
    {
        public const int Version = 8;
        public int Schema;
        public int[] Bag, Storage, Collected, Xp, Defeated;
        public int Coins, HighestBlade, HighestCoat, Blade, Coat, Goals, Visited, TotalTrades, Harvested;
        public int Relics, NextId;
        public int Chimes;
        public int Eclipses, BestVault, BestEclipse;
        public BeaconStage Beacon;
        public Finish Signal;
        public int Deliveries;
        public FlightRecord[] Flights;
        public Finish Sail;
        public int[] Dials;
        public HarborLight Harbor;
        public int[] TideTimes;
        public Technique Technique;
        public bool RayJoined, RayResting;
        public Relic Equipped;
        public long Started, Saved;
        public List<Structure> Buildings;

        // Migrate the detached decoded object. IslandStore validates the result before exposing it to a scene.
        internal bool Migrate()
        {
            if (Schema == 1)
            {
                Chimes = 0;
                RayJoined = RayResting = false;
                Schema = 2;
            }
            if (Schema == 2)
            {
                if (Buildings == null) return false;
                for (int i = 0; i < Buildings.Count; i++)
                {
                    var part = Buildings[i];
                    if ((uint)part.Kind > (uint)Piece.Driller) return false;
                    part.Style = Finish.Hearth;
                    Buildings[i] = part;
                }
                Schema = 3;
            }
            if (Schema == 3)
            {
                Eclipses = BestVault = BestEclipse = 0;
                Schema = 4;
            }
            if (Schema == 4)
            {
                Beacon = BeaconStage.Ruins;
                Signal = Finish.Hearth;
                Deliveries = 0;
                Schema = 5;
            }
            if (Schema == 5)
            {
                Flights = new FlightRecord[FlightCourse.Count];
                Sail = Finish.Hearth;
                Schema = 6;
            }
            if (Schema == 6)
            {
                Dials = new int[PrismBoard.Count];
                Harbor = HarborLight.Waiting;
                Schema = 7;
            }
            if (Schema == 7)
            {
                if (Defeated == null || Defeated.Length != (int)Beast.Leviathan) return false;
                Array.Resize(ref Defeated,(int)Beast.Leviathan+1);
                TideTimes = new int[TideRun.Routes];
                Technique = Technique.Windburst;
                Schema = 8;
            }
            return Schema == Version;
        }

        internal Profile Copy()
        {
            var result = (Profile)MemberwiseClone();
            result.Bag = (int[])Bag.Clone();
            result.Storage = (int[])Storage.Clone();
            result.Collected = (int[])Collected.Clone();
            result.Xp = (int[])Xp.Clone();
            result.Defeated = (int[])Defeated.Clone();
            result.Flights = (FlightRecord[])Flights.Clone();
            result.Dials = (int[])Dials.Clone();
            result.TideTimes = (int[])TideTimes.Clone();
            result.Buildings = new List<Structure>(Buildings);
            return result;
        }

        private static bool ListValid(int[] a, int length, int limit)
        {
            if (a == null || a.Length != length) return false;
            foreach (int x in a) if (x < 0 || x > limit) return false;
            return true;
        }

        internal bool Owns(Relic relic) => relic == Relic.Eclipse ? Eclipses > 0 :
            (uint)relic <= (uint)Relic.Sparrow && (Relics & (1 << (int)relic)) != 0;

        internal int PilotRank
        {
            get
            {
                int rank = 0;
                foreach (var record in Flights) rank += (int)record.Medal;
                return rank;
            }
        }

        private bool ValidFlights()
        {
            if (Flights == null || Flights.Length != FlightCourse.Count || (uint)Sail >= Finishes.Count) return false;
            for (int i = 0; i < Flights.Length; i++)
                if (!Flights[i].Valid(FlightCourse.For((SkyRoute)i))) return false;
            int rank = PilotRank;
            return rank >= FlightCourse.RequiredRank(Sail) && (rank == 0 || (Visited & 1 << (int)Region.Harbor) != 0);
        }

        private bool ValidRecords()
        {
            int total = Defeated[(int)Beast.Warden];
            // A pre-timer clear has no recorded best time. Eclipse has always used the timer.
            return Eclipses >= 0 && BestVault >= 0 && BestEclipse >= 0 &&
                (Eclipses == 0 || Eclipses < total) && (Eclipses > 0) == (BestEclipse > 0) &&
                (BestVault == 0 || total > Eclipses);
        }

        /// <summary>Checks the persisted shape and references before loading any state into a live scene.</summary>
        public bool IsValid()
        {
            if (Schema != Version || Started < 1 || Saved < Started || NextId < 1 || NextId == int.MaxValue ||
                Coins < 0 || Coins > MaxCoins || Harvested < 0 || TotalTrades < 0 || Goals < 0 || Visited < 0 ||
                !PrismBoard.Valid(Dials,Harbor,Visited) || !WindChimes.Valid(Chimes,RayJoined,RayResting) ||
                Blade < 0 || HighestBlade < Blade || HighestBlade > MaxTier ||
                Coat < 0 || HighestCoat < Coat || HighestCoat > MaxTier ||
                !Owns(Equipped) || (Relics & 1) == 0 || (uint)Relics >= (1u << (int)Relic.Eclipse) ||
                !ListValid(Bag, Items.Count, Stack) || !ListValid(Storage, Items.Count, Stack) ||
                !ListValid(Collected, Items.Count, int.MaxValue) || !ListValid(Defeated, (int)Beast.Leviathan+1, int.MaxValue) ||
                !ValidRecords() || !ValidFlights() || !TideRun.Valid(this) ||
                !ListValid(Xp, 3, SkillXp(MaxSkill)) || Buildings == null ||
                Buildings.Count > 1024) return false;
            if (!Lighthouse.Valid(Beacon,Deliveries,Signal,Defeated[(int)Beast.Warden] > 0)) return false;
            return Construction.ValidLayout(Buildings, NextId, Storage, Lighthouse.HelperCapacity(Beacon));
        }
    }

    /// <summary>Permanent changes for one save. Only successful operations advance the revision.</summary>
    public sealed partial class Adventure
    {
        private readonly Profile data;

        public Adventure(long now)
        {
            if (now < 1) throw new ArgumentOutOfRangeException(nameof(now));
            data = new Profile
            {
                Schema = Profile.Version, Started = now, Saved = now, NextId = 1,
                Coins = 20, Relics = 1, Visited = 1, Buildings = new List<Structure>(),
                Bag = new int[Items.Count], Storage = new int[Items.Count], Collected = new int[Items.Count],
                Defeated = new int[(int)Beast.Leviathan+1], Xp = new int[3], Flights = new FlightRecord[FlightCourse.Count],
                Dials = new int[PrismBoard.Count], TideTimes = new int[TideRun.Routes]
            };
            data.Bag[(int)Item.Berry] = 5;
        }

        public Adventure(Profile snapshot)
        {
            if (snapshot == null || !snapshot.IsValid()) throw new ArgumentException("Invalid island profile.");
            data = snapshot.Copy();
        }

        public Profile Snapshot(long now)
        {
            data.Saved = Math.Max(now, data.Saved);
            return data.Copy();
        }

        public int Revision { get; private set; }
        public int Coins => data.Coins;
        public long Started => data.Started;
        public long Saved => data.Saved;
        public int Blade => data.Blade;
        public int Coat => data.Coat;
        public int Owned(Gear gear) => gear == Gear.Blade ? data.HighestBlade : data.HighestCoat;
        public int Bag(Item item) => data.Bag[(int)item];
        public int InChest(Item item) => data.Storage[(int)item];
        public int Collected(Item item) => data.Collected[(int)item];
        public int Xp(Profession skill) => data.Xp[(int)skill];
        public int Skill(Profession skill) => Level(Xp(skill));
        public int Defeated(Beast beast) => data.Defeated[(int)beast];
        public bool Visited(Region zone) => (data.Visited & (1 << (int)zone)) != 0;
        public bool Done(Goal goal) => (data.Goals & (1 << (int)goal)) != 0;
        public bool VaultOpen => Defeated(Beast.Guard) > 0;
        public Relic Equipped => data.Equipped;
        public bool Has(Relic relic) => data.Owns(relic);
        public int MaxHealth => Stats.MaxHealth;
        public int Defense => Stats.Defense;
        public int Attack => Stats.Attack;
        public int CritPercent => Stats.CritPercent;
        public int TotalTrades => data.TotalTrades;
        public int Harvested => data.Harvested;

        public Goal CurrentGoal
        {
            get
            {
                for (Goal goal = 0; goal < Goal.Beyond; goal++)
                    if (!Done(goal)) return goal;
                return Goal.Beyond;
            }
        }

        // Record milestones when they happen, even if the player explores out of journal order.
        private void Complete(Goal goal)
        {
            if (Done(goal)) return;
            data.Goals |= 1 << (int)goal;
            data.Coins = Math.Min(MaxCoins, data.Coins + GoalCoins(goal));
        }

        public void Visit(Region zone)
        {
            if (zone != Region.Tideforge) EndTide();
            if (Visited(zone)) return;
            data.Visited |= 1 << (int)zone;
            if (zone == Region.Harbor) Complete(Goal.Harbor);
            Revision++;
        }

        private static int Increase(int current, int count) => (int)Math.Min(int.MaxValue, (long)current + count);

        private int Deposit(Item item, int count, bool found)
        {
            int index = (int)item;
            count = Math.Min(Stack - data.Bag[index], count);
            data.Bag[index] += count;
            if (found) data.Collected[index] = Increase(data.Collected[index], count);
            return count;
        }

        private void Discoveries()
        {
            if (Collected(Item.Wood) >= WoodGoal && Collected(Item.Stone) >= StoneGoal) Complete(Goal.Gather);
            if (Collected(Item.Iron) >= OreGoal) Complete(Goal.Ore);
        }

        private void Practice(Profession skill, int amount)
        {
            data.Xp[(int)skill] = Math.Min(SkillXp(MaxSkill), Xp(skill) + amount);
        }

        public static Profession TradeSkill(Item item) =>
            item == Item.Wood || item == Item.Berry ? Profession.Woodcutting : Profession.Mining;

        /// <summary>Returns the harvest at this skill level. Every three levels grant an extra unit.</summary>
        public int Yield(Item item)
        {
            int basic = item switch
            {
                Item.Wood => 5, Item.Stone => 4, Item.Iron => 4, Item.Crystal => 2, Item.Berry => 3, _ => 0
            };
            return basic == 0 ? 0 : basic + (Skill(TradeSkill(item)) - 1) / 3;
        }

        public Result Gather(Item item)
        {
            int count = Yield(item);
            if (count == 0) return Result.Invalid;
            if (Bag(item) > Stack - count) return Result.TooFull;
            Deposit(item, count, true);
            Practice(TradeSkill(item), count * (item == Item.Crystal ? 8 : 3));
            Discoveries();
            Revision++;
            return Result.Ok;
        }

        /// <summary>Apply one defeat, including rewards and the timer together. Only a Warden needs
        /// a positive finish time. Invalid, locked or over-capacity claims leave all counters untouched.</summary>
        public Result Loot(Beast beast, out Item item, out int quantity, out int coins, VaultFinish finish = default)
        {
            item = beast == Beast.Warden ? Item.Heart : Item.Amber;
            coins = quantity = 0;
            if ((uint)beast > (uint)Beast.Warden) return Result.Invalid;
            if (beast == Beast.Warden)
            {
                if (!VaultOpen || finish.Eclipse && !EclipseOpen) return Result.Locked;
                if (finish.Time <= 0) return Result.Invalid;
                if (Defeated(beast) == int.MaxValue) return Result.TooFull;
            }
            else if (finish.Eclipse || finish.Time != 0) return Result.Invalid;
            quantity = beast switch
            {
                Beast.Guard => 3, Beast.Wisp => 2, Beast.Warden => finish.Hearts, _ => 1
            };
            coins = beast switch { Beast.Moss => 4, Beast.Wisp => 7, Beast.Guard => 20, _ => 64 };
            if (Bag(item) > Stack - quantity || Coins > MaxCoins - coins) return Result.TooFull;
            Deposit(item, quantity, true);
            data.Coins += coins;
            data.Defeated[(int)beast] = Increase(Defeated(beast), 1);
            Practice(Profession.Combat, beast switch
            {
                Beast.Moss => 12, Beast.Wisp => 18, Beast.Guard => 42, _ => 85
            });
            Complete(Goal.Battle);
            if (beast == Beast.Guard) Complete(Goal.Elite);
            if (beast == Beast.Warden)
            {
                RecordWin(finish);
                // Rotate the first three relics. Repeated clears always yield another Heart.
                Relic treasure = DropForClear(Defeated(Beast.Warden));
                data.Relics |= 1 << (int)treasure;
                if (Defeated(beast) == 1) data.Equipped = treasure;
                Complete(Goal.Vault);
            }
            Revision++;
            return Result.Ok;
        }

        public static Relic DropForClear(int wins) => (Relic)(1 + (Math.Max(wins, 1) - 1) % 3);

        public bool Discovered(Cost condition) => Collected(condition.Item) >= condition.Count;

        private Result CanAfford(IReadOnlyList<Cost> costs, int fee = 0, int count = 1)
        {
            if (Coins < fee * count) return Result.NeedsCoins;
            for (int i = 0; i < costs.Count; i++)
                if (Bag(costs[i].Item) < costs[i].Count * count) return Result.NeedItems;
            return Result.Ok;
        }

        private void Pay(IReadOnlyList<Cost> costs, int fee = 0, int count = 1)
        {
            for (int i = 0; i < costs.Count; i++) data.Bag[(int)costs[i].Item] -= costs[i].Count * count;
            data.Coins -= fee * count;
        }

        /// <summary>Number of tonics available in one operation, including the output stack limit.</summary>
        public int BrewLimit()
        {
            if (!Exists(Piece.Bench)) return 0;
            var plan = Plan(Recipe.Tonic);
            if (!Discovered(plan.Discovery)) return 0;
            int available = Stack - Bag(Item.Tonic);
            if (plan.Coins > 0) available = Math.Min(available, Coins / plan.Coins);
            for (int i = 0; i < plan.Cost.Count; i++)
                available = Math.Min(available, Bag(plan.Cost[i].Item) / plan.Cost[i].Count);
            return available;
        }

        public Result CanCraft(Recipe recipe, int count = 1)
        {
            if (count < 1 || count > BatchLimit(recipe)) return Result.Invalid;
            var plan = Plan(recipe);
            if (!Discovered(plan.Discovery)) return Result.Locked;
            if (recipe == Recipe.Tonic)
            {
                if (Bag(Item.Tonic) > Stack - count) return Result.TooFull;
            }
            else
            {
                if (Owned(plan.Slot) >= plan.Tier) return Result.AlreadyOwned;
                if (Owned(plan.Slot) + 1 != plan.Tier) return Result.Locked;
            }
            if (!Exists(Piece.Bench)) return Result.NeedBench;
            return CanAfford(plan.Cost, plan.Coins, count);
        }

        /// <summary>Craft and equip one new gear tier, or brew the full requested batch. No partial charge.</summary>
        public Result Craft(Recipe recipe, int count = 1)
        {
            var result = CanCraft(recipe, count);
            if (result != Result.Ok) return result;
            var plan = Plan(recipe);
            Pay(plan.Cost, plan.Coins, count);
            if (recipe == Recipe.Tonic) Deposit(Item.Tonic, count, false);
            else
            {
                if (plan.Slot == Gear.Blade) data.HighestBlade = data.Blade = plan.Tier;
                else data.HighestCoat = data.Coat = plan.Tier;
                Complete(Goal.Forge);
            }
            Revision++;
            return Result.Ok;
        }

        public Result Trade(Item item, int quantity, bool buy)
        {
            if ((uint)item >= Items.Count || quantity <= 0 || quantity > Stack) return Result.Invalid;
            int price = Value(item, buy);
            if (price == 0) return Result.Locked;
            int payment = price * quantity;
            if (buy && Coins < payment) return Result.NeedsCoins;
            if (!buy && Bag(item) < quantity) return Result.NeedItems;
            if (buy ? Bag(item) + quantity > Stack : Coins > MaxCoins - payment) return Result.TooFull;
            data.Bag[(int)item] += buy ? quantity : -quantity;
            data.Coins += buy ? -payment : payment;
            data.TotalTrades = Increase(data.TotalTrades, 1);
            Complete(Goal.Trade);
            Revision++;
            return Result.Ok;
        }

        public Result Transfer(Item item, int quantity, bool store)
        {
            if ((uint)item >= Items.Count || quantity <= 0 || quantity > Stack) return Result.Invalid;
            if (!Exists(Piece.Chest)) return Result.Locked;
            int[] source = store ? data.Bag : data.Storage, dest = store ? data.Storage : data.Bag;
            int i = (int)item;
            if (source[i] < quantity) return Result.NeedItems;
            if (dest[i] + quantity > Stack) return Result.TooFull;
            source[i] -= quantity;
            dest[i] += quantity;
            Revision++;
            return Result.Ok;
        }

        public Result Eat(Item food, ref int hp)
        {
            if (food != Item.Berry && food != Item.Tonic) return Result.Invalid;
            if (hp <= 0 || hp >= MaxHealth) return Result.FullHealth;
            if (Bag(food) < 1) return Result.NeedItems;
            hp = Math.Min(MaxHealth, hp + (food == Item.Berry ? BerryHeal : TonicHeal));
            data.Bag[(int)food]--;
            Revision++;
            return Result.Ok;
        }
    }
}
