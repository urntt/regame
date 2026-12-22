using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal static partial class Outfit
    {
        private static Color32 Plate(int tier) => tier switch
        {
            1 => Metal, 2 => LightTeal, 3 => C(0xffe2a0), _ => Teal
        };

        private static Color32 Trim(int tier) => tier switch
        {
            1 => Steel, 2 => Aqua, 3 => C(0xffa932), _ => Gold
        };

        private static Color32 Jewel(int tier) => tier switch
        {
            1 => Teal, 2 => C(0xcc88ff), 3 => C(0xff5328), _ => Coral
        };

        private static void HighBlade(MeshDraft m, bool dawn)
        {
            var lit = dawn ? C(0xffdc74) : C(0x90fff2);
            var dark = dawn ? C(0xcb4c32) : C(0x366797);
            var edge = dawn ? C(0xfff7cd) : C(0xd4fffd);
            var core = dawn ? C(0xff742c) : C(0x1ebecb);
            var trim = dawn ? Gold : Steel;
            Color32 gem = dawn ? C(0xff2d36) : Violet;
            float hilt = dawn ? .312f : .263f;
            m.Block(Y(.188f),V(hilt*1.55f,.055f,.091f),dark);
            m.Gem(Y(-.245f),V(.055f,.1f,.052f),gem,6,2);
            for (int sign = -1; sign <= 1; sign += 2)
            {
                int i = sign;
                var a = V(i*.087f,.241f,0);
                var b = V(i*(dawn ? .114f : .09f),.433f,0);
                var c = V(i*(dawn ? .066f : .053f),.986f,0);
                var tip = V(dawn ? 0 : -.088f,1.322f,0);
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 front = V(sign*.53f,.06f,side);
                    Vector3 shoulder = V(0,.244f,side*.047f);
                    Vector3 flare = V(0,.422f,side*.049f);
                    Vector3 spine = V(0,1,side*.029f);
                    m.Quad(a,shoulder,flare,b,dark,i < 0 ? lit : core,front);
                    m.Quad(b,flare,spine,c,i < 0 ? lit : dark,i < 0 ? edge : core,front);
                    m.Tri(c,spine,tip,edge,core,edge,front);
                    m.Glow = .66f;
                    m.Tri(flare,flare+V(.027f*i,.038f,-side*.006f),spine,
                        lit,edge,core,front);
                    m.Glow = 0;
                }
                m.Glow = .34f;
                m.Beam(a,b,.014f,.019f,edge);
                m.Beam(b,c,.014f,.014f,edge);
                m.Beam(c,tip,.011f,.012f,edge);
                m.Glow = 0;
                // The flared guard keeps its silhouette from either side of the weapon.
                var knee = V(i*hilt*.49f,.191f,0);
                var end = V(i*hilt,.361f,0);
                m.Beam(knee,end,.05f,.068f,trim);
                m.Gem(end,V(.024f,.084f,.027f),lit,5,2,0,Rot(0,0,-i*31));
                m.Beam(V(i*.025f,.215f,0),V(i*hilt,.125f,0),.052f,.065f,trim);
                int feathers = dawn ? 3 : 2;
                for (int j = 0; j < feathers; j++)
                {
                    float offset = .062f*j;
                    Vector3 root = V(i*(.082f+offset),.239f,0);
                    Vector3 point = V(i*(hilt*.55f+offset),.481f-j*.06f,0);
                    m.Cone(root,point,.045f,0,j == 0 ? dark : trim,4);
                }
                if (dawn)
                {
                    m.Glow = 1.5f;
                    m.Gem(V(i*.152f,.47f,0),V(.018f,.062f,.016f),Gold,4,2,0);
                    m.Glow = 0;
                }
            }
            m.Gem(Y(.24f),V(.149f,.174f,.075f),trim,6,2,0);
            m.Glow = .75f;
            m.Block(Y(.24f),V(.112f,.112f,.147f),gem,Rot(0,0,45));
            m.Glow = 1.7f;
            m.Gem(Y(.243f),V(.018f,.063f,.093f),edge,4,2,0);
            for (int j = 0; j < 3; j++)
                m.Block(Y(.43f+j*.146f),V(.048f,.048f,.106f-j*.01f),lit,Rot(0,0,45));
            m.Glow = 0;
        }

        private static void Pauldron(MeshDraft m, int tier)
        {
            var plate = Plate(tier);
            var trim = Trim(tier);
            m.Cone(Y(-.049f),Y(.151f),.18f,.086f,plate,8);
            m.Cone(Y(.089f),Y(.128f),.14f,.111f,trim,8);
            m.Cone(Y(-.137f),Y(-.201f),.137f,.145f,plate,7);
            m.Pipe(Y(-.202f),Y(-.219f),.145f,trim,7);
            m.Glow = .73f;
            m.Gem(V(0,-.036f,.173f),V(.056f,.084f,.032f),Jewel(tier),5,2,0);
            m.Glow = 0;
        }

        private static void Regalia(MeshDraft m, int tier)
        {
            var plate = Plate(tier);
            var trim = Trim(tier);
            var jewel = Jewel(tier);
            bool dawn = tier == 3;
            m.Cone(Y(1.013f),Y(1.251f),.221f,.27f,plate,10);
            m.Pipe(Y(1.008f),Y(1.039f),.237f,trim,10);
            var stud = V(0,1.14f,.26f);
            m.Gem(stud,V(.121f,.119f,.038f),trim,4,2,0);
            for (int i = -1; i <= 1; i += 2)
            {
                m.Beam(stud,V(.2f*i,1.26f,.149f),.037f,.045f,trim);
                m.Beam(V(0,1.067f,.235f),V(.19f*i,1.142f,.138f),.02f,.027f,trim);
                m.Block(V(i*.13f,1.201f,-.425f),V(.047f,.086f,.022f),plate,Rot(0,0,45));
            }
            m.Glow = .78f;
            m.Gem(stud+V(0,0,.026f),V(.049f,.084f,.026f),jewel,5,2,0);
            m.Glow = 0;
            if (tier == 1) return;
            m.Gem(V(0,1.815f,.208f),V(.064f,.089f,.028f),trim,4,2,0);
            m.Glow = .7f;
            m.Gem(V(0,1.822f,.23f),V(.034f,.057f,.017f),jewel,4,2,0);
            m.Glow = 0;
            if (dawn) m.Cone(V(0,1.853f,.163f),V(0,2.015f,.135f),.05f,0,Gold,4);
            for (int i = -1; i <= 1; i += 2)
            {
                m.Beam(V(0,1.817f,.213f),V(i*.22f,1.768f,.142f),.026f,.034f,trim);
                var ear = V(i*.255f,1.586f,.099f);
                for (int f = 0; f < (dawn ? 3 : 2); f++)
                {
                    var edge = V(i*(.345f+.045f*f),1.884f-.059f*f,-.085f-.061f*f);
                    m.Cone(ear,edge,.055f,.002f,f == 0 ? trim : plate,5);
                }
                if (dawn)
                {
                    m.Cone(V(i*.125f,1.788f,.161f),V(i*.158f,1.964f,.093f),.041f,0,Gold,4);
                }
                // Two split cloth panels beneath the pack clear the boots during a stride.
                m.Wind = .072f;
                var start = V(i*.18f,1.1f,-.183f);
                var end = V(i*.36f,.489f,-.344f);
                var tip = V(i*.178f,.29f,-.438f);
                var center = V(i*.028f,.51f,-.431f);
                var cloth = dawn ? Red : Teal;
                m.Quad(start,V(i*.012f,1.106f,-.24f),center,end,Ink,cloth,Vector3.back,true);
                m.Tri(end,center,tip,cloth,cloth,trim,Vector3.back);
                m.Quad(start,start+V(-.031f*i,0,-.01f),end+V(-.028f*i,0,-.011f),end,trim,trim,Vector3.back,true);
                m.Wind = 0;
            }
        }
    }
}
