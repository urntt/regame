using System;
using System.Collections.Generic;

namespace ReGame.Core
{
    // Numeric values in these lists are save identifiers. Append, never reorder.
    public enum Item { Wood, Stone, Iron, Crystal, Amber, Heart, Berry, Tonic }
    public enum Profession { Woodcutting, Mining, Combat }
    public enum Gear { Blade, Coat }
    public enum Recipe { IronBlade, IronCoat, WindBlade, WindCoat, DawnBlade, DawnCoat, Tonic }
    public enum Piece { Floor, Wall, Door, Roof, Stairs, Bench, Chest, Forester, Driller, Bed, Lantern, Gardener, Relay, Railing }
    public enum Finish { Hearth, Lagoon, Orchard, Twilight }
    public enum Beast { Moss, Wisp, Guard, Warden, Leviathan }
    public enum Relic { None, Falcon, Turtle, Sparrow, Eclipse }
    public enum Goal
    {
        Gather, Bench, Roof, Harbor, Ore, Battle, Helper, Forge, Elite, Vault, Collect, Trade, Beyond
    }

    /// <summary>Every refusal leaves inventory, unlocks and placement state unchanged.</summary>
    public enum Result
    {
        Ok, Locked, NeedItems, TooFull, Invalid, AlreadyOwned, NeedsCoins, OffGrid, Occupied, NeedsFloor,
        NeedsWall, Supporting, NotEmpty, Capacity, NothingReady, Limit, FullHealth, OutOfRange, Blocked,
        NeedBench, NeedHelper, NeedHome, LowMana, Cooldown
    }

    public readonly struct Cost
    {
        public readonly Item Item;
        public readonly int Count;
        public Cost(Item item, int count) { Item = item; Count = count; }
    }

    public sealed class Blueprint
    {
        public readonly int Tier;
        public readonly Gear Slot;
        public readonly Cost Discovery;
        public readonly IReadOnlyList<Cost> Cost;
        public readonly int Coins;

        public Blueprint(int tier, Gear slot, Cost discovery, int coins, params Cost[] cost)
        {
            Tier = tier;
            Slot = slot;
            Discovery = discovery;
            Cost = Array.AsReadOnly(cost);
            Coins = coins;
        }
    }

    /// <summary>Single tuning table shared by the inventory, workbench, merchants and the island.</summary>
    public static class Rules
    {
        public const int Stack = 9999;
        public const int MaxCoins = 9999999;
        public const int MaxSkill = 10;
        public const int MaxTier = 3;
        public const int MaxHelperLevel = 3;
        public const int HelperLimit = 4;
        public const int MaxOfflineSeconds = 12 * 60 * 60;
        public const int AutosaveSeconds = 60;
        public const int WoodGoal = 8;
        public const int StoneGoal = 6;
        public const int OreGoal = 10;
        public const float Tile = 3f;
        public const int RadiusX = 5;
        public const int RadiusZ = 4;
        public const int TonicHeal = 64;
        public const int BerryHeal = 22;
        public const int BurstCost = 32;
        public const int MaxMana = 100;
        public static readonly IReadOnlyList<Item> Items = Array.AsReadOnly((Item[])Enum.GetValues(typeof(Item)));
        public static readonly IReadOnlyList<Recipe> Recipes = Array.AsReadOnly((Recipe[])Enum.GetValues(typeof(Recipe)));
        public static readonly IReadOnlyList<Piece> Pieces = Array.AsReadOnly((Piece[])Enum.GetValues(typeof(Piece)));
        public static readonly IReadOnlyList<Finish> Finishes = Array.AsReadOnly((Finish[])Enum.GetValues(typeof(Finish)));

        private static readonly int[] Experience = { 0, 25, 63, 118, 190, 296, 450, 655, 950, 1375 };
        private static readonly int[] SellPrice = { 2, 2, 6, 12, 10, 65, 3, 13 };
        private static readonly int[] BuyPrice = { 5, 5, 18, 39, 28, 0, 8, 33 };
        private static readonly int[] AttackByTier = { 13, 24, 34, 46 };
        private static readonly int[] ArmorByTier = { 0, 19, 32, 45 };
        private static readonly int[] HelperTicks = { 0, 32, 19, 11 };
        private static readonly int[] HelperCaps = { 0, 24, 64, 144 };
        private static readonly Cost[] BuildingUnlocks =
        {
            default, default, default, default, default, default, default,
            new Cost(Item.Wood, 14), new Cost(Item.Iron, OreGoal),
            default, default, new Cost(Item.Berry, 6), new Cost(Item.Heart, 1), default
        };

