using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal sealed partial class Encounter
    {
        public readonly TideRun Tide;
        public readonly TideMechanism Trap = new TideMechanism();
        public bool ChamberFinished { get; private set; }
        public bool MechanismFired { get; private set; }
        public bool PlateLit { get; private set; }
        private bool inChamber;

        public void Populate()
        {
            if (Tide?.Stage != TideStage.Fighting || inChamber) return;
            ReleaseActors();
            bolts.Clear();
            Trap.Reset();
            var roster = TideRun.Roster(Tide.Room);
            for (int i = 0; i < roster.Count; i++)
            {
                var p = i switch
                {
                    0 => roster.Count > 1 ? V(-5,0,-1) : V(0,0,4),
                    1 => V(6,0,1),
                    2 => V(0,0,8),
                    3 => V(-10,0,7),
                    _ => V(10,0,8)
                };
                Add(roster[i],p.x,p.z);
            }
            inChamber = true;
            ChamberFinished = false;
        }

        public void AdvanceTide(Hero hero, float seconds)
        {
            if (Tide == null) return;
            PlateLit = Tide.Tick(seconds,hero.Position.x,hero.Position.z,hero.Grounded);
        }

        private bool TickChamber(Hero hero, float dt)
        {
            MechanismFired = ChamberFinished = false;
            if (!inChamber) return false;
            if (Tide.Stage != TideStage.Fighting)
            {
                inChamber = false;
                ChamberFinished = true;
                Fighting = false;
                Trap.Reset();
                bolts.Clear();
                ReleaseActors();
                return false;
            }

            if (Tide.RequiresSeals) ForgeWarnings.Plates(fx.Hints,Tide);
            if (Tide.Room == TideRoom.Nest && Boss?.Angry != true) return true;
            var p = hero.Position;
            MechanismFired = Trap.Tick(dt,Tide.Room,p.x,p.z);
            if (MechanismFired)
            {
                ForgeWarnings.Impact(fx,Trap.Pending);
                if (Trap.Pending.Covers(p.x,p.z)) hurt(Trap.Pending.Area.Power);
            }
            else if (Trap.Charging) ForgeWarnings.Mark(fx.Hints,Trap.Pending,Trap.Charge);
            return true;
        }
    }
}
