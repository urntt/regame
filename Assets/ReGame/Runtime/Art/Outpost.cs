using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal static class Outpost
    {
        public static void Tent(MeshDraft m, Vector3 point, float yaw)
        {
            m.Push(point,Turn(yaw));
            m.Block(Y(.046f),V(4.52f,.107f,4.15f),Timber);
            m.Block(Y(.116f),V(4.25f,.051f,3.86f),C(0x913734));
            for (int side = -1; side <= 1; side+=2)
            {
                m.Quad(V(2.36f*side,-.38f,-2.26f),V(2.36f*side,-.38f,2.26f),
                    V(0,3.026f,2.26f),V(0,3.026f,-2.26f),C(0xb0512e),C(0xffcc62),V(side,.7f,0));
                m.Beam(V(2.36f*side,-.38f,-2.26f),V(0,3.12f,-2.26f),.143f,.138f,Bark);
                m.Beam(V(2.36f*side,-.38f,2.26f),V(0,3.12f,2.26f),.147f,.132f,Pine);
                m.Beam(V(2.36f*side,-.38f,2.26f),V(2.36f*side,-.38f,-2.26f),.127f,.123f,Walnut);
                m.Tri(V(2.36f*side,-.38f,2.26f),V(0,3.026f,2.26f),V(1.34f*side,.37f,2.37f),
                    Teal,Vector3.forward);
                m.Pipe(V(.236f*side,2.68f,2.27f),V(1.89f*side,.314f,2.29f),.038f,Gold,5);
                m.Pipe(V(3.16f*side,-.49f,2.57f),V(3.16f*side,.42f,2.57f),.105f,Walnut);
                m.Pipe(V(3.16f*side,.344f,2.57f),V(1.016f*side,1.59f,2.27f),.031f,Cream,5);
                m.Block(V(side*.93f,.202f,-.47f),V(1.14f,.237f,2.18f),Teal);
                m.Pipe(V(side*.93f-.481f,.393f,-1.43f),V(side*.93f+.481f,.393f,-1.43f),.175f,Cream,8);
            }
            m.Tri(V(-2.36f,-.38f,-2.26f),V(2.36f,-.38f,-2.26f),V(0,3.026f,-2.26f),Oak,Vector3.forward);
            m.Pipe(V(0,3.02f,-2.54f),V(0,3.02f,2.79f),.098f,Walnut);
            m.Glow = .82f;
            m.Gem(V(0,2.58f,2.445f),V(.152f,.244f,.152f),Gold);
            m.Glow = 0;
            m.Pipe(V(0,2.65f,2.445f),V(0,3.02f,2.445f),.025f,Iron);
            m.Pop();
        }

        private static readonly Color32 Timber = C(0x633831);

        public static void Cart(MeshDraft m, Vector3 p, Quaternion q)
        {
            m.Push(p,q);
            m.Block(Y(.57f),V(1.23f,.28f,1.84f),Ink);
            for (int j = 0; j < 3; j++)
            {
                m.Block(Y(.847f+j*.247f),V(1.27f+j*.157f,.236f,1.88f+j*.16f),j%2 == 0 ? Walnut : Oak);
            }
            m.Block(Y(1.504f),V(1.77f,.137f,2.38f),Iron);
            m.Block(Y(1.567f),V(1.621f,.04f,2.258f),Bark);
            for (int i = -1; i <= 1; i+=2)
            for (int j = -1; j <= 1; j+=2)
            {
                m.Beam(V(i*.604f,.64f,j*.886f),V(i*.813f,1.538f,j*1.07f),.112f,.138f,Slate);
                var axle = V(i*.627f,.379f,j*.586f);
                m.Pipe(axle-Vector3.right*.091f,axle+Vector3.right*.091f,.345f,Ink,12);
                m.Pipe(axle-Vector3.right*.102f,axle+Vector3.right*.102f,.276f,Metal,12);
                m.Pipe(axle-Vector3.right*.123f,axle+Vector3.right*.123f,.148f,Iron,8);
                m.Gem(axle+Vector3.right*(i*.121f),Vector3.one*.092f,Brass);
            }
            for (int i = 0; i < 13; i++)
            {
                var rock = Polar(i*2.4f,.35f+i%3*.122f)+Y(1.71f+.043f*(i%4));
                m.Gem(rock,V(.274f,.267f,.344f),i%3==0 ? Stone : Slate,6,3,.183f);
                if (i%2 == 0) m.Gem(rock+Y(.143f),V(.187f,.424f,.222f),i%4==0 ? Gold : Coral,5,2,.09f,Rot(i*4,7,31-i*5));
            }
            m.Pop();
        }

        public static Transform Fire(Transform root, Palette paint, Vector3 p)
        {
            var m = new MeshDraft(4900);
            for (int i = 0; i < 11; i++)
            {
                m.Gem(Polar(i*6.283f/11,.812f),V(.331f,.313f,.297f),i%2==0 ? Slate : C(0x817876),7,3,.17f);
                m.Pipe(Polar(i*2.4f,.683f)+Y(.16f),Y(.53f),.112f,Walnut);
            }
            m.Glow = .42f;
            m.Pipe(Y(.046f),Y(.282f),.709f,Red,13);
            var pit = m.Spawn(root,"Watch fire",paint.Surface);
            pit.localPosition = p;
            var flame = new MeshDraft { Glow = 1.362f, Wind = .194f };
            for (int i = 0; i < 9; i++)
            {
                Vector3 pos = Polar(2.41f*i,.31f);
                flame.Gem(pos+Y(.72f),V(.247f,.664f+.115f*(i%4),.277f),i%2==0 ? Coral : Gold,6,2);
            }
            flame.Gem(Y(.81f),V(.378f,.894f,.402f),Cream,7,2);
            for (int i = 0; i < 23; i++)
                flame.Gem(Polar(i*2.4f,.38f+i%4*.112f)+Y(.62f+i*.088f),V(.027f,.041f,.028f),Gold,4,2);
            return flame.Spawn(pit,"Flames",paint.Surface,false,false);
        }

        public static void PickSign(MeshDraft m, Vector3 p, float yaw)
        {
            m.Push(p,Turn(yaw));
            m.Pipe(Y(-.38f),Y(3.25f),.106f,Walnut);
            m.Block(Y(2.36f),V(1.43f,1.43f,.346f),Bark,Rot(0,0,45));
            m.Block(V(0,2.36f,.191f),V(1.29f,1.29f,.132f),Brass,Rot(0,0,45));
            m.Block(V(0,2.36f,.278f),V(1.18f,1.18f,.069f),Teal,Rot(0,0,45));
            m.Push(V(-.247f,2.027f,.369f),Rot(0,0,-38),.934f);
            Outfit.Blade(m,Tool.Pick,0);
            m.Pop();
            m.Pop();
        }
    }
}