        private static Cost W(int n) => new Cost(Item.Wood, n);
        private static Cost S(int n) => new Cost(Item.Stone, n);
        private static Cost I(int n) => new Cost(Item.Iron, n);
        private static Cost C(int n) => new Cost(Item.Crystal, n);
        private static Cost A(int n) => new Cost(Item.Amber, n);
        private static Cost H(int n) => new Cost(Item.Heart, n);
        private static IReadOnlyList<Cost> Bill(params Cost[] cost) => Array.AsReadOnly(cost);

        private static readonly Blueprint[] Plans =
        {
            new Blueprint(1, Gear.Blade, I(5), 0, W(3), I(5), A(1)),
            new Blueprint(1, Gear.Coat, I(8), 0, I(6), S(5), A(2)),
            new Blueprint(2, Gear.Blade, C(4), 24, I(7), C(4), A(4)),
            new Blueprint(2, Gear.Coat, C(5), 30, I(9), C(4), A(3)),
            new Blueprint(3, Gear.Blade, H(1), 70, C(7), A(6), H(1)),
            new Blueprint(3, Gear.Coat, H(1), 70, I(12), C(5), H(1)),
            new Blueprint(0, Gear.Blade, default, 0, new Cost(Item.Berry, 2))
        };
        private static readonly IReadOnlyList<Cost>[] BuildCosts =
        {
            Bill(W(3), S(2)), Bill(W(2)), Bill(W(2), S(1)), Bill(W(3)), Bill(W(2), S(1)), Bill(W(4), S(3)),
            Bill(W(4), S(1)), Bill(W(4), S(3), I(2)), Bill(S(5), W(2), I(4)),
            Bill(W(5), S(2)), Bill(W(2), A(1)), Bill(W(5), I(2), new Cost(Item.Berry,3)),
            Bill(S(6), C(3), H(1)), Bill(W(1))
        };
        private static readonly IReadOnlyList<Cost>[] UpgradeCosts =
        {
            Bill(), Bill(I(6), W(8), S(6)), Bill(C(5), I(9), A(3)), Bill()
        };

        public static Blueprint Plan(Recipe id) => Plans[(int)id];
        /// <summary>Maximum batch that fits in one bag, regardless of current inventory.</summary>
        public static int BatchLimit(Recipe recipe)
        {
            if ((uint)recipe >= Recipes.Count) return 0;
            if (recipe != Recipe.Tonic) return 1;
            int limit = Stack;
            var plan = Plan(recipe);
            for (int i = 0; i < plan.Cost.Count; i++)
                limit = Math.Min(limit, Stack / plan.Cost[i].Count);
            return limit;
        }
        public static IReadOnlyList<Cost> BuildCost(Piece kind) => BuildCosts[(int)kind];
        public static Cost Unlock(Piece kind) => BuildingUnlocks[(int)kind];
        public static IReadOnlyList<Cost> Upgrade(int currentLevel) => UpgradeCosts[currentLevel];
        public static int UpgradeFee(int currentLevel) => currentLevel == 1 ? 25 : 78;
        public static int Value(Item item, bool buy) => (buy ? BuyPrice : SellPrice)[(int)item];
        public static int SkillXp(int level) => Experience[Math.Min(MaxSkill, Math.Max(level,1)) - 1];
        public static int Level(int xp)
        {
            int i = 1;
            while (i < MaxSkill && xp >= Experience[i]) i++;
            return i;
        }

        public static int WeaponPower(int tier) => AttackByTier[tier];
        public static int Protection(int tier) => ArmorByTier[tier];
        public static int Interval(int level) => HelperTicks[level];
        public static int Capacity(int level) => HelperCaps[level];
        public static bool Helper(Piece kind) => kind is Piece.Forester or Piece.Driller or Piece.Gardener;
        public static bool SupportsRoof(Piece kind) => kind is Piece.Wall or Piece.Door;
        public static bool Edge(Piece kind) => SupportsRoof(kind) || kind == Piece.Railing;
        public static bool Facility(Piece kind) => kind is >= Piece.Bench and <= Piece.Relay;
        public static Item Product(Piece kind) => kind switch
        {
            Piece.Forester => Item.Wood,
            Piece.Driller => Item.Iron,
            Piece.Gardener => Item.Berry,
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
        public static int GoalCoins(Goal goal) => goal switch
        {
            Goal.Vault => 60, Goal.Elite => 28, Goal.Beyond => 0, _ => 12
        };
    }
}
