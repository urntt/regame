using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal static class Landmarks
    {
        // Front of the mill faces local -Z. The blades rotate independently of the stone tower.
        public static Transform Mill(Transform root, Palette palette)
        {
            var tower = new MeshDraft();
            tower.Cone(Y(-2.1f), Y(1.2f), 3.36f, 3.02f, Slate, 12);
            tower.Cone(Y(0.76f), Y(9.1f), 3.02f, 1.96f, C(0xf8dfac), 12);
            for (int i = 0; i < 6; i++)
            {
                float h = 1.04f + i * 1.57f;
                float r = 3.13f - i * 0.19f;
                tower.Cone(Y(h), Y(h + 0.15f), r, r - 0.04f, i % 2 == 0 ? Bark : Oak, 12);
            }
            for (int i = 0; i < 12; i++)
            {
                tower.Push(Vector3.zero, Turn(i * 30));
                tower.Beam(V(0,0.7f,3.02f), V(0,9.4f,1.94f), 0.18f, 0.18f, Walnut);
                tower.Beam(V(0,5.91f,2.35f), V(1.06f,7.34f,1.98f), 0.10f, 0.10f, Oak);
                tower.Push(Vector3.zero, Turn(15));
                if (i % 2 == 0)
                {
                    tower.Block(V(0,4.25f,2.51f), V(1,1.30f,0.18f), Bark);
                    tower.Glow = -2.25f;
                    tower.Block(V(0,4.32f,2.62f), V(0.74f,0.99f,0.035f), Gold);
                    tower.Glow = 0;
                    tower.Block(V(0,4.29f,2.66f), V(0.08f,1.12f,0.06f), Oak);
                    tower.Block(V(0,4.23f,2.68f), V(0.87f,0.09f,0.06f), Oak);
                    tower.Block(V(0,3.60f,2.62f), V(1.18f,0.16f,0.46f), Oak);
                }
                tower.Pop();
                tower.Pop();
            }
            tower.Cone(Y(8.64f), Y(9.15f), 3.06f, 3.12f, Walnut, 16);
            tower.Cone(Y(9.14f), Y(9.36f), 3.16f, 3.1f, Gold, 16);
            for (int j = 0; j < 4; j++)
                tower.Cone(Y(9.31f + j), Y(10.46f + j), 3.28f - j * 0.79f, 2.28f - j * 0.74f,
                    j % 2 == 0 ? C(0x227888) : C(0x369e9c), 12);
            tower.Pipe(Y(13.22f), Y(14.85f), 0.09f, Walnut);
            tower.Gem(Y(13.65f), Vector3.one * 0.24f, Gold);
            tower.Wind = 0.52f;
            tower.Tri(Y(13.86f), Y(14.86f), V(2.45f,14.73f,0.7f), Red, Coral, Gold, Vector3.back, true);
            tower.Wind = 0;
            tower.Block(V(0,1.52f,-2.90f), V(1.92f,3.32f,0.26f), Bark);
            tower.Block(V(0,1.53f,-3.05f), V(1.57f,2.93f,0.18f), Teal);
            for (int k = -2; k <= 2; k++)
                tower.Block(V(k*.312f,1.526f,-3.143f),V(.022f,2.92f,.033f),C(0x21566a));
            tower.Block(V(0,1.92f,-3.172f),V(.672f,.672f,.096f),Brass,Rot(0,0,45));
            tower.Glow = -1.96f;
            tower.Block(V(0,1.92f,-3.237f),V(.469f,.469f,.083f),Gold,Rot(0,0,45));
            tower.Glow = 0;
            tower.Gem(V(.557f,1.189f,-3.199f),Vector3.one*.113f,Gold);
            tower.Block(V(0,3.24f,-3.15f), V(2.46f,0.24f,1.32f), Oak, Rot(-12,0,0));
            tower.Pipe(V(0,8.64f,-1.4f), V(0,8.64f,-4.04f), 0.39f, Ink);
            tower.Spawn(root, "Saffron mill", palette.Surface);
            Capsule(root, 2.98f, 13.9f, -2);
            var blades = new MeshDraft();
            for (int j = 0; j < 4; j++)
            {
                blades.Push(Vector3.zero, Rot(0,0,j * 90));
                blades.Block(Y(3.58f), V(0.19f,7.16f,0.15f), Bark);
                blades.Block(V(-1.44f,4.47f,0.01f), V(0.11f,5.14f,0.11f), Oak);
                for (int i = 0; i < 8; i++)
                {
                    float h = 2f + i * 0.62f;
                    blades.Block(V(-0.72f,h,0), V(1.59f,0.075f,0.10f), Oak);
                    blades.Block(V(-0.74f,h + 0.34f,0.01f), V(1.32f,0.58f,0.07f),
                        i == 6 || i == 0 ? Coral : Cream, Rot(0,6,0));
                }
                blades.Block(V(-0.72f,7f,0), V(1.61f,0.13f,0.16f), Brass);
                blades.Pop();
            }
            blades.Pipe(V(0,0,-0.34f), V(0,0,0.24f), 0.61f, Brass, 12);
            blades.Pipe(V(0,0,-0.49f), V(0,0,-0.33f), 0.40f, Teal, 12);
            var sails = blades.Spawn(root, "Sails", palette.Surface);
            sails.localPosition = V(0,8.64f,-3.81f);
            return sails;
        }

        public static void Lamp(MeshDraft m, Vector3 basePoint, float height = 2.1f)
        {
            m.Push(basePoint, default, height / 2.1f);
            m.Cone(Y(-0.14f), Y(0.46f), 0.18f, 0.14f, Iron, 5);
            m.Pipe(Y(0.26f), Y(1.55f), 0.083f, Bark, 6);
            m.Cone(Y(1.44f), Y(1.58f), 0.17f, 0.265f, Brass, 6);
            m.Glow = 1.36f;
            m.Cone(Y(1.58f), Y(2.04f), 0.21f, 0.25f, Gold, 6);
            m.Glow = 0;
            for (int i = 0; i < 6; i++)
            {
                Vector3 edge = Polar(i * Mathf.PI / 3, 0.23f);
                m.Pipe(Y(1.51f) + edge, Y(2.11f) + edge, 0.022f, Iron, 4);
            }
            m.Cone(Y(2.03f), Y(2.34f), 0.39f, 0, Teal, 6);
            m.Gem(Y(2.32f), V(0.073f,0.11f,0.073f), Gold, 5, 3);
            m.Pop();
        }

        public static void Pennants(MeshDraft m, Vector3 start, Vector3 end, float sag, int count)
        {
            Vector3 Point(float t) => Vector3.LerpUnclamped(start, end, t) - Y(sag * 4 * t * (1 - t));
            for (int i = 0; i < count; i++)
            {
                float f = i / (float)count;
                float step = 1f / count;
                m.Pipe(Point(f), Point(f + step), 0.017f, Bark, 4);
                Vector3 a = Point(f + step * 0.08f);
                Vector3 b = Point(f + step * 0.92f);
                Vector3 tip = (a + b) * 0.5f + V(0.08f,-0.69f,0.14f);
                Color32 cloth = (i % 4) switch { 0 => Coral, 1 => Cream, 2 => Gold, _ => Teal };
                m.Wind = 0.23f;
                m.Tri(a, b, tip, cloth, cloth, Shade(cloth, 1.12f), Y(0.32f) + Vector3.back, true);
                m.Wind = 0;
            }
        }

        public static void Banner(MeshDraft m, Vector3 center, Quaternion q, Color32 cloth, float scale = 1)
        {
            m.Push(center, q, scale);
            m.Cone(Y(-0.25f), Y(0.56f), 0.27f, 0.20f, Slate);
            m.Pipe(Y(0.32f), Y(4.16f), 0.081f, Walnut);
            m.Cone(Y(4.01f), Y(4.47f), 0.16f, 0, Gold);
            m.Pipe(V(-0.23f,3.81f,0), V(1.43f,3.81f,0), 0.051f, Brass);
            m.Wind = 0.12f;
            m.Quad(V(1.24f,3.79f,0), V(0.17f,3.79f,0), V(0.21f,1.86f,0.05f),
                V(1.27f,1.86f,0.05f), cloth, Shade(cloth,0.82f), Vector3.back, true);
            m.Tri(V(0.21f,1.86f,0.05f), V(1.27f,1.86f,0.05f), V(0.76f,1.18f,0.16f), cloth, Vector3.back);
            m.Ring(V(0.73f,2.77f,-0.087f), Vector3.back, 0.31f, 0.051f, Cream, 4);
            m.Ring(V(0.73f,2.77f,0.116f), Vector3.forward, 0.31f, 0.051f, Cream, 4);
            m.Wind = 0;
            m.Pop();
        }

        public static Transform Gate(Transform frame, Palette paint)
        {
            var baseMesh = new MeshDraft();
            baseMesh.Cone(Y(-0.46f), Y(0.14f), 3.74f, 3.59f, Slate, 20);
            baseMesh.Pipe(Y(0.13f), Y(0.19f), 3.30f, Sandstone, 20);
            baseMesh.Ring(Y(0.20f), Vector3.up, 2.87f, 0.14f, Brass);
            for (int i = -1; i <= 1; i += 2)
            {
                Vector3 side = V(i * 2.48f,0,0);
                baseMesh.Push(side);
                baseMesh.Block(Y(0.48f), V(1.2f,0.74f,1.40f), Slate);
                baseMesh.Block(Y(0.94f), V(0.98f,0.23f,1.12f), Brass);
                baseMesh.Cone(Y(1.04f), Y(3.16f), 0.54f, 0.38f, Cream, 6);
                baseMesh.Cone(Y(3.12f), Y(3.39f), 0.61f, 0.43f, Teal, 6);
                baseMesh.Glow = 1.36f;
                Landscape.Spire(baseMesh, Y(3.43f), 1.15f, 0.31f, Aqua, Rot(0,0,-i * 12));
                baseMesh.Glow = 0;
                baseMesh.Pop();
                Box(frame, side + Y(1.65f), V(1.03f,3.33f,0.97f));
                Banner(baseMesh, V(i * 3.40f,0,0.71f), Turn(i > 0 ? -30 : 210), Teal, 0.83f);
            }
            baseMesh.Spawn(frame, "Waygate", paint.Surface);
            var outer = new MeshDraft();
            for (int i = 0; i < 16; i++)
            {
                outer.Push(Vector3.zero, Rot(0,0,i * 22.5f));
                outer.Block(Y(2.38f), V(0.87f,0.33f,0.44f), i % 4 == 0 ? Gold : Iron);
                outer.Block(V(0,2.38f,-0.23f), V(0.58f,0.13f,0.032f), Brass);
                outer.Glow = 1.68f;
                outer.Block(V(0,2.38f,-0.27f), V(0.13f,0.13f,0.04f), Aqua, Rot(0,0,45));
                outer.Glow = 0;
                if (i % 4 == 0)
                {
                    outer.Gem(Y(2.66f), V(0.27f,0.59f,0.27f), Gold, 4, 2, 0);
                }
                outer.Pop();
            }
            outer.Glow = 1.12f;
            outer.Ring(Vector3.zero, Vector3.forward, 2.14f, 0.061f, Aqua, 64);
            var wheel = outer.Spawn(frame, "Orbit", paint.Surface);
            wheel.localPosition = Y(2.40f);
            var veil = new MeshDraft();
            for (int i = 0; i < 64; i++)
            {
                Vector3 At(float t) => Rot(0, 0, t * 360 / 64) * Y(2.13f);
                veil.Tri(Vector3.zero, At(i), At(i + 1),
                    C(0x16a59c,98), C(0x49fbe5,210), C(0x49fbe5,210), Vector3.back);
            }
            for (int i = 0; i < 6; i++)
            {
                veil.Ring(Vector3.zero, Vector3.back, 1.55f + i * 0.083f, 0.028f,
                    C(0xb8fff6,195), 36, i, 1.44f);
            }
            veil.Ring(Vector3.zero, Vector3.back, 0.58f, 0.076f, Cream, 4);
            veil.Ring(Vector3.zero, Vector3.back, 0.40f, 0.13f, Aqua, 4);
            veil.Spawn(wheel, "Sky passage", paint.Mist, false, false);
            return wheel;
        }

        public static void Fence(MeshDraft m, Vector3 first, Vector3 last, int panels)
        {
            Vector3 previous = first;
            for (int j = 0; j <= panels; j++)
            {
                Vector3 p = Vector3.Lerp(first, last, j / (float)panels);
                m.Block(p + Y(0.48f), V(0.18f,1.36f,0.18f), Oak);
                m.Block(p + Y(1.12f), V(0.22f,0.14f,0.22f), Brass);
                if (j != 0)
                {
                    m.Beam(previous + Y(0.81f), p + Y(0.84f), 0.10f, 0.17f, Pine);
                    m.Beam(previous + Y(0.38f), p + Y(0.35f), 0.10f, 0.12f, Walnut);
                }
                previous = p;
            }
        }
    }
}
