using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal enum Tool { Sword, Axe, Pick }

    internal static partial class Outfit
    {
        public static void Blade(MeshDraft m, Tool type, int tier)
        {
            Color32 edge = tier == 0 ? C(0xffdf9f) : Steel;
            Color32 bevel = tier == 0 ? C(0xc37b3a) : Metal;
            Color32 strap = type == Tool.Sword && tier == 2 ? Violet : type == Tool.Sword && tier == 3 ? Red : Teal;
            m.Pipe(Y(-0.23f), Y(0.34f), 0.040f, Bark, 8);
            for (int k = -3; k < 4; k++)
                m.Pipe(Y(0.045f * k), Y(0.045f * k + 0.031f), 0.044f, strap, 8);
            m.Cone(Y(-0.264f), Y(-0.19f), 0.037f, 0.062f, Brass, 8);
            if (type == Tool.Sword)
            {
                if (tier >= 2)
                {
                    HighBlade(m,tier == 3);
                    return;
                }
                m.Block(Y(0.184f), V(0.38f,0.057f,0.095f), Gold);
                m.Block(Y(0.220f), V(0.245f,0.068f,0.085f), Brass);
                for (int i = -1; i <= 1; i += 2)
                {
                    m.Beam(V(i * 0.14f,0.17f,0), V(i * 0.25f,0.26f,0), 0.061f, 0.059f, Gold);
                    m.Gem(V(i * 0.247f,0.26f,0), V(0.040f,0.068f,0.041f), strap, 5, 2);
                    Vector3 low = V(i * 0.092f,0.24f,0);
                    Vector3 high = V(i * 0.064f,1.04f,0);
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Vector3 a = V(0,0.24f,k * 0.043f);
                        Vector3 b = V(0,1.14f,k * 0.029f);
                        var normal = V(i * 0.56f,0.06f,k);
                        m.Quad(low, a, b, high, i < 0 ? edge : bevel, normal);
                        m.Tri(high, b, Y(1.29f), edge, normal);
                    }
                    m.Beam(low, high, 0.015f,0.017f, edge);
                }
                m.Block(Y(0.24f), V(0.147f,0.147f,0.116f), Gold, Rot(0,0,45));
                m.Glow = 0.48f;
                m.Block(Y(0.24f), V(0.094f,0.094f,0.124f), tier == 0 ? Coral : Aqua, Rot(0,0,45));
                if (tier > 0)
                {
                    for (int j = 0; j < 3; j++)
                        m.Block(Y(0.41f + 0.116f * j), V(0.048f,0.048f,0.084f), tier == 1 ? Teal : Paper,
                            Rot(0,0,45));
                }
                m.Glow = 0;
            }
            else
            {
                m.Pipe(Y(0.18f), Y(0.90f), 0.046f, Oak);
                m.Pipe(Y(0.74f), Y(0.91f), 0.064f, Brass);
                m.Block(Y(0.84f), V(0.14f,0.178f,0.145f), Iron);
                for (int i = -1; i <= 1; i += 2)
                {
                    if (i == 1 && type == Tool.Axe) break;
                    Vector3 tail = V(i * 0.26f,0.82f,0);
                    m.Cone(Y(0.84f), tail, 0.089f, 0.079f, Slate, 6);
                    if (type == Tool.Pick)
                        m.Cone(tail, V(i * 0.46f,0.65f,0), 0.081f, 0, Steel, 6);
                    else
                    {
                        m.Block(V(-0.24f,0.79f,0), V(0.21f,0.30f,0.102f), Metal, Rot(0,0,12));
                        m.Block(V(-0.37f,0.76f,0), V(0.066f,0.38f,0.085f), Steel, Rot(0,0,12));
                    }
                }
            }
        }

        public static void Glove(MeshDraft m, int armor)
        {
            m.Gem(Vector3.zero, V(0.094f,0.105f,0.086f), Bark, 7, 4);
            m.Gem(V(-0.069f,0.055f,-0.035f), V(0.041f,0.051f,0.066f), Oak, 6, 3);
            for (int i = 0; i < 3; i++)
                m.Block(V(-0.024f,0.042f - i * 0.051f,0.049f), V(0.137f,0.045f,0.065f), Walnut);
            m.Cone(V(0,-0.03f,-0.13f), Vector3.zero, 0.083f, 0.07f, Teal);
            m.Pipe(V(0,-0.028f,-0.138f), V(0,-0.024f,-0.094f), 0.096f, Brass, 8);
            m.Cone(V(0.12f,-0.19f,-0.44f), V(0,-0.03f,-0.13f), 0.125f, 0.083f, Plate(armor));
            if (armor > 0)
            {
                m.Pipe(V(.032f,-.072f,-.2f),V(.045f,-.09f,-.228f),.101f,Trim(armor),8);
                m.Gem(V(-.043f,.003f,-.164f),V(.03f,.027f,.064f),Jewel(armor),5,2);
            }
        }

        public static void Explorer(MeshDraft m, Color32 cloth, int armor, bool hat = false, Finish sail = Finish.Hearth)
        {
            var trim = Trim(armor);
            var mantle = armor == 0 ? cloth : armor == 1 ? Iron : C(0x353b67);
            m.Cone(Y(0.68f), Y(1.10f), 0.304f,0.207f, mantle, 9);
            m.Cone(Y(1.01f), Y(1.34f), 0.211f,0.264f, mantle, 9);
            m.Cone(Y(0.93f), Y(1.01f), 0.241f,0.233f, Bark, 9);
            m.Block(V(0,0.98f,0.228f), V(0.13f,0.095f,0.038f), trim);
            if (armor == 0)
            {
                var buckle = V(.029f,1.141f,.244f);
                m.Beam(V(-.18f,1.29f,.181f),buckle,.068f,.049f,Oak);
                m.Beam(buckle,V(.187f,1,.153f),.068f,.049f,Oak);
                m.Block(buckle,V(.102f,.103f,.036f),Brass,Rot(0,0,45));
                m.Block(buckle+V(0,0,.023f),V(.065f,.065f,.03f),Gold,Rot(0,0,45));
            }
            m.Block(V(0.24f,0.91f,0.06f), V(0.135f,0.21f,0.16f), Oak, Rot(0,0,7));
            m.Block(V(0.24f,0.97f,0.06f), V(0.151f,0.073f,0.17f), Walnut, Rot(0,0,7));
            m.Block(V(0,1.12f,-0.24f), V(0.388f,0.42f,0.23f), Bark);
            m.Block(V(0,1.24f,-0.26f), V(0.407f,0.164f,0.258f), Oak);
            m.Pipe(V(-0.25f,1.357f,-0.28f), V(0.25f,1.357f,-0.28f), 0.084f, Pine, 8);
            for (int i = -1; i <= 1; i += 2)
            {
                m.Block(V(i * 0.13f,1.14f,-0.384f), V(0.052f,0.36f,0.024f), Walnut);
                m.Block(V(i * 0.13f,1.21f,-0.407f), V(0.069f,0.054f,0.032f), Gold);
                m.Pipe(V(i * 0.10f,1.357f,-0.28f), V(i * 0.14f,1.357f,-0.28f), 0.09f, Bark);
            }
            Color32 scarf = hat ? Teal : sail == Finish.Hearth ? Red : SkySail.Cloth(sail);
            m.Gem(Y(1.36f), V(0.306f,0.14f,0.28f), scarf, 9, 4, 0.03f);
            m.Gem(Y(1.615f), V(0.29f,0.305f,0.284f), hat ? Walnut : cloth, 10, 6, 0.032f);
            m.Gem(V(0,1.56f,0.162f), V(0.231f,0.211f,0.161f), C(0x513335), 10, 6, 0.014f);
            for (int i = -1; i <= 1; i += 2)
            {
                m.Glow = 1.36f;
                m.Gem(V(0.086f * i,1.575f,0.306f), V(0.023f,0.046f,0.014f), Gold, 6, 4, 0.01f);
                m.Glow = 0;
                m.Gem(V(i * 0.242f,1.59f,0.082f), V(0.064f,0.131f,0.091f), Brass, 7, 3);
                m.Gem(V(i * 0.272f,1.61f,0.078f), V(0.047f,0.079f,0.054f), Aqua, 6, 3);
            }
            m.Gem(V(0,1.406f,0.182f), V(0.26f,0.118f,0.17f), scarf, 9, 4);
            if (hat)
            {
                m.Cone(Y(1.75f), Y(1.86f), 0.51f, 0.36f, Pine, 10);
                m.Cone(Y(1.855f), Y(2.08f), 0.326f, 0.168f, Gold, 10);
                m.Pipe(Y(1.83f), Y(1.91f), 0.337f, scarf, 9);
            }
            else
            {
                if (armor > 0) Regalia(m,armor);
                m.Cone(V(0,1.75f,-0.049f), V(-0.045f,1.90f,-0.28f), 0.23f, 0.029f, cloth, 7);
                if (armor <= 1)
                {
                    var tip = V(-.408f,1.967f,-.122f);
                    m.Gem(V(-.32f,1.853f,-.039f),V(.071f,.168f,.041f),Gold,5,4,0,Rot(-27,0,35));
                    m.Beam(V(-.232f,1.729f,.079f),tip,.017f,.015f,Cream);
                    m.Gem(V(-.367f,1.831f,-.059f),V(.043f,.098f,.039f),Coral,5,3,0,Rot(-12,0,65));
                }
                m.Gem(V(0,1.641f,-0.284f), V(0.083f,0.112f,0.023f), trim, 4, 2, 0);
                if (sail == Finish.Hearth)
                {
                    m.Wind = 0.165f;
                    m.Quad(V(-0.23f,1.407f,-0.15f), V(-0.10f,1.412f,-0.22f), V(-0.26f,1.212f,-0.865f),
                        V(-0.41f,1.17f,-0.72f), scarf, Coral, Vector3.up, true);
                    m.Wind = 0;
                }
                else SkySail.Scarf(m,sail);
            }
        }

        public static void Leg(MeshDraft m)
        {
            m.Cone(Vector3.zero, Y(-0.52f), 0.124f,0.085f, Ink);
            m.Cone(Y(-0.425f), Y(-0.764f), 0.12f,0.089f, Bark);
            m.Pipe(Y(-0.40f), Y(-0.49f), 0.13f, Oak);
            m.Block(V(0,-0.765f,0.043f), V(0.196f,0.14f,0.32f), Bark);
            m.Block(V(0,-0.835f,0.053f), V(0.207f,0.037f,0.35f), Ink);
        }

        public static void Sleeve(MeshDraft m, Color32 cloth, int armor)
        {
            m.Cone(Vector3.zero, Y(-0.39f), 0.133f,0.096f, cloth);
            if (armor == 0) m.Gem(Vector3.zero,V(.141f,.116f,.139f),cloth,8,4);
            if (armor > 0)
            {
                m.Gem(Vector3.zero, V(0.166f,0.15f,0.174f), Plate(armor));
                m.Pipe(Y(-0.08f), Y(-0.14f), 0.16f, Trim(armor), 7);
                if (armor >= 2) Pauldron(m,armor);
            }
            m.Cone(Y(-0.36f), V(0,-0.58f,0.13f), 0.108f,0.074f, Walnut);
            m.Pipe(V(0,-0.50f,0.081f), V(0,-0.54f,0.107f), 0.097f, Gold);
            m.Gem(V(0,-0.615f,0.16f), V(0.091f,0.095f,0.089f), Bark, 7, 4);
        }
    }
}
