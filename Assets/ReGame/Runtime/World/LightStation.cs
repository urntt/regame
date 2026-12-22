using System.Collections.Generic;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>View of the persistent lighthouse. All changes to the tower come from the current island.</summary>
    internal sealed class LightStation
    {
        public static readonly Quaternion Facing = Quaternion.LookRotation(Island.BridgeAxis);
        private static readonly Vector3 Board = V(0,0,-3.93f);
        private static readonly Vector3 Clock = V(0,0,1.56f);
        private static readonly Vector3 Berth = V(12.23f,.54f,.47f);
        private static readonly Vector3 Span = Island.BeaconPoint-Island.BridgeAxis*8.4f-Island.BridgeHead;
        private static readonly Quaternion Slope = Quaternion.LookRotation(Span);
        private readonly Transform root, ruined, tower, dock, ship, rotor, lantern, signal, vane, rays;
        private readonly Renderer[] lenses;
        private readonly MaterialPropertyBlock tint = new MaterialPropertyBlock();
        private readonly Transform[] skyLights;
        private readonly Transform records;
        private Finish? color;
        private float ascent = -100;
        public Vector3 Target => root.TransformPoint(Board+Y(1.32f));
        public Vector3 Light => lantern.position;
        public bool Bright => signal.gameObject.activeSelf;
        public bool Moored => dock.gameObject.activeSelf;

        public static IEnumerable<Vector3> LampPosts()
        {
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 0; i <= 2; i++)
                    yield return Island.BridgeHead+Slope*V(1.66f*side,0,Span.magnitude*(i*.39f+.11f));
                yield return Island.BeaconPoint+Facing*V(side*2.76f,0,-4.39f);
            }
        }

        public LightStation(Island land)
        {
            var paint = land.Paint;
            root = Node(land.Root,"West light",Island.BeaconPoint,Facing);
            var bridge = Node(land.Root,"Suspension bridge",Island.BridgeHead,Slope);
            BeaconArt.Bridge(bridge,paint,Span.magnitude);
            BeaconArt.Headland(root,paint);
            records = Node(root,"Freight book",Board);
            BeaconArt.BrassDesk(records,paint);
            var foundation = Node(root,"Lighthouse",Clock);
            BeaconArt.Plinth(foundation,paint);
            ruined = Node(foundation,"Missing roof");
            BeaconArt.Ruin(ruined,paint);
            tower = Node(foundation,"Tower");
            vane = BeaconArt.Tower(tower,paint);
            lantern = Node(tower,"Lantern room",Y(12.95f));
            dock = Node(root,"Freight pier");
            BeaconArt.Dock(dock,paint);
            ship = Node(dock,"Trade winds",Berth);
            ship.localScale = Vector3.one*.62f;
            rotor = Airship.Build(ship,paint,Teal);
            signal = Node(lantern,"Signal");
            rays = BeaconArt.Light(signal,paint);
            skyLights = BeaconArt.Festival(signal,paint);
            lenses = signal.GetComponentsInChildren<Renderer>();
            tower.gameObject.SetActive(false);
            dock.gameObject.SetActive(false);
            signal.gameObject.SetActive(false);
        }

        public bool InReach(Hero hero) => Sight.Score(hero,Target,1.09f,1.09f,3.16f,records) < float.PositiveInfinity;

        public void Apply(Adventure game)
        {
            ruined.gameObject.SetActive(game.Beacon == BeaconStage.Ruins);
            tower.gameObject.SetActive(game.Beacon >= BeaconStage.Tower);
            dock.gameObject.SetActive(game.Beacon >= BeaconStage.Dock);
            signal.gameObject.SetActive(game.Beacon == BeaconStage.Lit);
            if (!Bright || color == game.Signal) return;
            color = game.Signal;
            tint.SetColor("_Tint",BeaconArt.SignalColor(game.Signal));
            foreach (var lens in lenses) lens.SetPropertyBlock(tint);
        }

        private const float FlightDuration = 12;

        public void Depart(float now)
        {
            if (now-ascent >= FlightDuration) ascent = now;
        }

        public void Animate(float time)
        {
            if (!tower.gameObject.activeSelf) return;
            vane.localRotation = Turn(16+13*Mathf.Sin(time*.8f)+3*Mathf.Sin(time*2.2f));
            if (!Moored) return;
            float flight = Mathf.Clamp01((time-ascent)/FlightDuration);
            float arc = Mathf.Sin(Mathf.PI*flight);
            float angle = Mathf.PI*2*flight;
            float roll = 9*arc+1.31f*Mathf.Sin(time);
            ship.localPosition = Berth+V((1-Mathf.Cos(angle))*11.4f,arc*9+.19f*Mathf.Sin(time*1.31f),
                Mathf.Sin(angle)*15);
            ship.localRotation = Rot(-8*Mathf.Sin(angle),flight*360,-roll);
            rotor.localRotation = Rot(0,0,time*315);
            if (!Bright) return;
            rays.localRotation = Turn(17*time);
            for (int i = 0; i < skyLights.Length; i++)
            {
                float phase = 2.4f*i;
                skyLights[i].localPosition = Polar(phase+time*.041f,8.44f+Mathf.Sin(phase)*2.1f)+
                    Y(-6.4f+i*1.07f+.83f*Mathf.Sin(phase+.56f*time));
                skyLights[i].localRotation = Rot(4*Mathf.Cos(time+phase),i*36+time*9,3*Mathf.Sin(time+phase));
            }
        }
    }
}
