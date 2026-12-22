using ReGame.Core;

namespace ReGame.Tests
{
    internal static partial class RuleCases
    {
        private static void LanceSwitch()
        {
            var a = StartForge();
            Eq(Result.Locked,a.SelectTechnique(Technique.DragonBreath));
            Eq(Result.Invalid,a.SelectTechnique((Technique)8));
            for (int i = 0; i < 3; i++) ClearChamber(a,false);
            var life = new Life(a);
            Eq(Result.Ok,a.SelectTechnique(Technique.DragonBreath));
            Eq(Result.Ok,life.Swing(true,99,out var attack));
            Eq(Combat.Damage(a.Attack,false,0,true,false,Technique.DragonBreath),attack.Damage);
            Eq((float)Rules.MaxMana-Combat.LanceCost,life.Mana);
            life.Tick(1,false);
            float rest = life.SkillDelay;
            Eq(Result.Ok,a.SelectTechnique(Technique.Windburst));
            Eq(Result.Cooldown,life.Swing(true,99,out _));
            Eq(rest,life.SkillDelay);
            Assert(Combat.InLance(Combat.LanceReach+.5f,Combat.LanceWidth+.5f,.5f));
            Assert(!Combat.InLance(Combat.LanceReach+.51f,0,.5f));
            Assert(!Combat.InLance(0,-Combat.LanceWidth-.51f,.5f));
            Assert(!Combat.InLance(-.01f,0,.5f));
        }

        private static void TideTelegraphs()
        {
            var channels = TideHazard.Prepare(TideRoom.Sluice,0,0,0);
            Assert(channels.Covers(0,-TideHazard.HalfSpan));
            Assert(channels.Covers(-TideHazard.ChannelGap,3));
            Assert(!channels.Covers(0,TideHazard.HalfSpan+.01f));
            Assert(!channels.Covers(5,0));
            Assert(TideHazard.Prepare(TideRoom.Sluice,1,0,0).Covers(5,0));
            var vents = TideHazard.Prepare(TideRoom.Kiln,11,7,-8);
            for (int i = 0; i < TideHazard.Vents; i++)
            {
                vents.Vent(i,out float x,out float z);
                Assert(vents.Covers(x,z));
            }
            Assert(!vents.Covers(-7,8));
            var surge = TideHazard.Prepare(TideRoom.Reef,1,0,0);
            Assert(!surge.Covers(0,0) && surge.Covers(11,0));
            Assert(TideHazard.Prepare(TideRoom.Reef,0,0,0).Covers(0,0));
            var wheel = TideHazard.Prepare(TideRoom.Spindle,0,0,0);
            Assert(!wheel.Covers(0,0) && !wheel.Covers(7,7) && wheel.Covers(-9,0));
            Assert(!TideHazard.Prepare(TideRoom.Spindle,1,0,0).Covers(-9,0));
        }

        private static void TideTiming()
        {
            var trap = new TideMechanism();
            for (int i = 0; i < 300 && !trap.Charging; i++)
                Assert(!trap.Tick(1f/60,TideRoom.Kiln,2,4));
            Assert(trap.Charging && trap.Charge == 0);
            Assert(!trap.Tick(0,TideRoom.Kiln,12,14));
            Assert(!trap.Tick(trap.Remaining*.5f,TideRoom.Kiln,12,14));
            Eq(.5f,trap.Charge);
            Assert(trap.Tick(trap.Remaining,TideRoom.Kiln,12,14));
            Assert(trap.Pending.Covers(2,4) && !trap.Pending.Covers(12,14));
            Assert(!trap.Charging && !trap.Tick(.2f,TideRoom.Kiln,12,14));
            trap.Reset();
            Assert(!trap.Charging && trap.Remaining == 0);
        }

        private static void LeviathanMoves()
        {
            var breath = Combat.Attack(Pattern.Scald);
            Assert(breath.Covers(10,38) && !breath.Covers(10,38.01f));
            Assert(!breath.Covers(5,180));
            var wake = Combat.Attack(Pattern.Backwash);
            Assert(!wake.Covers(2,30) && wake.Covers(4,72) && !wake.Covers(9,4));
            var maelstrom = Combat.Attack(Pattern.Maelstrom);
            for (int i = 0; i < 3; i++)
            {
                Assert(maelstrom.Covers(8,i*120-31));
                Assert(!maelstrom.Covers(8,i*120+32));
            }
            Eq(Pattern.Scald,Combat.Next(Beast.Leviathan,0,false));
            Eq(Pattern.Storm,Combat.Next(Beast.Leviathan,6,true));
        }
    }
}
