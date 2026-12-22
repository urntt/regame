using System.Collections.Generic;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal sealed class Site
    {
        public readonly Item Kind;
        public readonly Transform Model;
        public readonly Vector3 Base, Target;
        public readonly float Radius;
        private readonly Vector3 size;
        private readonly Renderer renderer;
        private readonly Material original;
        private readonly Collider collider;
        private readonly MaterialPropertyBlock props = new MaterialPropertyBlock();
        private float hit, fell, returnAt;
        private bool covered;
        public bool Available => returnAt <= 0 && !covered;
        public bool Faded { get; private set; }
        public int Remaining { get; private set; }
        public int Hits => Kind switch
        {
            Item.Crystal => 5, Item.Iron => 4, Item.Berry => 1, _ => 3
        };
        public Tool Tool => Kind == Item.Wood || Kind == Item.Berry ? Tool.Axe : Tool.Pick;
        public static float StrikeDelay(int rank) => .39f-.014f*rank;
        public static int Strength(int rank) => rank >= 6 ? 2 : 1;
        public Cue Sound => Kind switch
        {
            Item.Wood => Cue.Chop, Item.Stone => Cue.Chip, Item.Berry => Cue.Bush, _ => Cue.Mine
        };
        public float Deadline => returnAt;

        public Site(Item kind, Transform model)
        {
            Kind = kind;
            Model = model;
            renderer = model.GetComponent<Renderer>();
            original = renderer.sharedMaterial;
            collider = model.GetComponent<Collider>();
            Base = model.position;
            size = model.localScale;
            Radius = kind switch
            {
                Item.Wood => Mathf.Max(.46f,size.x*.48f), Item.Berry => .76f, _ => 1.13f
            };
            Target = Base + Y(kind switch
            {
                Item.Wood => 1.51f, Item.Berry => .77f, Item.Stone => .80f, _ => 1.28f
            });
            Remaining = Hits;
        }

        public float Score(Hero hero)
        {
            if (!Available) return float.PositiveInfinity;
            return Sight.Score(hero,Target,Radius,Kind == Item.Wood ? 1.27f : .38f,3.28f,Model);
        }

        // Finish the old visit's animations without carrying partial strikes or losing the cooldown.
        public void Revisit(float now)
        {
            Preview(null);
            if (returnAt <= 0 && hit <= 0 && Remaining == Hits) return;
            hit = fell = 0;
            Remaining = Hits;
            Model.localScale = size;
            Model.localRotation = Quaternion.identity;
            props.Clear();
            renderer.SetPropertyBlock(null);
            SetCooldown(returnAt > now ? returnAt : 0);
        }

        private void SetCooldown(float until)
        {
            returnAt = until;
            Model.gameObject.SetActive(until <= 0 && !covered);
            if (collider) collider.enabled = until <= 0;
        }

        public void Preview(Material tint)
        {
            if (Faded == (tint != null)) return;
            Faded = tint != null;
            renderer.sharedMaterial = Faded ? tint : original;
        }

        public void Cover(bool hidden)
        {
            if (covered == hidden) return;
            covered = hidden;
            Model.gameObject.SetActive(!hidden && returnAt <= 0);
        }

        public bool Strike(int strength)
        {
            hit = .19f;
            Remaining = Mathf.Max(0, Remaining - strength);
            return Remaining == 0;
        }

        public void Deplete(float time)
        {
            returnAt = time + (Kind switch
            {
                Item.Crystal => 96, Item.Iron => 62, Item.Berry => 42, _ => 53
            });
            if (collider) collider.enabled = false;
            fell = .38f;
            Remaining = Hits;
        }

        public void Animate(float dt, float time, Vector3 player)
        {
            if (hit > 0)
            {
                hit = Mathf.Max(0,hit-dt);
                props.SetFloat("_Flash",hit*2.3f);
                renderer.SetPropertyBlock(props);
                Model.localRotation = Rot(0,0,Mathf.Sin(hit*45)*hit*16);
            }
            if (fell > 0)
            {
                fell = Mathf.Max(0,fell-dt);
                float t = 1-fell/.38f;
                Model.localScale = size * (1-t*t);
                if (Kind == Item.Wood) Model.localRotation = Rot(t*t*46,0,t*16);
                if (fell <= 0) Model.gameObject.SetActive(false);
            }
            if (returnAt <= 0 || time < returnAt || covered || (Base-player).sqrMagnitude < 5f) return;
            Model.localScale = size;
            Model.localRotation = Quaternion.identity;
            SetCooldown(0);
        }
    }

    internal sealed partial class Level
    {
        public readonly List<Site> Sites = new List<Site>();
        public Transform Portal { get; private set; }

        public void Regrow(float dt, float time, Vector3 player)
        {
            foreach (Site site in Sites) site.Animate(dt,time,player);
        }

        public Site Nearest(Item kind, Vector3 point)
        {
            Site best = null;
            float distance = float.MaxValue;
            foreach (Site s in Sites)
            {
                if (!s.Available || s.Kind != kind) continue;
                float d = (s.Base - point).sqrMagnitude;
                if (d >= distance) continue;
                distance = d;
                best = s;
            }
            return best;
        }

        internal static void Sunberries(MeshDraft m)
        {
            for (int j = 0; j < 7; j++)
            {
                Vector3 p = Polar(j*2.4f,.47f) + Y(.41f + Mathf.Sin(j)*.11f);
                m.Gem(p,V(.49f,.46f,.52f),j%2 == 0 ? Leaf : C(0x439353),7,3);
                for (int i = 0; i < 3; i++)
                {
                    m.Glow = .2f;
                    var b = p*1.49f + Polar(i*2.4f,.16f) + Y(.09f);
                    m.Gem(b,V(.125f,.14f,.125f),i%2 == 0 ? C(0xff3f3f) : C(0xe52756),6,3);
                    m.Glow = 0;
                    m.Gem(b+Y(.13f),V(.12f,.055f,.13f),Mint,5,2);
                }
            }
            m.Gem(Y(.74f),V(.61f,.48f,.61f),C(0x60a94d));
        }

        private void Berries(float x, float z)
        {
            var m = new MeshDraft();
            Sunberries(m);
            Transform bush = m.Spawn(Root,"Sunberries",paint.Surface);
            bush.localPosition = Land.Point(x,z);
            Sites.Add(new Site(Item.Berry,bush));
        }

        private void Mines()
        {
            Rock(-6,-30,Item.Iron);
            Rock(7,-28,Item.Iron);
            Rock(13,-26,Item.Iron);
            Rock(-12,-25,Item.Iron);
            Rock(17,-20,Item.Stone);
            Rock(26,-16,Item.Iron);
            Rock(-24,-23,Item.Iron);
            Rock(28,-6,Item.Crystal);
            Rock(-34,-8,Item.Crystal);
            Rock(-24,-4,Item.Iron);
            Rock(-29,7,Item.Crystal);
            Rock(-32,14,Item.Iron);
            Rock(30,8,Item.Iron);
            Rock(35,1,Item.Crystal);
            Rock(25,14,Item.Crystal);
            Rock(19,28,Item.Iron);
            Rock(-24,28,Item.Crystal);
            Rock(10,33,Item.Crystal);
            Rock(-9,37,Item.Crystal);
            Rock(-8,7,Item.Crystal);
            Rock(9,5,Item.Iron);
            Berries(-4,-33);
            Berries(-22,-16);
            Berries(18,-12);
            Berries(-12,18);
            Berries(12,22);
        }
    }
}
