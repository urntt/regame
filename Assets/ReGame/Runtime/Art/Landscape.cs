using ReGame.Core;
using UnityEngine;
using Random = System.Random;
using static ReGame.Art;

namespace ReGame
{
    internal static class Landscape
    {
        public static void Meadow(Island land)
        {
            if (land.Zone == Region.Vault) return;
            var random = land.Rng;
            int patches = (int)(land.Radius * land.Radius * 3.2f);
            var g = new MeshDraft(patches * 21);
            var pathStones = new MeshDraft();
            for (int i = 0; i < patches; i++)
            {
                float angle = random.Range(0, 2 * Mathf.PI);
                Vector3 p = Polar(angle, Mathf.Sqrt(random.Range(0.0001f, 0.984f)) * land.Rim(angle));
                p.y = land.Height(p.x, p.z) - 0.065f;
                if (land.Zone == Region.Harbor && (p.sqrMagnitude < 14.67f*14.67f ||
                    p.x < -9 && Mathf.Abs(p.z-1.5f) < 4 || Mathf.Abs(p.x) < 3.1f && p.z < 0)) continue;
                float trail = land.Trail(p.x, p.z);
                if (trail < 1.30f)
                {
                    if (i % 5 == 0)
                    {
                        float s = random.Range(0.03f, 0.18f);
                        pathStones.Gem(p + Y(0.055f), V(s, 0.024f, s * 0.62f), C(0xf7dc9f), 5, 2);
                    }
                    continue;
                }
                float patch = Mathf.PerlinNoise(27f + p.x * 0.38f, 73 + p.z * 0.38f);
                if (land.Zone == Region.Harbor && p.magnitude < 19 && patch < 0.59f) continue;
                float scale = Mathf.Lerp(0.24f, 1.22f, patch);
                Color32 baseColor = Color32.Lerp(C(0x629842), C(0x8caa39), patch);
                Color32 tipColor = Color32.Lerp(C(0x9fdb58), C(0xe5eb70), random.Range(0, 1));
                if (land.Zone == Region.Wilds)
                {
                    baseColor = C(0x427147);
                    tipColor = Color32.Lerp(C(0x76c576), C(0xffd457), patch);
                }
                float a = random.Range(0, 6);
                for (int j = 0; j < 7; j++)
                {
                    a += 2.40f;
                    float w = random.Range(0.014f, 0.066f) * scale;
                    Vector3 v = p + Polar(a, random.Range(0, 0.32f));
                    Vector3 reach = Polar(a + 1.4f, w);
                    Vector3 tip = v + Y(random.Range(0.17f, 0.50f) * scale) + Polar(a, w * 2.3f);
                    g.Wind = scale * 0.13f;
                    g.Tri(v - reach, v + reach, tip, baseColor, baseColor, tipColor,
                        Y(0.82f) + Polar(a, 0.36f), true);
                }
                if (i % 9 == 0 && patch > 0.42f)
                {
                    var petals = i % 3 == 1 || patch < 0.54 ? C(0xfff5dc) :
                        (patch > 0.69 ? C(0xf36e4b) : (i % 2 == 0 ? Gold : C(0xa671f2)));
                    for (int k = 0; k < 3; k++)
                    {
                        Vector3 stem = p + Polar(k * 2.09f, 0.24f);
                        Vector3 flower = stem + Y(random.Range(0.27f, 0.55f) * scale);
                        g.Wind = 0.072f;
                        g.Tri(stem + V(-0.015f, 0, 0), stem + V(0.015f, 0, 0), flower,
                            Leaf, Leaf, Mint, Vector3.up, true);
                        g.Gem(flower, V(0.085f,0.054f,0.086f), petals, 5, 2);
                        g.Gem(flower + Y(0.041f), V(0.041f,0.031f,0.04f), Gold, 4, 2);
                    }
                }
            }
            g.Spawn(land.Root, "Wind grass & meadow flowers", land.Paint.Surface, false, false);
            pathStones.Spawn(land.Root, "Pebbles", land.Paint.Surface, false, false);
            var rocks = new MeshDraft();
            int count = land.Zone == Region.Wilds ? 58 : 26;
            for (int i = 0; i < count; i++)
            {
                float a = (float)i / count * Mathf.PI * 2;
                if (Mathf.Abs(Mathf.Cos(a)) > 0.96f) continue;
                Vector3 p = Polar(a, land.Rim(a) * random.Range(0.87f, 0.985f));
                if (land.Zone == Region.Harbor && p.x < 0 && Mathf.Abs(p.z-1.5f) < 8) continue;
                p.y = land.Height(p.x, p.z);
                float size = random.Range(0.46f, 1.85f);
                var stone = i % 3 == 0 ? C(0x666978) : C(0x92867e);
                rocks.Gem(p, V(size * 1.14f, size, size), stone, 6, 3, 0.31f);
                rocks.Gem(p + Polar(a + 2.1f, size), V(0.7f,0.61f,0.8f) * size, Shade(stone, 0.84f), 5, 3);
                rocks.Gem(p + Y(size * 0.48f), V(size, size * 0.66f, size),
                    i % 3 == 0 ? Leaf : C(0x83b248), 6, 3, 0.25f);
                var boulder = Node(land.Root, "Boulder", p);
                Capsule(boulder, size * 0.87f, size * 1.77f, -0.70f * size);
            }
            rocks.Spawn(land.Root, "Mossy outcrop", land.Paint.Surface);
        }

