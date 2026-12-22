using System.Collections.Generic;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Cabin;

namespace ReGame
{
    /// <summary>A spatial representation of one saved part. Placement, refunds and production belong to Adventure.</summary>
    internal sealed class Building
    {
        public readonly int Id;
        public readonly Piece Kind;
        public readonly Finish Style;
        public readonly Transform Root;
        public readonly Vector3 Focus;
        public readonly bool Interactive;
        private readonly Transform left, right, bot, rotor;
        private readonly Collider blocker;
        private float openness;
        private bool open;

        public static Vector3 Foundation(int x, int z) => V(x*Rules.Tile,0,z*Rules.Tile);
        public static Vector3 Location(Adventure profile, Structure part)
        {
            var p = Foundation(part.X,part.Z);
            if (part.Kind == Piece.Floor || part.Kind == Piece.Stairs) return p;
            return p + Y(profile.HasFloor(part.X,part.Z) ? Deck : 0);
        }

        public Building(Structure part, Transform parent, Material mat, bool ghost = false)
        {
            Id = part.Id;
            Kind = part.Kind;
            Style = part.Style;
            var kit = For(Style);
            var m = new MeshDraft();
            kit.Model(m,Kind);
            Root = m.Spawn(parent,Kind.ToString(),mat,false,!ghost);
            Interactive = Kind == Piece.Door || (Rules.Facility(Kind) && Kind != Piece.Lantern);
            if (Kind == Piece.Door)
            {
                Transform Half(int side)
                {
                    var mesh = new MeshDraft();
                    kit.DoorLeaf(mesh,side);
                    return mesh.Spawn(Root,"Sliding door",mat,false,!ghost);
                }
                left = Half(-1);
                right = Half(1);
                open = part.Open;
                openness = open ? 1 : 0;
            }
            if (Rules.Helper(Kind))
            {
                m = new MeshDraft();
                kit.Automaton(m,Kind,part.Rank);
                bot = m.Spawn(Root,"Helper",mat,false,!ghost);
                if (Kind == Piece.Gardener)
                {
                    Transform Wing(int side)
                    {
                        var wing = new MeshDraft();
                        BeeWing(wing,side);
                        var pivot = wing.Spawn(bot,"Wing",mat,false,!ghost);
                        pivot.localPosition = V(side*.313f,.127f,-.053f);
                        return pivot;
                    }
                    left = Wing(-1);
                    right = Wing(1);
                }
                else
                {
                    m = new MeshDraft();
                    kit.Rotor(m,Kind);
                    rotor = m.Spawn(bot,"Propeller",mat,false,!ghost);
                    rotor.localPosition = Y(.584f);
                }
            }
            if (Kind == Piece.Relay)
            {
                m = new MeshDraft();
                kit.Star(m);
                rotor = m.Spawn(Root,"Star heart",mat,false,!ghost);
            }
            if (ghost) { Animate(0,0); return; }
            switch (Kind)
            {
                case Piece.Floor:
                    Box(Root,Y(Deck/2),V(3,Deck,3));
                    break;
                case Piece.Wall:
                    Box(Root,V(0,WallTop/2,Edge),V(3,WallTop,.19f));
                    break;
                case Piece.Door:
                    for (int j = -1; j <= 1; j+=2)
                        Box(Root,V((Edge+DoorHalf)*.5f*j,WallTop/2,Edge),V(Edge-DoorHalf,WallTop,.18f));
                    Box(Root,V(0,(DoorHeight+WallTop)*.5f,Edge),V(1.5f,WallTop-DoorHeight,.19f));
                    blocker = Box(Root,V(0,DoorHeight/2,Edge),V(DoorHalf*2,DoorHeight,.177f));
                    blocker.enabled = !open;
                    break;
                case Piece.Roof:
                    Box(Root,Y(WallTop),V(3,.14f,3));
                    for (int j = -1; j <= 1; j+=2)
                    {
                        Transform slope = Node(Root,"Roof slope",V(j*.81f,WallTop+.59f,0),Rot(0,0,-35*j));
                        Box(slope,Vector3.zero,V(1.98f,.16f,3.09f));
                    }
                    break;
                case Piece.Stairs:
                    for (int j = 0; j < StepCount; j++)
                    {
                        float h = Deck-j*StepRise;
                        Box(Root,V(0,h/2,Edge+(j+.5f)*StepRun),V(1.94f,h,StepRun));
                    }
                    break;
                case Piece.Bench:
                    Box(Root,Y(.58f),V(2.13f,1.16f,1.12f));
                    Box(Root,V(0,1.37f,-.44f),V(1.82f,.69f,.18f));
                    break;
                case Piece.Chest: Box(Root,Y(.51f),V(1.68f,1.02f,1.02f)); break;
                case Piece.Railing: Box(Root,V(0,.48f,Edge),V(2.88f,.96f,.17f)); break;
                case Piece.Lantern: Capsule(Root,.298f,2.32f); break;
                case Piece.Bed:
                    Box(Root,V(0,.36f,BedOffset),V(2.31f,.72f,1.135f));
                    Box(Root,V(-1.093f,.881f,BedOffset),V(.133f,.31f,1.137f));
                    break;
                case Piece.Relay: Capsule(Root,.749f,1.73f); break;
                case Piece.Gardener: Capsule(Root,.784f,1.58f); break;
                default: Capsule(Root,.73f,1.75f); break;
            }
            Focus = Kind switch
            {
                Piece.Door => V(0,1.16f,Edge),
                Piece.Bench => Y(1.14f),
                Piece.Chest => Y(.68f),
                Piece.Bed => V(0,.715f,BedOffset),
                Piece.Relay => Y(1.32f),
                _ => Y(1.13f)
            };
            Animate(0,0);
        }

