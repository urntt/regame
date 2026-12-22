using System.Collections.Generic;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal sealed partial class Level
    {
        public readonly Island Land;
        public readonly Vector3 Gate;
        public readonly Vector3 Entry;
        public Region Zone => Land.Zone;
        public bool Eclipse { get; private set; }
        public Transform Root => Land.Root;
        private readonly Palette paint;
        private Transform sails;
        public Transform Mill { get; private set; }
        public Vector3 MillDoor => Mill.TransformPoint(V(0,1.59f,-3.25f));
        private readonly Transform wheel;
        private readonly Glider ray;
        public readonly LightStation Beacon;
        public readonly TideHall Forge;
        public readonly List<ClockKeeper> Keepers = new List<ClockKeeper>();
        private Glider companion;

        public void Follow(Hero hero, float time, float dt, bool visible)
        {
            if (companion == null && visible) companion = new Glider(Land,0,.125f,true);
            companion?.Follow(hero,time,dt,visible);
        }
        private readonly List<Transform> leaves = new List<Transform>();

        public Level(Transform parent, Region zone, Palette palette)
        {
            paint = palette;
            Land = new Island(zone, Node(parent, zone.ToString()), paint);
            if (zone == Region.Tideforge)
            {
                Entry = V(0,0,-11.88f);
                Gate = V(0,0,-17.68f);
                Portal = Node(Root,"Waygate",Gate,Turn(180));
                wheel = Landmarks.Gate(Portal,paint);
                Forge = new TideHall(Land,Portal);
                return;
            }
            Land.Terrain();
            Landscape.Horizon(Land);
            Landscape.Meadow(Land);
            float z = zone switch { Region.Wilds => -37, Region.Harbor => -17, Region.Vault => -17, _ => -9 };
            Entry = Land.Point(0, z);
            Gate = Land.Point(0, zone == Region.Home ? 18 : z - 5);
            var frame = Node(Root, "Transit", Gate, Turn(zone == Region.Home ? 0 : 180));
            Portal = frame;
            wheel = Landmarks.Gate(frame, paint);
            Box(frame, Y(0.005f), V(5.6f, 0.35f, 4.4f));
            PaintPlaces();
            if (zone == Region.Home) Beacon = new LightStation(Land);
            Grove();
            if (zone == Region.Vault) Starfall();
            if (zone == Region.Harbor) Harbor();
            if (zone == Region.Wilds) ForestRoad();
            for (int i = 0; i < PrismBoard.Count; i++)
                if (PrismBoard.For((ClockSite)i).Region == zone)
                    Keepers.Add(new ClockKeeper(Land,(ClockSite)i));
            foreach (var id in WindChimes.All)
                if (WindChimes.Island(id) == zone) Bells.Add(new ChimeStand(Land,id));
            if (zone != Region.Vault) ray = new Glider(Land,0,1.19f);
            Air();
        }

        public void Arrive(Adventure game, float now, bool eclipse)
        {
            Eclipse = Zone == Region.Vault && eclipse;
            foreach (var site in Sites) site.Revisit(now);
            if (game != null)
            {
                if (Zone == Region.Home && !plots) RestoreHome(game);
                Beacon?.Apply(game);
                if (Zone == Region.Harbor) ApplyHarbor(game,false);
                foreach (var bell in Bells)
                    if (game.HasChime(bell.Id)) bell.Light(false);
            }
            Root.gameObject.SetActive(true);
            Forge?.ShowDoors(0);
            if (Zone == Region.Home) RefreshLamps();
            else if (FestivalActive) UpdateLamps(Entry);
            else Shader.SetGlobalInteger("_WindLanternCount",0);
            Physics.SyncTransforms();
        }

        private void PaintPlaces()
        {
            var scene = new MeshDraft();
            if (Zone == Region.Home)
            {
                void PlaceLamp(Vector3 position, float height = 2.1f)
                {
                    Landmarks.Lamp(scene,position,height);
                    Vector3 light = position+Y(.84f*height);
                    float radius = height*2.72f;
                    lamps.Add(new Vector4(light.x,light.y,light.z,1/(radius*radius)));
                }
                var point = Land.Point(15,18.25f);
                Mill = Node(Root, "Windmill", point - Y(0.17f), Turn(32));
                sails = Landmarks.Mill(Mill, paint);
                Landmarks.Fence(scene, Land.Point(9, 14), Land.Point(13, 13.8f), 3);
                Landmarks.Fence(scene, Land.Point(17.65f, 13), Land.Point(21, 18), 3);
                for (int i = 0; i < 6; i++)
                {
                    float angle = i * 0.24f;
                    Vector3 p = Polar(angle, 5.5f) + point;
                    scene.Gem(p, V(2f,1.17f,1.90f), Leaf);
                }
                for (int j = -1; j <= 1; j += 2)
                {
                    PlaceLamp(Land.Point(j * 1.26f, 12.7f));
                    var step = Mill.TransformPoint(V(j*1.92f,0,-3.66f));
                    PlaceLamp(Land.Point(step.x,step.z),2.37f);
                    Landmarks.Banner(scene, Land.Point(j * 3, 14.1f), Turn(j > 0 ? 201 : -19),
                        j == 1 ? Coral : Teal, 1.21f);
                    PlaceLamp(Land.Point(j * 1.24f, -12.65f), 1.25f);
                }
                Landmarks.Pennants(scene, V(-3,4.60f,14.1f), V(3,4.60f,14.1f), 0.56f, 8);
                PlaceLamp(V(-1.18f,0,-4f), 1.56f);
                PlaceLamp(V(1.18f,0,2.7f), 1.56f);
                foreach (Vector3 post in LightStation.LampPosts()) PlaceLamp(post,1.84f);
                fixedLamps = lamps.Count;
            }
            if (scene.Count > 0) scene.Spawn(Root, "Island furniture", paint.Surface);
        }

        // Keep the shader's eight-light budget even if a player fills every free plot with lanterns.
        private readonly List<Vector4> lamps = new List<Vector4>();
        private readonly Vector4[] nearest = new Vector4[8];
        private readonly float[] scores = new float[8];
        private int fixedLamps;
        private Vector3 lastEye;
        private bool lampDirty;

        public void RefreshLamps()
        {
            if (lamps.Count > fixedLamps) lamps.RemoveRange(fixedLamps,lamps.Count-fixedLamps);
            foreach (var b in Houses)
            {
                if (b.Kind != Piece.Lantern) continue;
                Vector3 p = b.Root.position+Y(Cabin.LanternHeight);
                const float radius = 5.15f;
                lamps.Add(new Vector4(p.x,p.y,p.z,1/(radius*radius)));
            }
            lampDirty = true;
            UpdateLamps(lastEye);
        }

        public void UpdateLamps(Vector3 eye)
        {
            if (Zone != Region.Home && !FestivalActive || !lampDirty &&
                (lamps.Count <= nearest.Length || (eye-lastEye).sqrMagnitude < .144f)) return;
            lastEye = eye;
            lampDirty = false;
            int count = 0;
            foreach (var light in lamps)
            {
                float score = ((Vector3)light-eye).sqrMagnitude*light.w;
                if (count == nearest.Length && scores[count-1] <= score) continue;
                if (count < nearest.Length) count++;
                int i = count-1;
                while (i > 0 && scores[i-1] > score)
                {
                    scores[i] = scores[i-1];
                    nearest[i] = nearest[i-1];
                    i--;
                }
                scores[i] = score;
                nearest[i] = light;
            }
            Shader.SetGlobalVectorArray("_WindLantern",nearest);
            Shader.SetGlobalInteger("_WindLanternCount",count);
        }

        private void Grove()
        {
            if (Zone is Region.Vault or Region.Harbor) return;
            if (Zone == Region.Wilds) Mines();
            var random = Land.Rng;
            int count = Zone == Region.Wilds ? 105 : 31;
            for (int i = 0; i < count; i++)
            {
                float a = i * 2.4f;
                float t = Zone == Region.Wilds ? random.Range(0.23f, 0.89f) : random.Range(0.67f, 0.89f);
                Vector3 p = Polar(a, Land.Rim(a) * t);
                if (Land.Trail(p.x, p.z) < 2.33f || Zone == Region.Home && (p - V(15,0,15)).magnitude < 6 ||
                    (p - Gate).Flat().magnitude < 5 || (p - Entry).Flat().magnitude < 4) continue;
                if (Zone == Region.Wilds && Sites.Exists(s => (s.Base.Flat()-p).sqrMagnitude < 9)) continue;
                float scale = random.Range(0.76f,1.53f);
                if (Zone != Region.Wilds || !ReserveRoad(p))
                    Tree(p.x, p.z, i % 4 != 1, i % 3 == 1, scale);
            }
            if (Zone != Region.Home) return;
            Tree(-6, -3, false, true, 1.15f);
            Tree(7, -1, false, false, 1.10f);
            Tree(-9, 5, true, false, 1.12f);
            Tree(10, 5, true, true, 0.98f);
            Tree(-12, -7, true, false, 0.94f);
            Tree(-16, 11, false, false, 1.28f);
            Tree(-14, 3, false, true, 0.99f);
            Rock(4.6f, -4.6f);
            Rock(-5.5f, 2.6f);
            Rock(6.1f, 6);
            Rock(13, -6.9f);
            Rock(-14, -1);
            Berries(-4,-7);
            Berries(9,-6);
            Berries(8,9);
            Berries(-10,11);
            Berries(-19,-9);
            Berries(19,1);
        }

        private void Tree(float x, float z, bool fir, bool autumn, float scale)
        {
            var draft = new MeshDraft(4100);
            if (fir) Landscape.Fir(draft, Land.Rng.Next(120), autumn);
            else Landscape.Broadleaf(draft, Land.Rng.Next(120), autumn);
            var tree = draft.Spawn(Root, fir ? "Fir" : "Maple", paint.Surface);
            tree.localPosition = Land.Point(x,z) - Y(0.06f);
            tree.localScale = Vector3.one * scale;
            Capsule(tree, fir ? 0.3f : 0.39f, 4.4f);
            if (Zone != Region.Harbor) Sites.Add(new Site(Item.Wood,tree));
        }

        private void Rock(float x, float z, Item kind = Item.Stone)
        {
            var draft = new MeshDraft();
            Landscape.Ore(draft, Land.Rng.Next(180), kind == Item.Iron, kind == Item.Crystal);
            var rock = draft.Spawn(Root, "Quarry", paint.Surface);
            rock.localPosition = Land.Point(x,z);
            Capsule(rock, 1.03f, 2.06f, -0.64f);
            Sites.Add(new Site(kind,rock));
        }

        private void Air()
        {
            for (int j = 0; j < 8; j++)
            {
                var draft = new MeshDraft { Glow = 0.46f };
                for (int i = 0; i < 57; i++)
                {
                    Vector3 p = Polar(Land.Rng.Range(0,6.28f), Land.Rng.Range(2,Land.Radius)) + Y(Land.Rng.Range(0,10));
                    float w = Land.Rng.Range(0.013f,0.049f);
                    var c = Zone == Region.Vault ? Aqua : (i % 3 == 0 ? Cream : Gold);
                    draft.Tri(p - V(w,0,0), p + V(w,w,0), p + V(0,w,w * 3.1f), c, Vector3.up);
                }
                leaves.Add(draft.Spawn(Root, "Drifting pollen", paint.Surface, false, false));
            }
        }

        public void Step(float time)
        {
            Forge?.Animate(time);
            Beacon?.Animate(time);
            ray?.Move(time);
            foreach (var bell in Bells) bell.Animate(time);
            foreach (var keeper in Keepers) keeper.Animate(time);
            if (orrery) TurnStars(time);
            if (Merchant) HarborStep(time);
            FestivalStep(time);
            if (forestDial) ForestStep(time);
            if (sails) sails.localRotation = Rot(0, 0, 30 + time * 13.6f);
            wheel.localRotation = Rot(0, 0, time * -7.6f);
            for (int i = 0; i < leaves.Count; i++)
            {
                leaves[i].localPosition = Polar(time * 0.43f + i, 1.8f) + Y(Mathf.Sin(time + i) * 0.61f - 0.67f);
                leaves[i].localRotation = Turn(2.5f * time + i * 37);
            }
        }
    }
}