        public static void Broadleaf(MeshDraft tree, int seed, bool gold)
        {
            var random = new Random(seed);
            Color32 light = gold ? C(0xffcc49) : C(0xafd442);
            Color32 mid = gold ? C(0xf99038) : C(0x78b83e);
            Color32 dark = gold ? C(0xcc5531) : C(0x32845a);
            Vector3 joint = V(0.05f, 1.8f, 0.1f);
            tree.Cone(Y(-0.18f), joint, 0.44f, 0.28f, Bark);
            tree.Cone(joint, V(-0.2f,3.7f,0.23f), 0.29f, 0.16f, Walnut);
            for (int i = 0; i < 7; i++)
            {
                Vector3 d = Radial(i * 2.4f + seed);
                tree.Cone(Y(0.47f), d * 0.92f - Y(0.10f), 0.20f, 0.075f, Bark, 5);
                float h = random.Range(3.25f, 4.7f);
                Vector3 fork = d * 0.89f + Y(h * 0.71f);
                Vector3 end = d * random.Range(1.35f, 1.85f) + Y(h);
                tree.Cone(joint, fork, 0.21f, 0.14f, Walnut, 6);
                tree.Cone(fork, end, 0.15f, 0.06f, Bark, 6);
                tree.Cone(fork, end + Vector3.Cross(d, Vector3.up) * 0.72f, 0.11f, 0.01f, Bark, 5);
                tree.Wind = 0.10f;
                tree.Gem(end, V(1.46f,1.21f,1.53f), i % 3 == 1 ? dark : mid, 7, 4, 0.22f);
                tree.Gem(end + Y(0.64f), V(1.35f,1.14f,1.18f), i % 3 == 1 ? mid : light, 7, 4, 0.25f);
                for (int j = 0; j < 4; j++)
                {
                    Vector3 tuft = end + Polar(j * 2.1f, 1.22f) + Y(random.Range(-0.3f, 1.1f));
                    float r = random.Range(0.32f, 0.67f);
                    tree.Gem(tuft, V(1.12f, 0.80f, 0.96f) * r, j % 2 == 0 ? mid : light, 5, 3, 0.20f);
                }
                tree.Wind = 0;
            }
            tree.Wind = 0.15f;
            tree.Gem(Y(5.6f), V(2.1f,1.14f,1.92f), light, 8, 4, 0.22f);
            tree.Wind = 0;
        }

        public static void Fir(MeshDraft tree, int seed, bool autumn = false, bool distant = false)
        {
            tree.Cone(Y(-0.08f), Y(4.8f), 0.32f, 0.12f, Bark);
            Color32 dark = autumn ? C(0xbd4a2c) : C(0x126452);
            Color32 light = autumn ? C(0xffbc35) : C(0x67bd6c);
            int count = distant ? 3 : 5;
            for (int j = 0; j < count; j++)
            {
                float t = (float)j / count;
                float r = 1.85f - t * 1.12f;
                float h = 1.36f + t * 4.37f;
                var color = Color32.Lerp(dark, light, t);
                tree.Wind = t * 0.20f;
                tree.Cone(Y(h), Y(h + 2.4f - t * 0.6f), r, 0.04f, color, 8, seed + t);
                if (distant) continue;
                for (int k = 0; k < 7; k++)
                {
                    float a = k * Mathf.PI * 2f / 7 + seed + t;
                    tree.Tri(Y(h) + Polar(a, r * 1.03f), Y(h + 0.09f) + Polar(a + 0.7f, r * 0.91f),
                        Y(h - 0.37f) + Polar(a + 0.3f, r * 1.1f), color, Y(1) + Radial(a + 0.3f));
                }
            }
            tree.Wind = 0;
        }

