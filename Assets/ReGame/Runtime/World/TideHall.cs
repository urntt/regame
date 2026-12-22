using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>One sealed combat floor with five interchangeable sets. Choosing a route changes the surrounding works.</summary>
    internal sealed class TideHall
    {
        private readonly Island land;
        private readonly Transform[] arches = new Transform[3], wheels = new Transform[3], machines = new Transform[5];
        private readonly Transform[] scenery = new Transform[5];
        private readonly Transform current, dial, mist;
        private readonly Transform gate;
        private int active = -1;

        public TideHall(Island island, Transform gate)
        {
            land = island;
            this.gate = gate;
            Foundry.Platform(land);
            current = Foundry.Chasm(land);
            dial = Foundry.Clock(land);
            mist = Foundry.Spray(land);
            for (int i = 0; i < arches.Length; i++)
            {
                var p = i == 2 ? V(0,0,7.14f) : V(i == 0 ? -6.84f : 6.84f,0,7.53f);
                arches[i] = Node(land.Root,"Passage",p,Turn(i == 2 ? 0 : i == 0 ? -23 : 23));
                wheels[i] = Foundry.Arch(arches[i],land.Paint,i);
            }
        }

        private static int Door(TideRoom room) => room switch
        {
            TideRoom.Sluice or TideRoom.Reef => 0,
            TideRoom.Kiln or TideRoom.Spindle => 1,
            _ => 2
        };

        public Vector3 Target(TideRoom room) => arches[Door(room)].position+Y(1.78f);

        public TideRoom? Focus(Hero hero, TideRun trip)
        {
            for (int i = 0; i < 2; i++)
            {
                var room = trip.Option(i == 1);
                if (Sight.Score(hero,Target(room),1.69f,1.58f,3.5f,arches[Door(room)]) < float.PositiveInfinity)
                    return room;
            }
            return null;
        }

        public void ShowDoors(int cleared)
        {
            if (active >= 0) scenery[active].gameObject.SetActive(false);
            active = -1;
            gate.gameObject.SetActive(true);
            for (int i = 0; i < arches.Length; i++)
                arches[i].gameObject.SetActive((i == 2) == (cleared == TideRun.Blessings));
            Physics.SyncTransforms();
        }

        public void Enter(TideRoom room)
        {
            gate.gameObject.SetActive(false);
            foreach (var door in arches) door.gameObject.SetActive(false);
            if (active >= 0) scenery[active].gameObject.SetActive(false);
            active = (int)room;
            if (!scenery[active])
            {
                var group = scenery[active] = Node(land.Root,room.ToString());
                machines[active] = Foundry.Room(group,land.Paint,room);
            }
            else scenery[active].gameObject.SetActive(true);
            Physics.SyncTransforms();
        }

        public void Animate(float t)
        {
            current.localRotation = Turn(t*.721f);
            dial.localRotation = Rot(0,0,t*4.3f);
            mist.localRotation = Turn(t*1.92f);
            mist.localPosition = Y(Mathf.Sin(t*.68f)*.31f);
            if (active >= 0)
            {
                if (machines[active]) machines[active].localRotation = Turn(t*(active%2 == 0 ? 5.2f : -7.41f));
                return;
            }
            for (int i = 0; i < wheels.Length; i++)
                if (arches[i].gameObject.activeSelf) wheels[i].localRotation = Rot(0,0,t*(i == 0 ? 12 : -14.6f));
        }
    }
}
