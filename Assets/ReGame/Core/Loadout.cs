using System;
using static ReGame.Core.Rules;

namespace ReGame.Core
{
    /// <summary>Three proposed equipment slots. A valid combination need not be owned yet.</summary>
    public readonly struct Loadout : IEquatable<Loadout>
    {
        public readonly int Blade, Coat;
        public readonly Relic Relic;

        public Loadout(int blade, int coat, Relic relic)
        {
            Blade = blade;
            Coat = coat;
            Relic = relic;
        }

        public bool Valid => (uint)Blade <= MaxTier && (uint)Coat <= MaxTier && (uint)Relic <= (uint)Relic.Eclipse;
        public bool Equals(Loadout other) => Blade == other.Blade && Coat == other.Coat && Relic == other.Relic;
        public Loadout With(Gear part, int tier) => part switch
        {
            Gear.Blade => new Loadout(tier,Coat,Relic),
            Gear.Coat => new Loadout(Blade,tier,Relic),
            _ => throw new ArgumentOutOfRangeException(nameof(part))
        };
        public Loadout With(Relic relic) => new Loadout(Blade,Coat,relic);
    }

    /// <summary>Equipment and skill totals before any temporary effects such as food or a dodge.</summary>
    public readonly struct EquipmentStats
    {
        public readonly int Attack, Defense, MaxHealth, CritPercent, ManaRate, RiposteHeal;

        public static int TrainingHealth(int level) => 4*(level-1);
        public static int TrainingPower(int level) => 2*(level-1);
        public static int CoatHealth(int tier) => tier*12;
        public static int BladeCrit(int tier) => tier*3;

        internal EquipmentStats(Loadout kit, int level)
        {
            if (!kit.Valid) throw new ArgumentOutOfRangeException(nameof(kit));
            MaxHealth = 100 + TrainingHealth(level) + CoatHealth(kit.Coat)
                + (kit.Relic == Relic.Turtle ? Combat.TurtleHealth : 0);
            Defense = Protection(kit.Coat);
            Attack = WeaponPower(kit.Blade) + TrainingPower(level)
                + (kit.Relic == Relic.Falcon ? Combat.FalconPower : 0);
            CritPercent = 8 + level + BladeCrit(kit.Blade);
            ManaRate = Combat.ManaPerSecond + (kit.Relic == Relic.Sparrow ? Combat.RelicMana : 0);
            RiposteHeal = kit.Relic == Relic.Eclipse ? Combat.EclipseHeal : 0;
        }
    }

    public sealed partial class Adventure
    {
        public Loadout Worn => new Loadout(Blade,Coat,Equipped);
        public EquipmentStats Stats => Project(Worn);

        /// <summary>Calculate a valid loadout without acquiring or equipping it. Rejects unknown IDs.</summary>
        public EquipmentStats Project(Loadout kit) => new EquipmentStats(kit,Skill(Profession.Combat));

        public bool Owns(Loadout kit) => kit.Valid && Owned(Gear.Blade) >= kit.Blade &&
            Owned(Gear.Coat) >= kit.Coat && Has(kit.Relic);

        /// <summary>Equip all three slots together. Refused or unchanged sets leave the revision untouched.</summary>
        public Result Equip(Loadout kit)
        {
            if (!Owns(kit)) return Result.Locked;
            if (Worn.Equals(kit)) return Result.Ok;
            data.Blade = kit.Blade;
            data.Coat = kit.Coat;
            data.Equipped = kit.Relic;
            Revision++;
            return Result.Ok;
        }

        public Result Equip(Gear gear, int tier) => gear is Gear.Blade or Gear.Coat
            ? Equip(Worn.With(gear,tier)) : Result.Invalid;

        public Result Wear(Relic relic) => Equip(Worn.With(relic));
    }
}