        public static void Spire(MeshDraft rock, Vector3 bottom, float height, float width, Color32 color,
            Quaternion rot)
        {
            rock.Push(bottom, rot);
            rock.Cone(Vector3.zero, Y(height * 0.71f), width, width * 0.8f, color, 5);
            rock.Cone(Y(height * 0.71f), Y(height), width * 0.80f, 0, Shade(color, 1.30f), 5);
            rock.Pop();
        }

        public static void Ore(MeshDraft rock, int seed, bool iron, bool crystal)
        {
            var random = new Random(seed);
            rock.Gem(Y(0.43f), V(1.25f,0.91f,1.13f), crystal ? C(0x484675) : C(0x6d7283), 7, 3, 0.26f);
            for (int i = 0; i < 7; i++)
            {
                Vector3 offset = Polar(i * 2.399f, 0.94f);
                rock.Gem(offset + Y(0.20f), V(0.56f,0.48f,0.57f), i % 2 == 1 ? Slate : Stone, 5, 3);
                if (iron || crystal)
                {
                    Color32 mineral = crystal ? (i % 2 == 1 ? C(0xb662f4) : C(0x8d66ff)) :
                        (i % 2 == 1 ? C(0xe3753b) : C(0xeba963));
                    rock.Glow = crystal ? 0.83f : 0.14f;
                    Spire(rock, offset * 0.74f + Y(0.39f), random.Range(0.8f,1.67f),
                        random.Range(0.22f,0.43f), mineral, Quaternion.FromToRotation(Vector3.up, Y(1.25f) + offset));
                    rock.Glow = 0;
                }
                else rock.Gem(offset * 0.60f + Y(0.75f), V(0.68f,0.53f,0.63f), C(0xa3afb1), 5, 3);
            }
            if (!crystal && !iron) return;
            rock.Glow = crystal ? 1.10f : 0.16f;
            Spire(rock, Y(0.92f), 1.45f, 0.40f, crystal ? C(0x85caff) : C(0xffbd6e), Rot(13, 45, 8));
            rock.Glow = 0;
        }