        public Vector3 Position => Root.TransformPoint(Focus);
        public void SetPose(Vector3 p, int face) => Root.SetPositionAndRotation(p,Turn(face*90));

        public float Score(Hero hero) =>
            !Interactive ? float.PositiveInfinity : Sight.Score(hero,Position,Kind == Piece.Bench ? 1 : .85f,.54f,2.82f,Root);

        public bool InDoor(Hero hero)
        {
            var p = Root.InverseTransformPoint(hero.Position);
            return Mathf.Abs(p.z-Edge) < .59f && Mathf.Abs(p.x) < 1.10f && p.y < DoorHeight;
        }

        public void Open(bool state)
        {
            open = state;
            if (blocker) blocker.enabled = !open;
        }

        public void Animate(float worldTime, float dt)
        {
            if (Kind == Piece.Door)
            {
                openness = Mathf.MoveTowards(openness,open ? 1 : 0,dt*4.8f);
                float t = Mathf.SmoothStep(0,1,openness);
                float x = .366f + t*.73f;
                left.localPosition = V(-x,0,Edge-.20f*t);
                right.localPosition = V(x,0,Edge-.20f*t);
                left.localScale = right.localScale = V(1-.15f*t,1,1);
            }
            if (Kind == Piece.Relay)
            {
                rotor.localPosition = Y(1.679f+.076f*Mathf.Sin(worldTime*1.52f));
                rotor.localRotation = Rot(0,worldTime*48,Mathf.Sin(worldTime*1.23f)*9);
                return;
            }
            if (!bot) return;
            float a = worldTime*2.73f+Id;
            if (Kind == Piece.Gardener)
            {
                bot.localPosition = V(.153f*Mathf.Sin(a*.52f),1.208f+Mathf.Sin(a)*.129f,.063f*Mathf.Cos(a));
                bot.localRotation = Rot(3+Mathf.Cos(a*.54f)*11,Mathf.Sin(a*.45f)*31,-5*Mathf.Cos(a*.5f));
                float flap = 23+Mathf.Sin(a*10.2f)*31;
                left.localRotation = Rot(0,0,-flap);
                right.localRotation = Rot(0,0,flap);
                return;
            }
            bot.localPosition = Y(1.13f+Mathf.Sin(a)*.108f);
            bot.localRotation = Rot(0,Mathf.Sin(a*.51f)*22,Mathf.Cos(a*.77f)*6);
            rotor.localRotation = Turn(worldTime*446);
        }

        public void Erase()
        {
            Root.gameObject.SetActive(false);
            Object.Destroy(Root.gameObject);
        }
    }

    internal sealed partial class Level
    {
        public readonly List<Building> Houses = new List<Building>();
        private Transform plots;

        private void RestoreHome(Adventure game)
        {
            plots = Node(Root,"Homestead");
            foreach (var piece in game.Buildings) Install(game,piece);
            ClearPlots(game);
        }

        private Structure? previewArea;

        private static bool Displaces(Site site, Structure part)
        {
            if (Rules.Edge(part.Kind) || part.Kind == Piece.Roof) return false;
            bool Near(int x, int z)
            {
                Vector3 d = site.Base - Building.Foundation(x,z);
                float margin = Edge + site.Radius * .93f;
                return Mathf.Abs(d.x) < margin && Mathf.Abs(d.z) < margin;
            }
            return Near(part.X,part.Z) || (part.Kind == Piece.Stairs && Near(part.FrontX,part.FrontZ));
        }

        // Use the same footprint as the final building, without changing collision or harvest state.
        public void PreviewPlot(Structure? part)
        {
            if (part.HasValue == previewArea.HasValue && (!part.HasValue ||
                part.Value.Kind == previewArea.Value.Kind && part.Value.Face == previewArea.Value.Face &&
                previewArea.Value.At(part.Value.X,part.Value.Z))) return;
            previewArea = part;
            foreach (var s in Sites)
                s.Preview(part.HasValue && Displaces(s,part.Value) ? paint.FoliagePreview : null);
        }

        public void ClearPlots(Adventure game)
        {
            RefreshLamps();
            foreach (Site s in Sites)
            {
                bool hidden = false;
                foreach (var part in game.Buildings)
                {
                    if (Displaces(s,part)) { hidden = true; break; }
                }
                s.Cover(hidden);
            }
            Physics.SyncTransforms();
        }

        public Building Install(Adventure game, Structure part)
        {
            var house = new Building(part,plots,paint.Surface);
            house.SetPose(Building.Location(game,part),part.Face);
            Houses.Add(house);
            return house;
        }

        public Building Intersect(Ray ray, Vector3 player, float max)
        {
            if (!Physics.Raycast(ray,out var hit,max+5,Hero.SceneryMask,QueryTriggerInteraction.Ignore) ||
                (hit.point-player).sqrMagnitude > max*max || !hit.transform.IsChildOf(plots)) return null;
            foreach (Building s in Houses)
                if (hit.transform == s.Root || hit.transform.IsChildOf(s.Root)) return s;
            return null;
        }

        public void Remove(Building house)
        {
            Houses.Remove(house);
            house.Erase();
        }

        public Building Find(Piece type)
        {
            foreach (Building b in Houses) if (b.Kind == type) return b;
            return null;
        }
    }
}
