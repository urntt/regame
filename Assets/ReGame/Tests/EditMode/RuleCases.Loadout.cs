using System;
using ReGame.Core;
using static ReGame.Core.Rules;

namespace ReGame.Tests
{
    internal static partial class RuleCases
    {
        private static void ReadOnlyFitting()
        {
            var a = new Adventure(Start);
            var life = new Life(a);
            var preview = new Loadout(3,3,Relic.Turtle);
            var stats = a.Project(preview);
            Eq(46,stats.Attack);
            Eq(45,stats.Defense);
            Eq(176,stats.MaxHealth);
            Eq(18,stats.CritPercent);
            Eq(6,stats.ManaRate);
            Eq(0,stats.RiposteHeal);
            Eq(100,life.Health);
            Eq(13,a.Attack);
            Eq(0,a.Defense);
            Eq(100,a.MaxHealth);
            Eq(0,a.Revision);
            Eq(Result.Locked,a.Equip(preview));
            Eq(0,a.Revision);
            Eq(default(Loadout),a.Worn);
        }

        private static void InvalidLoadouts()
        {
            var a = Rich();
            foreach (var bad in new[] { new Loadout(-1,0,Relic.None), new Loadout(4,3,Relic.None),
                new Loadout(3,int.MinValue,Relic.None), new Loadout(3,4,Relic.None),
                new Loadout(0,0,(Relic)(-1)), new Loadout(0,0,(Relic)5) })
            {
                Assert(!bad.Valid && !a.Owns(bad));
                Eq(Result.Locked,a.Equip(bad));
                try
                {
                    a.Project(bad);
                    Assert(false,"invalid kit accepted for projection");
                }
                catch (ArgumentOutOfRangeException) { }
            }
            Eq(Result.Invalid,a.Equip((Gear)2,0));
            Eq(Result.Locked,a.Equip(Gear.Blade,-1));
            Eq(Result.Locked,a.Wear((Relic)(-1)));
            Eq(0,a.Revision);
        }

        private static void EquipTogether()
        {
            var a = Workshop();
            Eq(Result.Ok,a.Craft(Recipe.IronBlade));
            Eq(Result.Ok,a.Craft(Recipe.IronCoat));
            var acquired = a.Worn;
            var life = new Life(a);
            int revision = a.Revision;
            Eq(Result.Locked,a.Equip(new Loadout(0,0,Relic.Falcon)));
            Eq(Result.Locked,a.Equip(new Loadout(0,2,Relic.None)));
            Eq(acquired,a.Worn);
            Eq(revision,a.Revision);
            Eq(Result.Ok,a.Equip(acquired));
            Eq(revision,a.Revision);
            Eq(112,life.Health);
            Eq(100,a.Project(default).MaxHealth);
            Eq(112,life.Health);
            Eq(Result.Ok,a.Equip(default(Loadout)));
            Eq(revision+1,a.Revision);
            life.ClampHealth();
            Eq(100,life.Health);
            Eq(Result.Ok,a.Equip(acquired));
            life.ClampHealth();
            Eq(100,life.Health);
            Eq(acquired,new Adventure(a.Snapshot(Start)).Worn);
        }

        private static void GearMatchesPreview()
        {
            var a = Workshop();
            foreach (Recipe id in Recipes)
                if (id != Recipe.Tonic) Eq(Result.Ok,a.Craft(id));
            Eq(Result.Ok,a.Loot(Beast.Guard,out _,out _,out _));
            Eq(Result.Ok,Victory(a,false,6000));
            Eq(Result.Ok,Victory(a,false,5300));
            Eq(Result.Ok,Victory(a,true,7600));
            var life = new Life(a);
            foreach (Relic relic in Enum.GetValues(typeof(Relic)))
            for (int blade = 0; blade <= MaxTier; blade++)
            for (int coat = 0; coat <= MaxTier; coat++)
            {
                var kit = new Loadout(blade,coat,relic);
                var projected = a.Project(kit);
                Assert(a.Owns(kit));
                Eq(Result.Ok,a.Equip(kit));
                life.Restore();
                Eq(projected.Attack,a.Attack);
                Eq(projected.Defense,a.Defense);
                Eq(projected.CritPercent,a.CritPercent);
                Eq(projected.MaxHealth,life.Health);
                Eq(projected.ManaRate,life.ManaRate);
                Eq(relic == Relic.Eclipse ? 16 : 0,projected.RiposteHeal);
                Eq(Result.Ok,life.Swing(false,projected.CritPercent,out var hit,true));
                Eq(projected.Attack,hit.Damage);
            }
        }
    }
}