        public static void Horizon(Island island)
        {
            var sky = new MeshDraft(100000);
            var clouds = new MeshDraft();
            var r = new Random(612 + (int)island.Zone);
            bool dark = island.Zone == Region.Vault;
            int isles = dark ? 24 : 33;
            for (int i = 0; i < isles; i++)
            {
                float a = i * 2.40f;
                float distance = i < 10 ? r.Range(32, 79) : r.Range(71, 179);
                float size = i < 10 ? r.Range(5, 11) : r.Range(8, 24);
                float y = r.Range(-17, 15);
                if (i%4 == 1) y += 13;
                var p = Polar(a, island.Radius + distance + size) + Y(y);
                sky.Push(p,Turn(a*Mathf.Rad2Deg+180+r.Range(-29,29)),size);
                sky.Cone(Y(-2.0f), Y(-0.32f), 0.22f, 1.00f, Slate, 8);
                for (int j = 0; j < 7; j++)
                {
                    Vector3 offset = Polar(j * 2.4f, r.Range(0.5f,0.72f));
                    sky.Cone(offset * 0.73f - Y(r.Range(1,2.4f)), offset - Y(0.10f),
                        0, 0.41f, j % 2 == 0 ? Slate : Stone, 5);
                }
                sky.Gem(Y(-0.07f), V(1.12f,0.31f,1.11f), dark ? C(0x514575) : Leaf, 9, 3, 0.10f);
                if (dark && i%4 != 0)
                {
                    for (int j = 0; j < 5; j++)
                    {
                        var basePoint = Polar(j*2.4f,r.Range(.09f,.59f));
                        float length = j == 0 ? 1.54f : r.Range(.33f,1.03f);
                        sky.Gem(basePoint+Y(length*.5f),V(.186f,length*.81f,.162f),
                            j%3 == 0 ? Violet : Granite,5,2,.075f,Rot(-11,61*i,j*19-36));
                    }
                }
                else if (i%7 == 0 || dark)
                {
                    for (int j = -1; j <= 1; j++)
                    {
                        float h = j == 0 ? r.Range(1.09f,1.64f) : r.Range(.51f,.91f);
                        Vector3 t = V(j * 0.40f, 0.12f, 0);
                        sky.Cone(t, t + Y(h), 0.21f, 0.14f, dark ? Slate : Sandstone, 6);
                        sky.Cone(t, t + Y(h*.91f),.156f,.139f,dark ? Iron : Oak,6);
                        sky.Cone(t + Y(h), t + Y(h + 0.51f), 0.23f, 0, dark ? Violet : i%2 == 0 ? Teal : Coral, 6);
                        sky.Pipe(t + Y(h - 0.12f), t + Y(h - 0.03f), 0.18f, Brass, 6);
                        sky.Pipe(t+Y(h+.44f),t+Y(h+.733f),.019f,Bark,4);
                        sky.Tri(t+Y(h+.587f),t+Y(h+.763f),t+V(.308f,h+.685f,0),Red,Vector3.forward);
                        sky.Block(t+V(0,h*.712f,.172f),V(.079f,.179f,.034f),C(0x375569));
                    }
                }
                else
                {
                    for (int j = 0; j < 5; j++)
                    {
                        sky.Push(Polar(j * 2.4f, r.Range(0.15f,0.78f)) + Y(0.095f), Turn(j * 32), r.Range(0.05f,0.128f));
                        if (i%3 == 0 || j%3 == 2) Fir(sky, j, j%3 == 0, true);
                        else
                        {
                            sky.Cone(Y(-.3f),Y(3.17f),.37f,.21f,Bark,6);
                            sky.Gem(Y(3.81f),V(2.24f,2.23f,2.27f),i%3 == 1 ? Mint : Gold,7,4,.16f);
                            sky.Gem(V(.41f,5.4f,0),V(1.34f,1.71f,1.46f),i%3 == 1 ? Leaf : Coral,7,3,.13f);
                        }
                        sky.Pop();
                    }
                    if (i%3 == 1 || i == 8) Waterfall(sky,r,size);
                }
                sky.Pop();
            }
            for (int i = 0; i < 72; i++)
            {
                Vector3 p = Polar(i * 2.4f, island.Radius + r.Range(11, 117)) - Y(r.Range(16, 29));
                for (int k = 0; k < 6; k++)
                {
                    float radius = r.Range(4, 14);
                    clouds.Gem(p + V(r.Range(-20,20),r.Range(-3,2),r.Range(-10,10)),
                        V(radius * 1.6f,radius * 0.77f,radius), dark ? C(0x886baf) : C(0xf8f7ff), 9, 5, 0.045f);
                }
            }
            sky.Spawn(island.Root, "Sky islands", island.Paint.Surface, false, false);
            clouds.Spawn(island.Root, "Cloud banks", island.Paint.Surface, false, false);
        }

        private static readonly Color32 Granite = C(0x68589c);

        private static void Waterfall(MeshDraft m, Random r, float size)
        {
            var water = C(0x4acadd);
            for (int i = -5; i <= 5; i++)
            {
                float x = i*.058f;
                float h = .018f*Mathf.Abs(i)+r.Range(0,.028f);
                float depth = r.Range(28,53)/size;
                var a = V(x,.204f-h,.23f);
                var b = V(x,.112f-h,.906f);
                var c = V(x,-.161f,1.055f+h);
                var d = V(x,-depth,1.16f+h);
                Vector3 w = Vector3.right*.069f;
                var tint = i%3 == 0 ? Aqua : water;
                m.Quad(a,b,b+w,a+w,tint,Vector3.up);
                m.Quad(b,c,c+w,b+w,Steel,tint,V(0,1,1));
                m.Wind = .111f;
                m.Quad(c,c+w,d+w,d,tint,C(0xccf8ff),Vector3.forward,true);
                m.Wind = 0;
                m.Gem(b,V(.061f,.062f,.135f),Paper,6,3);
                m.Gem(d,V(.338f,.378f,.48f),Steel,6,3);
            }
        }
    }
}
